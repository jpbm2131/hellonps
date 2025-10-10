using ANPS.Lib.Bases;
using ANPS.Lib.Exceptions;
using ANPS.Lib.Extensoes;
using ANPS.Shared.DTOs.Campanhas;
using ANPS.Shared.DTOs.Estrutural;
using ANPS.Shared.DTOs.Identidades;
using Pnukee.Framework.Net;

namespace ANPS.Sistema.ProcDirectors.Estrutural
{
    internal class ObterDptoProc : DirectorProcessadorBase<ObterDptoProc.SkeletonObj, ResultSet>
    {
        private readonly int _ClienteID;
        private readonly int _DepartamentoID;

        internal class SkeletonObj : SkeletonBase
        {
            public DepartamentoReg DeptoReg { get; set; }
            public OperadorReg[] Usuarios { get; set; }
            public DptoOperadorMapReg[] DeptoOperadorMap { get; set; }
            public OperadorReg[] Gestores { get; set; }
            public OperadorReg[] Operadores { get; set; }
            public CampanhaReg[] Campanhas { get; set; }
        }

        public ObterDptoProc(Sistema Sistema, int ClienteID, int DepartamentoID) : base(Sistema, new SkeletonObj())
        {
            _ClienteID = ClienteID;
            _DepartamentoID = DepartamentoID;
        }


        #region Overrides of DirectorProcessadorBase<SkeletonObj,ResultSet>

        protected override RetornoDeOperacao<ResultSet> ObterResultadoInterno()
        {
            var Ret = new ResultSet();

            Ret.Adicionar("Departamento", ObterDepto());
            Ret.Adicionar("Operadores", ObterAlocacoes());
            Ret.Adicionar("UltimasCampanhas", ObterUltimasCampanhas());

            return new RetornoDeOperacao<ResultSet>(Ret);

        }

        private object ObterUltimasCampanhas()
        {

            return Skeleton.Campanhas.Select(X => new
            {
                X.Nome,
                X.Criacao,
                X.RegistroID
            }).ToArray();

        }

        private object ObterAlocacoes()
        {
            var Usrs = Skeleton.Usuarios ?? [];
            var Opers = Skeleton.Operadores ?? [];
            var Gests = Skeleton.Gestores ?? [];

            var Livres = Usrs
                .Where(X => !Opers.Any(Y => (Y.RegistroID == X.RegistroID)) && !Gests.Any(Y => (Y.RegistroID == X.RegistroID)))
                .Select(X => new ObjetoNomeIndex(X.RegistroID, X.Nome))
                .ToArray();

            var Operadores = Opers.Select(X => new ObjetoNomeIndex(X.RegistroID, X.Nome)).ToArray();
            var Gestores = Gests.Select(X => new ObjetoNomeIndex(X.RegistroID, X.Nome)).ToArray();

            return new
            {
                Livres,
                Operadores,
                Gestores
            };

        }

        private object ObterDepto()
        {
            var D = Skeleton.DeptoReg;

            return new
            {
                D.RegistroID,
                D.Nome,
                D.Ativo
            };

        }

        #endregion

        public async Task ObterDepartamentoReg()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterDepartamentoReg));

            Skeleton.DeptoReg = await DServices.Estrutural.ObterDepartamento(_DepartamentoID);
            if (Skeleton.DeptoReg is null) SetErro(new NotFoundException("Departamento não encontrado"));

        }

        public async Task ConfirmarCliente()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterDepartamentoReg));

            var DonoID = await DServices.Estrutural.ObterProprietarioIDDoDepartamento(_DepartamentoID);
            if (DonoID != _ClienteID) SetErro(new NotFoundException("Departamento não encontrado"), "O clienteid da sessão diverge do cliente dono do departamento");

        }

        public async Task ObterTodosOsOperadores()
        {
            if (!Skeleton.EhValido) return;
            SetExec(nameof(ObterTodosOsOperadores));

            Skeleton.Usuarios = await DServices.Identidades.ObterTodosOsOperadores(_ClienteID).IgnoreCtx();
        }

        public async Task CarregarMapeamentoOperadores()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterTodosOsOperadores));
            SetExec(nameof(CarregarMapeamentoOperadores));

            Skeleton.DeptoOperadorMap = await DServices.Estrutural.ObterOperadoresMap(_DepartamentoID);


        }

        public void MapearOperadores()
        {
            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterTodosOsOperadores));
            SetExec(nameof(CarregarMapeamentoOperadores));

            var Tipos = Skeleton.DeptoOperadorMap.Agrupar(X => X.EhGestor);

            var Keys = Tipos.Keys.ToArray();
            foreach (var Key in Keys)
            {
                if (Key)
                {
                    var Maps = Tipos[true];
                    Skeleton.Gestores = Skeleton.Usuarios.Join(Maps, X => X.RegistroID, Y => Y.OperadorID, (X, _) => X).ToArray();
                } else
                {
                    var Maps = Tipos[false];
                    Skeleton.Operadores = Skeleton.Usuarios.Join(Maps, X => X.RegistroID, Y => Y.OperadorID, (X, _) => X).ToArray();
                }

            }

        }

        public async Task CarregarUltimasCampanhas()
        {

            if (!Skeleton.EhValido) return;
            CheckExec(nameof(ObterDepartamentoReg));

            Skeleton.Campanhas = await DServices.Campanhas.ObterUltimasCampanhas(_DepartamentoID, Sistema.Configs.Campanhas.QuantUltimasCampanhas).IgnoreCtx();


        }
    }
}
