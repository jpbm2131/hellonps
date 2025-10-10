using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Auth.Fillers
{
    internal class AssociacaoOperadorClienteRegFiller : DataFiller<AssociacaoOperadorClienteReg>
    {
        public AssociacaoOperadorClienteRegFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public AssociacaoOperadorClienteRegFiller(DataPackSource DataPackSource, AssociacaoOperadorClienteReg Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<AssociacaoOperadorClienteReg>

        protected override void Popular(AssociacaoOperadorClienteReg O, DataPack Dados)
        {
            O.RegistroID = Dados.ObterDataInt("registroid");
            O.OperadorID = Dados.ObterDataInt("operadorid");
            O.ClienteID = Dados.ObterDataInt("clienteid");
            O.AssociacaoBloqueada = Dados.ObterDataBol("associacao_bloqueada");
            O.ClassesDeAcesso = Dados.ObterEnum<ClassesDeAcesso>("classeacesso");
            O.Permissoes = Dados.ObterArray<byte>("permissoes");
            O.Proibicoes = Dados.ObterArray<byte>("proibicoes");
            O.ClienteNome = Dados.ObterDataString("cliente_nome");
            O.OperadorNome = Dados.ObterDataString("operador_nome");
            O.ClienteBloqueado = Dados.ObterDataBol("cliente_bloqueado");
        }


        #endregion
    }

}
