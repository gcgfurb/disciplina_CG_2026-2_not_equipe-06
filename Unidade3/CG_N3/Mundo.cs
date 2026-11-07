﻿/*
 As constantes dos pré-processors estão nos arquivos ".csproj"
 desse projeto e da CG_Biblioteca.
*/

using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace gcgcg
{
  public class Mundo : GameWindow
  {
    private static Objeto mundo = null;

    private char rotuloAtual = '?';
    private Dictionary<char, Objeto> grafoLista = [];
    private Objeto objetoSelecionado = null;
    private Poligono objetoNovo = null;
    private Vector2 mouseClique;       // posição do mouse ao pressionar o botão direito
    private bool arrastando = false;   // true quando o mouse se move com o botão direito pressionado
    private Transformacao4D matrizGrafo = new();

    // Cada aperto de tecla aplica um passo fixo.
    private const double PASSO_TRANSLACAO = 0.02;
    private const double PASSO_ESCALA = 1.1;
    private const double PASSO_ROTACAO = 5.0;

#if CG_Gizmo
    private readonly float[] _sruEixos =
    [
       0.0f,  0.0f,  0.0f, /* X- */      0.5f,  0.0f,  0.0f, /* X+ */
       0.0f,  0.0f,  0.0f, /* Y- */      0.0f,  0.5f,  0.0f, /* Y+ */
       0.0f,  0.0f,  0.0f, /* Z- */      0.0f,  0.0f,  0.5f  /* Z+ */
    ];
    private int _vertexBufferObject_sruEixos;
    private int _vertexArrayObject_sruEixos;

    // FPS
    private int frames = 0;
    private Stopwatch stopwatch = new();
#endif

    private Shader _shaderBranca;
    private Shader _shaderVermelha;
    private Shader _shaderVerde;
    private Shader _shaderAzul;
    private Shader _shaderCiano;
    private Shader _shaderMagenta;
    private Shader _shaderAmarela;

    public Mundo(GameWindowSettings gameWindowSettings, NativeWindowSettings nativeWindowSettings)
      : base(gameWindowSettings, nativeWindowSettings)
    {
      mundo ??= new Objeto(null, ref rotuloAtual); //padrão Singleton
    }

    protected override void OnLoad()
    {
      base.OnLoad();

      Utilitario.Diretivas();
#if CG_DEBUG      
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif

      GL.ClearColor(0.0f, 0.0f, 0.0f, 1.0f);

      #region Cores
      _shaderBranca = new Shader("Shaders/shader.vert", "Shaders/shaderBranca.frag");
      _shaderVermelha = new Shader("Shaders/shader.vert", "Shaders/shaderVermelha.frag");
      _shaderVerde = new Shader("Shaders/shader.vert", "Shaders/shaderVerde.frag");
      _shaderAzul = new Shader("Shaders/shader.vert", "Shaders/shaderAzul.frag");
      _shaderCiano = new Shader("Shaders/shader.vert", "Shaders/shaderCiano.frag");
      _shaderMagenta = new Shader("Shaders/shader.vert", "Shaders/shaderMagenta.frag");
      _shaderAmarela = new Shader("Shaders/shader.vert", "Shaders/shaderAmarela.frag");
      #endregion

#if CG_Gizmo
      #region Eixos: SRU  
      _vertexBufferObject_sruEixos = GL.GenBuffer();
      GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject_sruEixos);
      GL.BufferData(BufferTarget.ArrayBuffer, _sruEixos.Length * sizeof(float), _sruEixos, BufferUsageHint.StaticDraw);
      _vertexArrayObject_sruEixos = GL.GenVertexArray();
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
      GL.EnableVertexAttribArray(0);

      stopwatch.Start();
      #endregion
#endif

      // objetoSelecionado = null;
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
      base.OnRenderFrame(e);

      GL.Clear(ClearBufferMask.ColorBufferBit);

      matrizGrafo.AtribuirIdentidade();
      mundo.Desenhar(matrizGrafo, objetoSelecionado);

#if CG_Gizmo
      Gizmo_Sru3D();

      frames++;
      if (stopwatch.ElapsedMilliseconds >= 1000)
      {
#if CG_DEBUG
        // Console.WriteLine($"FPS: {frames}");
#endif
        frames = 0; 
        stopwatch.Restart();
      }
#endif
      SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
      base.OnUpdateFrame(e);

      // ☞ 396c2670-8ce0-4aff-86da-0f58cd8dcfdc   TODO: forma otimizada para teclado.
      // TODO: FPS, rotina para calcular o FPS
      // ☞ c9cd577f-826a-4fb2-909a-e6b1fb217b82

      #region Teclado
      var estadoTeclado = KeyboardState;
      if (estadoTeclado.IsKeyPressed(Keys.Escape))
        Close();

      #region Funções de apoio para o desenvolvimento. Não é do enunciado  
      if (estadoTeclado.IsKeyPressed(Keys.Space))
      {
        objetoSelecionado = Grafocena.GrafoCenaProximo(mundo, objetoSelecionado, grafoLista);
        if (objetoSelecionado != null)
          objetoSelecionado.ObjetoAtualizar();
      }

      if (estadoTeclado.IsKeyPressed(Keys.F))
        Grafocena.GrafoCenaImprimir(mundo, grafoLista);
      if (estadoTeclado.IsKeyPressed(Keys.T))
      {
#if CG_DEBUG
        if (objetoSelecionado != null)
          Console.WriteLine(objetoSelecionado);
        else
          Console.WriteLine("objetoSelecionado: MUNDO \n__________________________________\n");
#endif
      }

      if (estadoTeclado.IsKeyPressed(Keys.M) && objetoSelecionado != null)
        objetoSelecionado.MatrizImprimir();
      if (estadoTeclado.IsKeyPressed(Keys.I) && objetoSelecionado != null)
        objetoSelecionado.MatrizAtribuirIdentidade();
      if (estadoTeclado.IsKeyPressed(Keys.N) && objetoSelecionado != null)
        objetoSelecionado = null;
      #endregion

      // ## 2. Estrutura de dados: polígono
      // Quando pressionar a tecla Enter finaliza o desenho do novo polígono.  
      if (estadoTeclado.IsKeyPressed(Keys.Enter) && objetoNovo != null)
      {
        objetoNovo.RemoverUltimoPonto();    // descarta o vértice do rastro
        if (objetoNovo.PontosListaTamanho < 2)  // objeto deve ter no mínimo dois vértices
          objetoNovo.ObjetoRemover();
        else
          objetoNovo.Aberto = false;
        objetoNovo = null;
      }

      // ## 3. Estrutura de dados: polígono
      // Utilize a tecla D para remover o polígono selecionado.  
      if (estadoTeclado.IsKeyPressed(Keys.D) && objetoSelecionado != null)
      {
        objetoSelecionado.ObjetoRemover();
        objetoSelecionado = null;
      }

      // ## 4. Estrutura de dados: vértices mover
      // Utilize a posição do mouse junto com a tecla V para mover vértice mais próximo do polígono selecionado.  
      if (estadoTeclado.IsKeyDown(Keys.V) && objetoSelecionado != null)
      {
        Ponto4D sruPonto = Utilitario.NDC_TelaSRU(FramebufferSize.X, FramebufferSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
        sruPonto = objetoSelecionado.MatrizGlobalInversa(sruPonto);
        objetoSelecionado.PontoMaisPerto(sruPonto, false);
      }

      // ## 5. Estrutura de dados: vértices remover
      // Utilize a tecla E para remover o vértice do polígono selecionado mais próximo do ponto do mouse.  
      if (estadoTeclado.IsKeyPressed(Keys.E) && objetoSelecionado != null)
      {
        Ponto4D sruPonto = Utilitario.NDC_TelaSRU(FramebufferSize.X, FramebufferSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
        sruPonto = objetoSelecionado.MatrizGlobalInversa(sruPonto);
        if (objetoSelecionado.PontoMaisPerto(sruPonto, true) == -1)   // restou menos de 2 vértices: objeto removido
          objetoSelecionado = null;
      }

      // ## 7. Interação: desenho
      // Utilize a tecla P para poder mudar o polígono selecionado para aberto ou fechado.  
      if (estadoTeclado.IsKeyPressed(Keys.P) && objetoSelecionado != null)
      {
        (objetoSelecionado as Poligono)?.AlternarAberto();
      }

      // ## 8. Interação: cores
      // Utilize o teclado (teclas R=vermelho,G=verde,B=azul) para trocar as cores dos polígonos selecionado.  
      if (estadoTeclado.IsKeyPressed(Keys.R) && objetoSelecionado != null)  // R=vermelho
        objetoSelecionado.ShaderObjeto = _shaderVermelha;
      if (estadoTeclado.IsKeyPressed(Keys.G) && objetoSelecionado != null)  // G=verde
        objetoSelecionado.ShaderObjeto = _shaderVerde;
      if (estadoTeclado.IsKeyPressed(Keys.B) && objetoSelecionado != null)  // B=azul
        objetoSelecionado.ShaderObjeto = _shaderAzul;

      // ## 10. Transformações Geométricas: translação
      // Utilizando as teclas das setas direcionais (cima/baixo,direita,esquerda) movimente o polígono selecionado.  
      if (estadoTeclado.IsKeyPressed(Keys.Left) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(-PASSO_TRANSLACAO, 0, 0);
      if (estadoTeclado.IsKeyPressed(Keys.Right) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(PASSO_TRANSLACAO, 0, 0);
      if (estadoTeclado.IsKeyPressed(Keys.Up) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0, PASSO_TRANSLACAO, 0);
      if (estadoTeclado.IsKeyPressed(Keys.Down) && objetoSelecionado != null)
        objetoSelecionado.MatrizTranslacaoXYZ(0, -PASSO_TRANSLACAO, 0);
      // ## 11. Transformações Geométricas: escala
      // Utilizando as teclas PageUp/PageDown redimensione o polígono selecionado em relação ao SRU.  [TODO: testar]
      if (estadoTeclado.IsKeyPressed(Keys.PageUp) && objetoSelecionado != null)
        objetoSelecionado.MatrizEscalaXYZ(PASSO_ESCALA, PASSO_ESCALA, 1);
      if (estadoTeclado.IsKeyPressed(Keys.PageDown) && objetoSelecionado != null)
        objetoSelecionado.MatrizEscalaXYZ(1 / PASSO_ESCALA, 1 / PASSO_ESCALA, 1);
      // Utilizando as teclas Home/End redimensione o polígono selecionado em relação ao centro da sua BBox.  [TODO: testar]
      if (estadoTeclado.IsKeyPressed(Keys.Home) && objetoSelecionado != null)
        (objetoSelecionado as Poligono)?.EscalarNoCentroBBox(PASSO_ESCALA);
      if (estadoTeclado.IsKeyPressed(Keys.End) && objetoSelecionado != null)
        (objetoSelecionado as Poligono)?.EscalarNoCentroBBox(1 / PASSO_ESCALA);
      // ## 12. Transformações Geométricas: rotação
      // Utilizando as teclas numéricas 1 e 2 gire o polígono selecionado em relação ao SRU.
      if (estadoTeclado.IsKeyPressed(Keys.D1) && objetoSelecionado != null)
        objetoSelecionado.MatrizRotacao(PASSO_ROTACAO);
      if (estadoTeclado.IsKeyPressed(Keys.D2) && objetoSelecionado != null)
        objetoSelecionado.MatrizRotacao(-PASSO_ROTACAO);
      // Utilizando as teclas numéricas 3 e 4 gire o polígono selecionado em relação ao centro da sua BBox.
      if (estadoTeclado.IsKeyPressed(Keys.D3) && objetoSelecionado != null)
        (objetoSelecionado as Poligono)?.RotacionarNoCentroBBox(PASSO_ROTACAO);
      if (estadoTeclado.IsKeyPressed(Keys.D4) && objetoSelecionado != null)
        (objetoSelecionado as Poligono)?.RotacionarNoCentroBBox(-PASSO_ROTACAO);
      #endregion

      #region  Mouse

      // ## 2. Estrutura de dados: polígono
      // Utilize o mouse para clicar na tela com botão direito e poder desenhar um novo polígono.  
      if (MouseState.IsButtonPressed(MouseButton.Right))
      {
#if CG_DEBUG
        Console.WriteLine("MouseState.IsButtonDown(MouseButton.Right)");
#endif
        mouseClique = MousePosition;
        arrastando = false;
        if (objetoNovo == null)
        {
          // Se houver polígono selecionado, o novo polígono é filho dele (grafo de cena).
          Ponto4D sruPonto = Utilitario.NDC_TelaSRU(FramebufferSize.X, FramebufferSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
          objetoNovo = new Poligono(objetoSelecionado ?? mundo, ref rotuloAtual, [new Ponto4D(), new Ponto4D()]);
          objetoNovo.Aberto = true;   // aberto durante o desenho, para o rastro ficar visível
          sruPonto = objetoNovo.MatrizGlobalInversa(sruPonto);
          objetoNovo.PontosAlterar(sruPonto, 0);
          objetoNovo.PontosAlterar(new Ponto4D(sruPonto.X, sruPonto.Y, sruPonto.Z), 1);   // vértice de rastro
        }
      }
      // ## 6. Visualização: rastro
      // Exiba o “rasto” ao desenhar os segmentos do polígono.  
      // Só há rastro ao arrastar (mouse se move com o botão pressionado); um clique simples não deixa rastro.
      if (MouseState.IsButtonDown(MouseButton.Right) && objetoNovo != null)
      {
        if (MousePosition != mouseClique)
          arrastando = true;
        if (arrastando)
        {
          Ponto4D sruPonto = Utilitario.NDC_TelaSRU(FramebufferSize.X, FramebufferSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
          sruPonto = objetoNovo.MatrizGlobalInversa(sruPonto);
          objetoNovo.AtribuirUltimoPonto(sruPonto);
        }
      }
      // Ao soltar o botão o vértice é adicionado na posição do mouse (clique simples ou fim do arrasto).
      if (MouseState.IsButtonReleased(MouseButton.Right) && objetoNovo != null)
      {
        Ponto4D sruPonto = Utilitario.NDC_TelaSRU(FramebufferSize.X, FramebufferSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
        sruPonto = objetoNovo.MatrizGlobalInversa(sruPonto);
        Ponto4D anterior = objetoNovo.PontosId(objetoNovo.PontosListaTamanho - 2);   // último vértice fixado
        if (Matematica.DistanciaQuadrado(sruPonto, anterior) > 0)
        {
          objetoNovo.AtribuirUltimoPonto(sruPonto);
          objetoNovo.PontosAdicionar(new Ponto4D(sruPonto.X, sruPonto.Y, sruPonto.Z));   // novo vértice de rastro
        }
        else  // soltou no mesmo ponto do último vértice (ex.: o clique que criou o polígono): sem vértice novo
          objetoNovo.AtribuirUltimoPonto(new Ponto4D(anterior.X, anterior.Y, anterior.Z));
        arrastando = false;
      }

      // ## 9. Interação: BBox
      // Utilize o mouse para clicar na tela com botão esquerdo para selecionar o polígono testando primeiro se o ponto do mouse está dentro da BBox do polígono e depois usando o algoritmo Scan Line.  
      // Caso o polígono seja selecionado se deve exibir a sua BBbox, caso contrário a variável objetoSelecionado deve ser "null", e assim nenhum contorno de BBox deve ser exibido.  
      if (MouseState.IsButtonPressed(MouseButton.Left) && objetoNovo == null)
      {
#if CG_DEBUG
        Console.WriteLine("MouseState.IsButtonPressed(MouseButton.Left)");
#endif

        Console.WriteLine("__ Valores do Espaço de Tela");
        Console.WriteLine("Vector2i windowSize: " + FramebufferSize);

        Console.WriteLine("Vector2 mousePosition: " + MousePosition);

        Ponto4D sruPonto = Utilitario.NDC_TelaSRU(FramebufferSize.X, FramebufferSize.Y, new Ponto4D(MousePosition.X, MousePosition.Y));
        Console.WriteLine("Vector2 mousePosition (SRU): " + sruPonto.X + ", " + sruPonto.Y);

        // BBox e Scan Line (Objeto.ScanLine testa a BBox primeiro). Se nada for atingido, fica null.
        objetoSelecionado = null;
        mundo.ScanLine(sruPonto, ref objetoSelecionado);
        if (objetoSelecionado != null)
          objetoSelecionado.ObjetoAtualizar();
      }

      #endregion
    }

    protected override void OnResize(ResizeEventArgs e)
    {
      base.OnResize(e);

#if CG_DEBUG      
      Console.WriteLine("Tamanho interno da janela de desenho: " + FramebufferSize.X + "x" + FramebufferSize.Y);
#endif
      GL.Viewport(0, 0, FramebufferSize.X, FramebufferSize.Y);
    }

    protected override void OnUnload()
    {
      mundo.OnUnload();

      GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
      GL.BindVertexArray(0);
      GL.UseProgram(0);

#if CG_Gizmo
      GL.DeleteBuffer(_vertexBufferObject_sruEixos);
      GL.DeleteVertexArray(_vertexArrayObject_sruEixos);
#endif

      GL.DeleteProgram(_shaderBranca.Handle);
      GL.DeleteProgram(_shaderVermelha.Handle);
      GL.DeleteProgram(_shaderVerde.Handle);
      GL.DeleteProgram(_shaderAzul.Handle);
      GL.DeleteProgram(_shaderCiano.Handle);
      GL.DeleteProgram(_shaderMagenta.Handle);
      GL.DeleteProgram(_shaderAmarela.Handle);

      base.OnUnload();
    }

    private void Gizmo_Sru3D()
    {
#if CG_Gizmo
#if CG_OpenGL
      var transform = Matrix4.Identity;
      GL.BindVertexArray(_vertexArrayObject_sruEixos);
      // EixoX
      _shaderVermelha.SetMatrix4("transform", transform);
      _shaderVermelha.Use();
      GL.DrawArrays(PrimitiveType.Lines, 0, 2);
      // EixoY
      _shaderVerde.SetMatrix4("transform", transform);
      _shaderVerde.Use();
      GL.DrawArrays(PrimitiveType.Lines, 2, 2);
      // EixoZ
      _shaderAzul.SetMatrix4("transform", transform);
      _shaderAzul.Use();
      GL.DrawArrays(PrimitiveType.Lines, 4, 2);
#endif
#endif
    }

  }
}
