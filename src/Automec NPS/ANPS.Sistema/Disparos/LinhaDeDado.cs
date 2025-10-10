using Pnukee.Framework.Net;

namespace ANPS.Sistema.Disparos
{
    internal class LinhaDeDado
    {
        public int NumerLinha { get; }
        public string Telefone { get; }
        public string[] Variaveis { get; }
        public string Erro { get; private set; }
        public bool EhLinhaVazia { get; private init; }

        public bool Valida => this.Erro.IsNullOrEmpty();
        public LinhaDeDado(int NumerLinha, string Telefone, params string[] Variaveis)
        {
            this.NumerLinha = NumerLinha;
            this.Telefone = Telefone.SomenteNumeros();
            this.Variaveis = Variaveis;
        }

        private LinhaDeDado(int NumerLinha)
        {
            this.NumerLinha = NumerLinha;
        }

        public static LinhaDeDado LinhaVazia(int NumeroLinha)
        {
            return new LinhaDeDado(NumeroLinha)
            {
                Erro = "Linha vazia",
                EhLinhaVazia = true
            };
        }


        public static LinhaDeDado TelefoneInvalido(int NumeroLinha, string Erro)
        {
            return new LinhaDeDado(NumeroLinha)
            {
                Erro = $"Telefone inválido ({Erro})",
            };
        }

        public void Invalidar(string Erro)
        {
            if (!this.Valida) throw new InvalidOperationException("A linha já é inválida");

            this.Erro = Erro;

        }

        public void InvalidarDuplicado()
        {
            if (!this.Valida) throw new InvalidOperationException("A linha já é inválida");
            this.Erro = "Registro válido porém duplicado";
        }

        public string ToCSV()
        {
            if (Valida) return $"{this.NumerLinha},{this.Telefone},{string.Join(',', this.Variaveis)}";
            return $"{this.NumerLinha},{Erro}";
        }
    }
}
