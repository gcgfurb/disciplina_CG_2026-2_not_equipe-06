using CG_Biblioteca;
using OpenTK.Graphics.OpenGL4;

namespace gcgcg
{
    internal class SrPalito : Objeto
    {
        private double angulo = 45;
        private double raio = 0.5;
        private Ponto4D ptoPe = new Ponto4D(0, 0);
        private Ponto4D ptoCabeca;


        public SrPalito(Objeto _paiRef, ref char _rotulo) : base(_paiRef, ref _rotulo)
        {
            ptoCabeca = Matematica.GerarPtosCirculo(angulo, raio);
            PrimitivaTipo = PrimitiveType.Lines;
            PrimitivaTamanho = 1;

            base.PontosAdicionar(ptoPe);
            base.PontosAdicionar(ptoCabeca);
            Atualizar();
        }

        private void Atualizar()
        {
            ptoCabeca = Matematica.GerarPtosCirculo(angulo, raio);
            ptoCabeca.X += ptoPe.X;
            ptoCabeca.Y += ptoPe.Y;

            base.PontosAlterar(ptoPe, 0);
            base.PontosAlterar(ptoCabeca, 1);
            base.ObjetoAtualizar();
        }
        public void AtualizarPe(double peInc)
        {
            ptoPe.X += peInc;
            Atualizar();
        }

        public void AtualizarRaio(double raioInc)
        {
            raio += raioInc;
            Atualizar();

        }

        public void AtualizarAngulo(double anguloInc)
        {
            angulo += anguloInc;
            Atualizar();
        }

#if CG_DEBUG
    public override string ToString()
    {
      System.Console.WriteLine("__________________________________ \n");
      string retorno;
      retorno = "__ Objeto SegReta _ Tipo: " + PrimitivaTipo + " _ Tamanho: " + PrimitivaTamanho + "\n";
      retorno += base.ImprimeToString();
      return retorno;
    }
#endif

    }
}
