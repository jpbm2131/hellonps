using ANPS.Data.Auth.Fillers;
using ANPS.Lib.Extensoes;
using ANPS.Lib.Loggers;
using ANPS.Shared.Conectores;
using ANPS.Shared.DTOs.Auth;
using Pnukee.Auth.Permissoes;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace ANPS.Data.Auth
{
    public class AuthDataLayer : DataLayer
    {
        public AuthDataLayer(Conectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }

        public async Task<ContaDeOperadorReg> ObterContaDoOperadorPeloUsername(string Usuario, int IgnorarParaID = 0)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterContaDoOperadorPeloUsername(SQLBuilder, Usuario, IgnorarParaID));
            return await new ContaDeOperadorFiller(DP).ObterObjetoPopuladoAsync().IgnoreCtx();
        }

        public async Task<AssociacaoOperadorClienteReg[]> ObterAssociacoesDoOperador(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterAssociacoesDoOperador(SQLBuilder, OperadorID));
            return await new AssociacaoOperadorClienteRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public async Task<RetOk> RegistrarUltimoAcesso(int OperadorID, int? AssociacaoID)
        {
            try
            {
                var Ret1 = await BDConector.ExecutarSQLAsync(SQLProvAuth.RegistrarUltimoAcessoOperador(OperadorID)).IgnoreCtx();
                if (AssociacaoID is null) return Ret1;

                var Ret2 = await BDConector.ExecutarSQLAsync(SQLProvAuth.RegistrarUltimoAcessoAssociacao(AssociacaoID.Value)).IgnoreCtx();

                if (!Ret1 || !Ret2)
                {
                    return new RetOk(this.Log.ToErrorException(new InvalidOperationException("Ocorreu um ou mais erros no processo de atualização do ultimo login")));
                }

                return new RetOk();
            } catch (Exception Ex)
            {
                return new RetOk(Ex);
            }


        }

        public Task<RetOk> AtualizarPassword(int OperadorID, string NovaSenhaHash)
        {
            return BDConector.ExecutarSQLAsync(SQLProvAuth.AtualizarPassword(OperadorID, NovaSenhaHash));
        }

        public async Task<IPermissao[]> ObterPermissoesDoSistema()
        {

            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterPermissoesDoSistema(SQLBuilder));
            return await new PermissaoFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();

        }

        public async Task<IReadOnlyObjetoNomeIndex[]> ObterEscoposDoOperador(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterEscoposDoOperadorAtivos(SQLBuilder, OperadorID));
            return await new ObjetoNomeIndexFiller(DP, "clienteid", "cliente_nome").ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task<ContaDeOperadorReg[]> ObterContasDosOperadores(int[] OperadoresIDs)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProvAuth.ObterContasDosOperadores(SQLBuilder, OperadoresIDs));
            return new ContaDeOperadorFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }
    }
}
