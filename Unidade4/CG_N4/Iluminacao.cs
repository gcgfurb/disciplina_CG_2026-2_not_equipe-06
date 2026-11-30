using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;

namespace gcgcg
{
  /// <summary>
  /// Guarda os shaders dos modos de iluminação e envia para o shader ativo os uniforms
  /// (luzes e material). As cores dos objetos vêm das texturas (unidade 0 = difusa, 1 = especular).
  ///
  /// Modos (teclas):
  ///   0 sem iluminação            (só a textura)
  ///   1 2-BasicLighting
  ///   2 4-LightingMaps
  ///   3 5-LightCasters-DirectionalLights
  ///   4 5-LightCasters-PointLights
  ///   5 5-LightCasters-Spotlight  (lanterna presa à câmera)
  ///   6 6-MultipleLights
  /// </summary>
  internal class Iluminacao
  {
    public const int MODOS = 7;

    private static readonly string[] nomes =
    [
      "0 - sem iluminação",
      "1 - 2-BasicLighting",
      "2 - 4-LightingMaps",
      "3 - 5-LightCasters-DirectionalLights",
      "4 - 5-LightCasters-PointLights",
      "5 - 5-LightCasters-Spotlight",
      "6 - 6-MultipleLights",
    ];

    private static readonly string[] fragmentos =
    [
      "Shaders/luzNenhuma.frag",
      "Shaders/luzBasica.frag",
      "Shaders/luzMapas.frag",
      "Shaders/luzDirecional.frag",
      "Shaders/luzPontual.frag",
      "Shaders/luzLanterna.frag",
      "Shaders/luzMultipla.frag",
    ];

    // Posições das luzes pontuais no mundo (o cubo grande vai de -1 a +1).
    private static readonly Vector3 luzPosicao = new(2.4f, 2.0f, 4.0f);
    private static readonly Vector3[] luzesPontuais =
    [
      new(3.0f, 2.0f, 3.0f),
      new(-3.0f, -2.0f, 3.0f),
      new(0.0f, 3.5f, -3.0f),
      new(0.0f, -3.5f, -3.0f),
    ];

    private const float BRILHO = 32.0f;                 // material.shininess
    private const float ATENUACAO_CONSTANTE = 1.0f;     // distância ~ 5: atenuação ~ 0.45
    private const float ATENUACAO_LINEAR = 0.09f;
    private const float ATENUACAO_QUADRATICA = 0.032f;

    private readonly Shader[] shaders = new Shader[MODOS];
    private int modo = 1;

    /// Precisa de um contexto OpenGL ativo: criar no OnLoad.
    public Iluminacao()
    {
      for (int i = 0; i < MODOS; i++)
        shaders[i] = new Shader("Shaders/luz.vert", fragmentos[i]);
    }

    public int Modo => modo;
    public string Nome => nomes[modo];
    public Shader ShaderAtual => shaders[modo];

    /// Troca o modo de iluminação (0 a 6). Valores fora do intervalo são ignorados.
    public void Selecionar(int novoModo)
    {
      if (novoModo >= 0 && novoModo < MODOS)
        modo = novoModo;
    }

