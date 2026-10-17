using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;

namespace gcgcg
{
  internal class SplineBezier : Objeto
  {
    private const int PONTOS_CONTROLE_QTD = 4;
    private int ptoSelecionado = 0;
    private char rotuloAtual;
    private readonly int splineQtdPtoMax = 10;
    private int splineQtdPto = 10;

    private double[,] bezierPesos;

    private readonly List<Ponto4D> ptosControle = [];
    private readonly List<Ponto> ptosGraficos = [];
    private Poligono poliedroControle;


    private static readonly int[] ordemCurva = [1, 2, 3, 0];

    public SplineBezier(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineStrip;
      PrimitivaTamanho = 1;

      ShaderObjeto = Mundo._shaderAmarela;

      rotuloAtual = _rotulo;

      ptosControle.Add(new Ponto4D(0.5, -0.5));//inferior direito (selecionado inicial)
      ptosControle.Add(new Ponto4D(-0.5, -0.5));//inferior esquerdo
      ptosControle.Add(new Ponto4D(-0.5, 0.5));//superior esquerdo
      ptosControle.Add(new Ponto4D(0.5, 0.5));//superior direito

      PoliedroControle();
      PontosControle();
      BezierMatrizPeso();
      Atualizar();

      _rotulo = rotuloAtual;
    }

    public void SplineQtdPto(int inc)
    {
      int novo = Math.Clamp(splineQtdPto + inc, 1, splineQtdPtoMax);
      if (novo == splineQtdPto)
        return;
      splineQtdPto = novo;
      BezierMatrizPeso();
      Atualizar();
    }

    private void BezierMatrizPeso()
    {
      bezierPesos = new double[splineQtdPto + 1, PONTOS_CONTROLE_QTD];
      for (int i = 0; i <= splineQtdPto; i++)
      {
        double t = (double)i / splineQtdPto;
        double u = 1.0 - t;
        bezierPesos[i, 0] = u * u * u;
        bezierPesos[i, 1] = 3 * t * u * u;
        bezierPesos[i, 2] = 3 * t * t * u;
        bezierPesos[i, 3] = t * t * t;
      }
    }

    private void PontosControle()
    {
      for (int i = 0; i < PONTOS_CONTROLE_QTD; i++)
      {
        Ponto ponto = new(this, ref rotuloAtual, new Ponto4D(ptosControle[i].X, ptosControle[i].Y));
        ptosGraficos.Add(ponto);
      }
      PontoSelecionadoCor();
    }

    private void PoliedroControle()
    {
      List<Ponto4D> pontos = [];
      foreach (int idx in ordemCurva)
        pontos.Add(new Ponto4D(ptosControle[idx].X, ptosControle[idx].Y));

      poliedroControle = new Poligono(this, ref rotuloAtual, pontos)
      {
        PrimitivaTipo = PrimitiveType.LineStrip,
        ShaderObjeto = Mundo._shaderCiano
      };
    }

    private void PontoSelecionadoCor()
    {
      for (int i = 0; i < ptosGraficos.Count; i++)
        ptosGraficos[i].ShaderObjeto = (i == ptoSelecionado) ? Mundo._shaderVermelha : Mundo._shaderBranca;
    }

    public void Atualizar()
    {
      pontosLista.Clear();
      for (int i = 0; i <= splineQtdPto; i++)
      {
        double x = 0, y = 0;
        for (int j = 0; j < PONTOS_CONTROLE_QTD; j++)
        {
          x += bezierPesos[i, j] * ptosControle[ordemCurva[j]].X;
          y += bezierPesos[i, j] * ptosControle[ordemCurva[j]].Y;
        }
        pontosLista.Add(new Ponto4D(x, y));
      }
      base.ObjetoAtualizar();
    }

    public void AtualizarSpline(Ponto4D ptoInc, bool proximo)
    {
      if (proximo)
      {
        ptoSelecionado = (ptoSelecionado + 1) % PONTOS_CONTROLE_QTD;
        PontoSelecionadoCor();
        return;
      }

      Ponto4D novo = new(ptosControle[ptoSelecionado].X + ptoInc.X, ptosControle[ptoSelecionado].Y + ptoInc.Y);
      ptosControle[ptoSelecionado] = novo;
      ptosGraficos[ptoSelecionado].PontosAlterar(new Ponto4D(novo.X, novo.Y), 0);
      poliedroControle.PontosAlterar(new Ponto4D(novo.X, novo.Y), Array.IndexOf(ordemCurva, ptoSelecionado));
      Atualizar();
    }

    public void Mover(double dx, double dy) => AtualizarSpline(new Ponto4D(dx, dy), false);
    public void ProximoPonto() => AtualizarSpline(new Ponto4D(), true);

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto Spline _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += "ptoSelecionado: " + ptoSelecionado + " _ splineQtdPto: " + splineQtdPto + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
