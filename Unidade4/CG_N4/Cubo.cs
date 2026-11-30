//https://github.com/mono/opentk/blob/main/Source/Examples/Shapes/Old/Cube.cs

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using System;
using System.Drawing;

namespace gcgcg
{
  internal class Cubo : Objeto
  {
    Ponto4D[] vertices;
    // int[] indices;
    // Vector3[] normals;
    // int[] colors;

    // Cada face são 4 vértices (índices de 'vertices', na mesma ordem dos PontosAdicionar abaixo).
    // Todas em sentido anti-horário vistas de fora, como exige GL.Enable(CullFace).
    private static readonly int[][] faces =
    {
      new[] { 0, 1, 2, 3 },   // frente  (+Z)
      new[] { 3, 2, 6, 7 },   // cima    (+Y)
      new[] { 4, 7, 6, 5 },   // fundo   (-Z)
      new[] { 0, 3, 7, 4 },   // esquerda (-X)
      new[] { 0, 4, 5, 1 },   // baixo   (-Y)
      new[] { 1, 5, 6, 2 },   // direita (+X)
    };
    public const int QTD_VERTICES = 36;      // 6 faces x 2 triângulos x 3 vértices

    // A classe Objeto só envia a posição para a GPU. Para textura e iluminação o cubo precisa também
    // de normal e coordenada de textura por vértice: por isso tem VBO/VAO próprios (posição, normal, uv).
    private int _vboCubo;
    private int _vaoCubo;

    public Cubo(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.TriangleFan;
      PrimitivaTamanho = 10;

      vertices = new Ponto4D[]
      {
        new Ponto4D(-1.0f, -1.0f,  1.0f),
        new Ponto4D( 1.0f, -1.0f,  1.0f),
        new Ponto4D( 1.0f,  1.0f,  1.0f),
        new Ponto4D(-1.0f,  1.0f,  1.0f),
        new Ponto4D(-1.0f, -1.0f, -1.0f),
        new Ponto4D( 1.0f, -1.0f, -1.0f),
        new Ponto4D( 1.0f,  1.0f, -1.0f),
        new Ponto4D(-1.0f,  1.0f, -1.0f)
      };

      // // 0, 1, 2, 3 Face da frente
      base.PontosAdicionar(vertices[0]);
      base.PontosAdicionar(vertices[1]);
      base.PontosAdicionar(vertices[2]);
      base.PontosAdicionar(vertices[3]);

      // // 3, 2, 6, 7 Face de cima
      base.PontosAdicionar(vertices[3]);
      base.PontosAdicionar(vertices[2]);
      base.PontosAdicionar(vertices[6]);
      base.PontosAdicionar(vertices[7]);
      
      // // 4, 7, 6, 5 Face do fundo
      base.PontosAdicionar(vertices[4]);
      base.PontosAdicionar(vertices[7]);
      base.PontosAdicionar(vertices[6]);
      base.PontosAdicionar(vertices[5]);
      
      // // 0, 3, 7, 4 Face esquerda
      base.PontosAdicionar(vertices[0]);
      base.PontosAdicionar(vertices[3]);
      base.PontosAdicionar(vertices[7]);
      base.PontosAdicionar(vertices[4]);

      // // 0, 4, 5, 1 Face de baixo
      base.PontosAdicionar(vertices[0]);
      base.PontosAdicionar(vertices[4]);
      base.PontosAdicionar(vertices[5]);
      base.PontosAdicionar(vertices[1]);

      // // 1, 5, 6, 2 Face direita
      base.PontosAdicionar(vertices[1]);
      base.PontosAdicionar(vertices[5]);
      base.PontosAdicionar(vertices[6]);
      base.PontosAdicionar(vertices[2]);

      Atualizar();
    }

    private void Atualizar()
    {

      base.ObjetoAtualizar();
      CriarBufferesComNormalEUV();
    }

    /// Cada face (quadrilátero) vira 2 triângulos: (0,1,2) e (0,2,3).
    /// Normal = produto vetorial das arestas (aponta para fora, pois a face é anti-horária).
    /// UV: a foto fica em pé nas faces laterais; em cima e embaixo o "alto" da foto aponta para -Z / +Z.
    private void CriarBufferesComNormalEUV()
    {
      var dados = new float[QTD_VERTICES * 8];
      int i = 0;
      foreach (int[] face in faces)
      {
        Vector3 p0 = ParaVector3(vertices[face[0]]);
        Vector3 p1 = ParaVector3(vertices[face[1]]);
        Vector3 p2 = ParaVector3(vertices[face[2]]);
        Vector3 normal = Vector3.Normalize(Vector3.Cross(p1 - p0, p2 - p0));

        Vector3 cima = Math.Abs(normal.Y) < 0.5f ? Vector3.UnitY : (normal.Y > 0 ? -Vector3.UnitZ : Vector3.UnitZ);
        Vector3 direita = Vector3.Cross(cima, normal);

        foreach (int c in new[] { 0, 1, 2, 0, 2, 3 })
        {
          Vector3 p = ParaVector3(vertices[face[c]]);
          dados[i++] = p.X; dados[i++] = p.Y; dados[i++] = p.Z;
          dados[i++] = normal.X; dados[i++] = normal.Y; dados[i++] = normal.Z;
          dados[i++] = Vector3.Dot(p, direita) * 0.5f + 0.5f;
          dados[i++] = Vector3.Dot(p, cima) * 0.5f + 0.5f;
        }
      }

      _vboCubo = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, _vboCubo);
      GL.BufferData(BufferTarget.ArrayBuffer, dados.Length * sizeof(float), dados, BufferUsageHint.StaticDraw);
      _vaoCubo = GL.GenVertexArray();
      GL.BindVertexArray(_vaoCubo);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);
      GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 8 * sizeof(float), 3 * sizeof(float));
      GL.EnableVertexAttribArray(1);
      GL.VertexAttribPointer(2, 2, VertexAttribPointerType.Float, false, 8 * sizeof(float), 6 * sizeof(float));
      GL.EnableVertexAttribArray(2);
    }

    private static Vector3 ParaVector3(Ponto4D p)
    {
      return new Vector3((float)p.X, (float)p.Y, (float)p.Z);
    }

    /// Desenha o cubo com o shader de iluminação (as texturas devem estar ligadas pelo chamador).
    public void DesenharCom(Shader shader, Camera camera)
    {
      shader.SetMatrix4("model", ObjetoMatrizGlobal().ObterDadosOpenTK());
      shader.SetMatrix4("view", camera.GetViewMatrix());
      shader.SetMatrix4("projection", camera.GetProjectionMatrix());
      shader.Use();
      GL.BindVertexArray(_vaoCubo);
      GL.DrawArrays(PrimitiveType.Triangles, 0, QTD_VERTICES);
    }

    public void LiberarBuffers()
    {
      GL.DeleteBuffer(_vboCubo);
      GL.DeleteVertexArray(_vaoCubo);
    }

#if CG_Debug
    public override string ToString()
    {
      string retorno;
      retorno = "__ Objeto Cubo _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return (retorno);
    }
#endif

  }
}
