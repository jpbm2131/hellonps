using ANPS.Shared.DTOs.Auth;
using Pnukee.Framework.Net.Data.DataSavers;

namespace ANPS.Data.Identidades.SaverSets
{
    internal class ContaDeOperadorSaverSet : SaverSet<ContaDeOperadorReg>
    {
        private readonly string _HashDeSenha;
        private readonly bool _EhNovoCadastro;

        //Para atualizações
        public ContaDeOperadorSaverSet(ContaDeOperadorReg OrigemDeDados) : base(OrigemDeDados)
        {
        }

        //Para novos registros
        public ContaDeOperadorSaverSet(ContaDeOperadorReg OrigemDeDados, string HashDeSenha) : base(OrigemDeDados)
        {

            if (string.IsNullOrWhiteSpace(HashDeSenha)) throw new ArgumentException("Value cannot be null or whitespace.", nameof(HashDeSenha));
            _HashDeSenha = HashDeSenha;
            _EhNovoCadastro = true;

        }

        #region Overrides of SaverSet<ContaDeOperadorReg>

        public override SaverPackInfo ObterSaverPackInfo()
        {
            var SP = CriarSaverPackInfo("operadores_contas", "operadorid");

            var o = this.OrigemDeDados;

            SP.IDDeRetorno = o.RegistroID;

            SP.Campos.Adicionar("username", o.Username, BDDataTypes.STRING);
            SP.Campos.Adicionar("authflags", (int)o.AuthFlags, BDDataTypes.INT);
            SP.Campos.Adicionar("bloqueado", o.Bloqueado, BDDataTypes.BOOLEAN);

            if (_EhNovoCadastro)
            {
                SP.NovoRegistro = true;
                SP.Campos.Adicionar("operadorid", o.RegistroID, BDDataTypes.INT);
                SP.Campos.Adicionar("senha", _HashDeSenha, BDDataTypes.STRING);
            }

            return SP;


        }

        #endregion
    }
}