    /// Envia os uniforms do modo atual. Chamar uma vez por quadro, antes de desenhar os cubos.
    /// A Shader ignora (sem erro) uniforms que o modo atual não usa.
    public void Aplicar(Camera camera)
    {
      Shader s = ShaderAtual;

      // unidades de textura: 0 = mapa difuso (foto), 1 = mapa especular
      s.SetInt("diffuseMap", 0);
      s.SetInt("material.diffuse", 0);
      s.SetInt("material.specular", 1);
      s.SetFloat("material.shininess", BRILHO);
      s.SetVector3("viewPos", camera.Position);

      switch (modo)
      {
        case 1: // 2-BasicLighting
          s.SetVector3("lightColor", new Vector3(1.0f, 1.0f, 1.0f));
          s.SetVector3("lightPos", luzPosicao);
          break;

        case 2: // 4-LightingMaps
          s.SetVector3("light.position", luzPosicao);
          s.SetVector3("light.ambient", new Vector3(0.2f));
          s.SetVector3("light.diffuse", new Vector3(0.5f));
          s.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case 3: // 5-LightCasters-DirectionalLights
          s.SetVector3("light.direction", new Vector3(-0.3f, -0.5f, -1.0f));
          s.SetVector3("light.ambient", new Vector3(0.2f));
          s.SetVector3("light.diffuse", new Vector3(0.5f));
          s.SetVector3("light.specular", new Vector3(1.0f));
          break;

        case 4: // 5-LightCasters-PointLights (mais forte que os outros: a atenuação escurece com a distância)
          s.SetVector3("light.position", luzPosicao);
          s.SetVector3("light.ambient", new Vector3(0.3f));
          s.SetVector3("light.diffuse", new Vector3(1.0f));
          s.SetVector3("light.specular", new Vector3(1.0f));
          s.SetFloat("light.constant", ATENUACAO_CONSTANTE);
          s.SetFloat("light.linear", ATENUACAO_LINEAR);
          s.SetFloat("light.quadratic", ATENUACAO_QUADRATICA);
          break;

        case 5: // 5-LightCasters-Spotlight: lanterna na posição da câmera, apontando para onde ela olha
          s.SetVector3("light.position", camera.Position);
          s.SetVector3("light.direction", camera.Front);
          s.SetFloat("light.cutOff", MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
          s.SetFloat("light.outerCutOff", MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
          s.SetVector3("light.ambient", new Vector3(0.1f));
          s.SetVector3("light.diffuse", new Vector3(0.8f));
          s.SetVector3("light.specular", new Vector3(1.0f));
          s.SetFloat("light.constant", ATENUACAO_CONSTANTE);
          s.SetFloat("light.linear", ATENUACAO_LINEAR);
          s.SetFloat("light.quadratic", ATENUACAO_QUADRATICA);
          break;

        case 6: // 6-MultipleLights
          // direcional
          s.SetVector3("dirLight.direction", new Vector3(-0.2f, -1.0f, -0.3f));
          s.SetVector3("dirLight.ambient", new Vector3(0.03f));
          s.SetVector3("dirLight.diffuse", new Vector3(0.2f));
          s.SetVector3("dirLight.specular", new Vector3(0.3f));
          // 4 pontuais
          for (int i = 0; i < luzesPontuais.Length; i++)
          {
            string p = $"pointLights[{i}].";
            s.SetVector3(p + "position", luzesPontuais[i]);
            s.SetVector3(p + "ambient", new Vector3(0.02f));
            s.SetVector3(p + "diffuse", new Vector3(0.35f));
            s.SetVector3(p + "specular", new Vector3(0.6f));
            s.SetFloat(p + "constant", ATENUACAO_CONSTANTE);
            s.SetFloat(p + "linear", ATENUACAO_LINEAR);
            s.SetFloat(p + "quadratic", ATENUACAO_QUADRATICA);
          }
          // lanterna na câmera
          s.SetVector3("spotLight.position", camera.Position);
          s.SetVector3("spotLight.direction", camera.Front);
          s.SetVector3("spotLight.ambient", new Vector3(0.0f));
          s.SetVector3("spotLight.diffuse", new Vector3(0.6f));
          s.SetVector3("spotLight.specular", new Vector3(0.8f));
          s.SetFloat("spotLight.constant", ATENUACAO_CONSTANTE);
          s.SetFloat("spotLight.linear", ATENUACAO_LINEAR);
          s.SetFloat("spotLight.quadratic", ATENUACAO_QUADRATICA);
          s.SetFloat("spotLight.cutOff", MathF.Cos(MathHelper.DegreesToRadians(12.5f)));
          s.SetFloat("spotLight.outerCutOff", MathF.Cos(MathHelper.DegreesToRadians(17.5f)));
          break;
      }
    }

    /// Apaga os programas de shader (chamar no OnUnload).
    public void Liberar()
    {
      foreach (Shader s in shaders)
        GL.DeleteProgram(s.Handle);
    }
  }
}
