namespace SD.BackOffice.Code.Gerais
{
    public class BlocoDeScript
    {
        public string Script { get; }

        public BlocoDeScript(string Script, PosicoesDeScript Posicao)
        {
            if (string.IsNullOrWhiteSpace(Script)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(Script));

            switch (Posicao)
            {
                case PosicoesDeScript.PRE_ESSENCIAIS:
                    this.InitScript = true;
                    break;
                case PosicoesDeScript.PRE_SCRIPTS_PAGINA:
                    this.PreScript = true;
                    break;
                case PosicoesDeScript.POS_SCRIPTS_PAGINA:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(Posicao), Posicao, null);
            }
            this.Script = Script;
        }

        public bool PreScript { get; set; }
        public bool InitScript { get; set; }

        public override string ToString()
        {
            return Script;
        }

    }

    public enum PosicoesDeScript
    {
        PRE_ESSENCIAIS,
        PRE_SCRIPTS_PAGINA,
        POS_SCRIPTS_PAGINA
    }
}