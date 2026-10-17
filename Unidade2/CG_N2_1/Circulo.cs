using System;
using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal class Circulo : Objeto
  {
    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio) : this(_paiRef, ref _rotulo, _raio, new Ponto4D(0, 0))
    {

    }

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio, Ponto4D ptoDeslocamento) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.Points;
      PrimitivaTamanho = 5;
      double passo_angular = 360.0 / 72.0;

      for (int i = 0; i < 72; i++)
      {        
        double angulo = passo_angular * i;
        Ponto4D ponto = Matematica.GerarPtosCirculo(angulo, _raio);
        
        ponto.X += ptoDeslocamento.X;
        ponto.Y += ptoDeslocamento.Y;
        base.PontosAdicionar(ponto);
      }
      Atualizar();

    }

    private void Atualizar()
    {
      base.ObjetoAtualizar();
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto Circulo _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
