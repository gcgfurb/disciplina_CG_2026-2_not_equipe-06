using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;
using System;
using System.Collections.Generic;

namespace gcgcg
{
  internal class Poligono : Objeto
  {
    public Poligono(Objeto _paiRef, ref char _rotulo, List<Ponto4D> pontosPoligono) : base(_paiRef, ref _rotulo)
    {
      PrimitivaTipo = PrimitiveType.LineLoop;
      PrimitivaTamanho = 1;
      base.pontosLista = pontosPoligono;
      Atualizar();
    }

    private void Atualizar()
    {

      base.ObjetoAtualizar();
    }

    // Aberto: LineStrip. Fechado: LineLoop.
    public bool Aberto
    {
      get => PrimitivaTipo == PrimitiveType.LineStrip;
      set => PrimitivaTipo = value ? PrimitiveType.LineStrip : PrimitiveType.LineLoop;
    }

    public void AlternarAberto()
    {
      Aberto = !Aberto;
    }

    // Vértice de rastro (o último, que acompanha o mouse)
    public void AtribuirUltimoPonto(Ponto4D pto)
    {
      PontosAlterar(pto, PontosListaTamanho - 1);
    }

    public void RemoverUltimoPonto()
    {
      pontosLista.RemoveAt(pontosLista.Count - 1);
      ObjetoAtualizar();
    }

    // Centro da BBox (coordenadas globais) levado ao espaço do pai, onde a matriz do objeto é aplicada.
    // (MatrizEscalaXYZBBox/MatrizRotacaoZBBox da biblioteca usam o centro global como pivô local e
    // deslocam o objeto quando ele já possui translação acumulada.)
    private Ponto4D CentroBBoxNoEspacoDoPai()
    {
      Bbox().Atualizar(ObjetoMatrizGlobal(), pontosLista);
      Ponto4D centro = new(Bbox().ObterCentro.X, Bbox().ObterCentro.Y, Bbox().ObterCentro.Z);
      Transformacao4D globalPai = new();
      globalPai.AtribuirDados(paiRef.ObjetoMatrizGlobal().ObterDados());   // cópia: Inversa() altera a matriz
      globalPai.Inversa();
      return globalPai.MultiplicarPonto(centro);
    }

    // ## 11. Escala em relação ao centro da BBox
    public void EscalarNoCentroBBox(double fator)
    {
      Ponto4D c = CentroBBoxNoEspacoDoPai();
      MatrizTranslacaoXYZ(-c.X, -c.Y, 0);
      MatrizEscalaXYZ(fator, fator, 1);
      MatrizTranslacaoXYZ(c.X, c.Y, 0);
    }

    // ## 12. Rotação em relação ao centro da BBox
    public void RotacionarNoCentroBBox(double graus)
    {
      Ponto4D c = CentroBBoxNoEspacoDoPai();
      MatrizTranslacaoXYZ(-c.X, -c.Y, 0);
      MatrizRotacao(graus);
      MatrizTranslacaoXYZ(c.X, c.Y, 0);
    }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto Poligono _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

  }
}
