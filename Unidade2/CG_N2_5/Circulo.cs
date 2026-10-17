using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
  internal class Circulo : Objeto
  {
    private const int PONTOS_QTD = 72;
    private readonly double raio;

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio) : this(_paiRef, ref _rotulo, _raio, new Ponto4D(0, 0))
    {

    }

    public Circulo(Objeto _paiRef, ref char _rotulo, double _raio, Ponto4D ptoDeslocamento) : base(_paiRef, ref _rotulo)
    {
      raio = _raio;
      PrimitivaTipo = PrimitiveType.LineLoop;
      PrimitivaTamanho = 1;
      Atualizar(ptoDeslocamento);
    }

    public void Atualizar(Ponto4D ptoDeslocamento)
    {
      pontosLista.Clear();
      double passoAngular = 360.0 / PONTOS_QTD;
      for (int i = 0; i < PONTOS_QTD; i++)
      {
        Ponto4D ponto = Matematica.GerarPtosCirculo(passoAngular * i, raio);
        ponto.X += ptoDeslocamento.X;
        ponto.Y += ptoDeslocamento.Y;
        pontosLista.Add(ponto);
      }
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