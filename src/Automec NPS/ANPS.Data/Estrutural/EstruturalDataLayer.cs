using ANPS.Data.Estrutural.Fillers;
using ANPS.Data.Estrutural.SaverSets;
using ANPS.Shared.Conectores;
using ANPS.Shared.DTOs.Estrutural;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;
using Serilog;

namespace ANPS.Data.Estrutural
{
    public class EstruturalDataLayer : DataLayer
    {
        public EstruturalDataLayer(Conectores Conectores, ILogger Logger) : base(Conectores, Logger)
        {
        }

        public Task<EstabelecimentoReg[]> ObterEstabelecimentos(int ClienteID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterEstabelecimentos(SQLBuilder, ClienteID));
            return new EstabelecimentoRegFiller(DP).ObterListaPopuladaAsync();

        }

        public Task<RetornoDeOperacao<EstabelecimentoReg>> SalvarEstabelecimento(EstabelecimentoReg Estabelecimento)
        {
            return Salvar(new EstabelecimentoSaverSet(Estabelecimento));
        }

        public Task<EstabelecimentoReg> ObterEstabelecimento(int EstabelecimentoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterEstabelecimento(SQLBuilder, EstabelecimentoID));
            return new EstabelecimentoRegFiller(DP).ObterObjetoPopuladoAsync();
        }

        public Task<DepartamentoReg[]> ObterDepartamentos(int EstabelecimentoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDepartamentos(SQLBuilder, EstabelecimentoID));
            return new DepartamentoRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<RetornoDeOperacao<DepartamentoReg>> SalvarDepartamento(DepartamentoReg Departamento)
        {
            return Salvar(new DepartamentSaverSet(Departamento));
        }

        public Task<DepartamentoReg> ObterDepartamento(int DepartamentoID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDepartamento(SQLBuilder, DepartamentoID));
            return new DepartamentoRegFiller(DP).ObterObjetoPopuladoAsync();

        }

        public Task<int> ObterProprietarioIDDoDepartamento(int DepartamentoID)
        {
            return BDConector.ObterFlagAsync<int>(SQLProv.ObterProprietarioIDDoDepartamento(DepartamentoID), 0);
        }

        public Task<DptoOperadorMapReg[]> ObterOperadoresMap(int DepartamentoID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterOperadoresMap(SQLBuilder, DepartamentoID));
            return new DptoOperadorMapRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<bool> ConfirmarOperadorMapeado(int OperadorID, int ClienteID)
        {
            return BDConector.ObterFlagAsync<bool>(SQLProv.ConfirmarOperadorMapeado(OperadorID, ClienteID), false);
        }

        public Task<RetOk> MapearOperador(int DepartamentoID, int UsuarioID, bool EhGestor)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.MapearOperador(DepartamentoID, UsuarioID, EhGestor));
        }

        public Task<RetOk> DesmapearOperador(int DepartamentoID, int UsuarioID)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.DesmapearOperador(DepartamentoID, UsuarioID));
        }

        public Task<OperadorDepartamentoMapReg[]> ObterDepartamentosDoOperador(int OperadorID)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDepartamentosDoOperador(SQLBuilder, OperadorID));
            return new OperadorDepartamentoMapRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<DepartamentoReg[]> ObterDepartamentos(int[] DepartamentoIDs)
        {
            if (!DepartamentoIDs.Any()) return Task.FromResult<DepartamentoReg[]>([]);

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterDepartamentos(SQLBuilder, DepartamentoIDs.ToArray()));
            return new DepartamentoRegFiller(DP).ObterListaPopuladaAsync();

        }

        public Task<EstabelecimentoReg[]> ObterEstabelecimentosRegDoCliente(int ClienteID)
        {

            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterEstabelecimentosRegDoCliente(SQLBuilder, ClienteID));
            return new EstabelecimentoRegFiller(DP).ObterListaPopuladaAsync();
        }

        public Task<RetOk> AlterarEstabelecimento(int ClienteID, int EstabelecimentoID, string Nome)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.AlterarEstabelecimento(ClienteID, EstabelecimentoID, Nome));
        }

        public Task<RetOk> AlterarDepartamento(int ClienteID, int EstabelecimentoID, int DepartamentoID, string Nome)
        {
            return BDConector.ExecutarSQLAsync(SQLProv.AlterarDepartamento(ClienteID, EstabelecimentoID, DepartamentoID, Nome));
        }

        public Task<EstabelecimentoReg[]> ObterEstabelecimentosDosDepartamentos(int[] DepartamentoIDs)
        {
            using var DP = new ADODataPackSource(BDConector, SQLProv.ObterEstabelecimentosDosDepartamentos(SQLBuilder, DepartamentoIDs));
            return new EstabelecimentoRegFiller(DP).ObterListaPopuladaAsync();
        }
    }
}
