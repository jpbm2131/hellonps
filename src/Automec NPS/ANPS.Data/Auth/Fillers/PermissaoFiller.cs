using ANPS.Shared.DTOs.Auth;
using ANPS.Shared.Sessao;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Data.Auth.Fillers
{
    public class PermissaoFiller : DataFiller<Permissao>
    {
        public PermissaoFiller(DataPackSource DataPackSource) : base(DataPackSource)
        {
        }

        public PermissaoFiller(DataPackSource DataPackSource, Permissao Instancia) : base(DataPackSource, Instancia)
        {
        }

        #region Overrides of DataFiller<Permissao>

        protected override void Popular(Permissao O, DataPack Dados)
        {

        }

        public override Permissao CriarObjeto(DataPack Dados)
        {
            return new Permissao()
            {
                ClasseDeAcesso = Dados.ObterEnum<ClassesDeAcesso>("classeacesso"),
                Descricao = Dados.ObterDataString("descricao"),
                PermissaoID = (byte)Dados.ObterDataInt("permissaoid"),
                Grupo = Dados.ObterDataString("grupo"),
                Interna = Dados.ObterDataBol("interna"),
                Key = Dados.ObterDataString("key"),
                Nome = Dados.ObterDataString("nome")
            };
        }
        #endregion
    }

}
