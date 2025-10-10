namespace ANPS.Lib.Models
{
    public class DiretivaDeModelagem
    {
        public bool Incluir { get; set; }
        public string NomeFinal { get; set; }
        public object ValorTransformado { get; set; }

        public DiretivaDeModelagem(bool Incluir, string NomeFinal, object ValorTransformado)
        {
            this.Incluir = Incluir;
            this.NomeFinal = NomeFinal;
            this.ValorTransformado = ValorTransformado;
        }
    }
}
