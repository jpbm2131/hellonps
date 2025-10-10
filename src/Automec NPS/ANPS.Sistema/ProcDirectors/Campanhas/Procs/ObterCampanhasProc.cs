using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Estrutural;
using ANPS.Shared.DTOs.NPS;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Campanhas;

internal class ObterCampanhasProc : DirectorProcessadorBase<ObterCampanhasProc.SkeletonObj, ResultSet>
{
    private readonly int _ClienteID;
    private readonly int _UsuarioID;

    internal class SkeletonObj : SkeletonBase
    {
        public KeyValuePair<int, int>[] AberturasNPS;
        public AssociacaoOperadorClienteReg OperadorReg { get; set; }
        public bool RetornarVazio { get; set; }
        public IEnumerable<DepartamentoReg> DepartamentosReg { get; set; }
        public CampanhaReg[] CampanhasReg { get; set; }

        public KeyValuePair<int, int>[] NPSsGerais { get; set; }

        public KeyValuePair<int, int>[] Disparos { get; set; }
        //public OperadorReg[] OperadoresReg { get; set; }
    }

    public ObterCampanhasProc(Sistema Sistema, int ClienteID, int UsuarioID) : base(Sistema, new SkeletonObj())
    {
        _ClienteID = ClienteID;
        _UsuarioID = UsuarioID;
    }

    #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

    protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
    {
        var Ret = new ResultSet();
        if (Skeleton.RetornarVazio || !Skeleton.CampanhasReg.Any())
        {
            Ret.Adicionar<object[]>("Campanhas", []);
            return new RetornoDeOperacao<ResultSet>(Ret);
        }

        Ret.Adicionar<object[]>("Campanhas", Skeleton.CampanhasReg.OrderBy(X => X.Nome).Select(MontarRetorno).ToArray());

        return new RetornoDeOperacao<ResultSet>(Ret);

    }

    private object MontarRetorno(CampanhaReg Campanha)
    {

        return new
        {
            registroID = Campanha.RegistroID,
            nome = Campanha.Nome,
            Campanha.Descricao,
            Campanha.Criacao,
            Departamento = MapearDepartamento(Campanha),
            NPS = MontarNPS(Campanha),
            Disparos = CalcularDisparos(Campanha),
            Aberturas = CalcularAberturas(Campanha)
        };
    }

    private int CalcularAberturas(CampanhaReg Campanha) => Skeleton.AberturasNPS.FirstOrDefault(X => X.Key.Equals(Campanha.RegistroID)).Value;
    private int CalcularDisparos(CampanhaReg Campanha) => Skeleton.Disparos.FirstOrDefault(X => X.Key.Equals(Campanha.RegistroID)).Value;

    private object MontarNPS(CampanhaReg Campanha)
    {
        var NPS = Skeleton.NPSsGerais.FirstOrDefault(X => X.Key.Equals(Campanha.RegistroID));
        if (NPS.Key.Equals(0)) return new
        {
            Valor = (int?)null,
            Aval = NPSAvais.NAO_AVALIDADO
        };

        var Aval = NPSAvais.RUIM;
        if (NPS.Value is >= 0 and < 75) Aval = NPSAvais.NEUTRO;
        if (NPS.Value > 75) Aval = NPSAvais.BOM;

        return new
        {
            Valor = NPS.Value,
            Aval
        };


    }

    private ObjetoNomeIndex MapearDepartamento(CampanhaReg Campanha)
    {
        var D = Skeleton.DepartamentosReg.FirstOrDefault(X => X.RegistroID.Equals(Campanha.DepartamentoID));
        return new ObjetoNomeIndex(D.RegistroID, D.Nome);
    }


    #endregion

    public async Task ObterUsuario()
    {

        if (!Skeleton.EhValido) return;
        SetExec(nameof(ObterUsuario));

        Skeleton.OperadorReg = await DServices.Identidades.ObterAssociacaoOperadorReg(_UsuarioID, _ClienteID);
        if (Skeleton.OperadorReg is null) SetErro(new NotFoundException("Usuário não encontrado"));

    }

    public async Task ObterDptosDoUsuario()
    {
        if (!Skeleton.EhValido) return;
        CheckExec(nameof(ObterUsuario));
        SetExec(nameof(ObterDptosDoUsuario));

        var DptosOperador = await DServices.Estrutural.ObterDepartamentosDoOperador(_UsuarioID);
        if (!DptosOperador.Any()) SetErro(new APPException("O operador não está associado a nenhum departamento", ErroCode: 5000));

        var Estbs = await DServices.Estrutural.ObterEstabelecimentosRegDoCliente(_ClienteID).IgnoreCtx();
        if (!Estbs.Any())
        {
            Skeleton.RetornarVazio = true;
            Log.Warning("O cliente não possui nenhum estabelecimento cadastrado");
            return;
        }

        var Dptos = await DServices.Estrutural.ObterDepartamentos(DptosOperador.Select(X => X.DepartamentoID).ToArray()).IgnoreCtx();
        Skeleton.DepartamentosReg = Dptos.Where(X => Estbs.Any(Y => Y.RegistroID.Equals(X.EstabelecimentoID))).ToArray();
        if (!Skeleton.DepartamentosReg.Any())
        {
            Skeleton.RetornarVazio = true;
            Log.Warning("O cliente não possui nenhum departamento cadastrado");
            return;
        }


        Skeleton.DepartamentosReg = Skeleton.DepartamentosReg.Where(X => DptosOperador.Any(Y => Y.DepartamentoID.Equals(X.RegistroID))).ToArray();
        if (!Skeleton.DepartamentosReg.Any())
        {
            Skeleton.RetornarVazio = true;
            Log.Warning("O usuário não está registrado em nenhum departamento");
            return;
        }



    }

    public async Task ObterCampanhas()
    {
        if (!Skeleton.EhValido) return;
        if (Skeleton.RetornarVazio) return;

        CheckExec(nameof(ObterDptosDoUsuario));
        SetExec(nameof(ObterCampanhas));

        Skeleton.CampanhasReg = await DServices.Campanhas.ObterCampanhas(Skeleton.DepartamentosReg.Select(X => X.RegistroID).ToArray()).IgnoreCtx();

    }


    public async Task ObterNPS()
    {
        if (!Skeleton.EhValido) return;
        if (Skeleton.RetornarVazio) return;

        CheckExec(nameof(ObterCampanhas));
        SetExec(nameof(ObterNPS));

        Skeleton.NPSsGerais = await DServices.Campanhas.ObterNPSDasCampanhas(_ClienteID).IgnoreCtx();

    }

    public async Task ObterDisparos()
    {
        if (!Skeleton.EhValido) return;
        if (Skeleton.RetornarVazio) return;

        CheckExec(nameof(ObterCampanhas));
        SetExec(nameof(ObterDisparos));

        Skeleton.Disparos = await DServices.Campanhas.ObterTotalDisparosDasCampanhas(_ClienteID).IgnoreCtx();
    }

    public async Task ObterAberturas()
    {
        if (!Skeleton.EhValido) return;
        if (Skeleton.RetornarVazio) return;

        CheckExec(nameof(ObterCampanhas));
        SetExec(nameof(ObterDisparos));

        Skeleton.AberturasNPS = await DServices.Campanhas.ObterAberturas(_ClienteID).IgnoreCtx();
    }
}