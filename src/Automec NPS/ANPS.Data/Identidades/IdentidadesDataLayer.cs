using ANPS.Data.Auth.Fillers;
using ANPS.Data.Identidades.Fillers;
using ANPS.Data.Identidades.SaverSets;
using ANPS.Lib.Extensoes;
using ANPS.Shared.Conectores;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.DTOs.Identidades;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Pnukee.Framework.Net.Utils;
using Serilog;
using StackExchange.Redis.Extensions.Core.Abstractions;

namespace ANPS.Data.Identidades
{
    public class IdentidadesDataLayer : DataLayer
    {
        private readonly IRedisDatabase _Redis;

        public IdentidadesDataLayer(Conectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
            _Redis = Conectores.Redis;
        }

        public Task<OperadorReg[]> ObterTodosOsOperadores(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterTodosOsOperadores(ClienteID));
            return new OperadorRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }

        public Task<AssociacaoOperadorClienteReg[]> ObterTodasAssociacoesDoCliente(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterTodasAssociacoesDoCliente(SQLBuilder, ClienteID));
            return new AssociacaoOperadorClienteRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<OperadorReg[]> ObterOperadores(int[] OperadoresIDs)
        {
            if (!OperadoresIDs.SafeAny()) return Task.FromResult<OperadorReg[]>([]);

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterOperadores(SQLBuilder, OperadoresIDs));
            return new OperadorRegFiller(DP).ObterListaPopuladaAsync().IgnoreCtx();
        }
        public async Task<AssociacaoOperadorClienteReg> ObterAssociacaoOperadorReg(int OperadorID, int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterAssociacaoOperadorReg(SQLBuilder, OperadorID, ClienteID));
            return await new AssociacaoOperadorClienteRegFiller(DP).ObterObjetoPopuladoAsync().IgnoreCtx();
        }

        public Task<ClienteMetaData> ObterClienteMetaData(int ClienteID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterClienteMetaData(SQLBuilder, ClienteID));
            return new ClienteMetaDataFiller(DP).ObterObjetoPopuladoAsync().IgnoreCtx();
        }

        public Task<RetornoDeOperacao<OperadorReg>> SalvarOperador(OperadorReg Operador) =>
            Salvar(new OperadorSaverSet(Operador));

        public Task<RetornoDeOperacao<ContaDeOperadorReg>> CriarContaDeOperador(ContaDeOperadorReg ContaDeOperador)
        {
            var SenhaHash = Pnukee.Auth.AuthService.GerarNovoHashDeSenha(ContaDeOperador.Username, ContaDeOperador.Senha);
            return Salvar(new ContaDeOperadorSaverSet(ContaDeOperador, SenhaHash));
        }


        public Task<RetornoDeOperacao<VinculoDeOperadorReg>> AssociarOperadorAoCliente(VinculoDeOperadorReg Vinculo) =>
            Salvar(new VinculoOperadorClienteSaverSet(Vinculo));

        public Task<OperadorReg> ObterOperador(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterOperador(SQLBuilder, OperadorID));
            return new OperadorRegFiller(DP).ObterObjetoPopuladoAsync();
        }

        public Task<ContaDeOperadorReg> ObterContaDeOperador(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterContaDeOperador(SQLBuilder, OperadorID));
            return new ContaDeOperadorFiller(DP).ObterObjetoPopuladoAsync();
        }

        public Task<AssociacaoOperadorClienteReg> ObterAssociacao(int ClienteID, int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterAssociacao(SQLBuilder, ClienteID, OperadorID));
            return new AssociacaoOperadorClienteRegFiller(DP).ObterObjetoPopuladoAsync();
        }

        public async Task<RetOk> AlterarContaDeOperador(ContaDeOperadorReg Conta)
        {
            return (await Salvar(new ContaDeOperadorSaverSet(Conta))).ToRetOk();
        }

        public async Task<RetOk> AlterarAssociacaoClienteOperador(VinculoDeOperadorReg Vinculo)
        {
            return (await Salvar(new VinculoOperadorClienteSaverSet(Vinculo))).ToRetOk();
        }
        public Task<ClienteMetaData[]> ObterClientesMetaDataPelosDepartamentosIDs(int[] DepartamentosIDs)
        {
            if (!DepartamentosIDs.SafeAny()) return Task.FromResult(Array.Empty<ClienteMetaData>());
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterClientesMetaDataPelosDepartamentosIDs(DepartamentosIDs));
            return new ClienteMetaDataFiller(DP).ObterListaPopuladaAsync();
        }

        public async Task<(int ClienteID, int DepartamentoID)[]> ObterClientesDptoMap(int[] DepartamentoIDs)
        {
            using var TBL = await BDConector.ObterDataTableAsync(SQLProv.ObterClientesDptoMap(DepartamentoIDs)).IgnoreCtx();
            return TBL.ToArray((Row) => ((int)Row[0], (int)Row[1]));
        }

        public Task<RetOk> AlterarSenha(int OperadorID, string HashSenha)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.AlterarSenha(OperadorID, HashSenha)).IgnoreCtx();
        }
    }
}
