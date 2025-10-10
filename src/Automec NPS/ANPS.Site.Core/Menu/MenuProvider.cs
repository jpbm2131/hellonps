using ANPS.Lib.JsonConverters;
using ANPS.Lib.Loggers;
using ANPS.Site.Sistema.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Site.Core.Menu
{
    public class MenuProvider : IMenuProvider
    {
        public string MenuFileFullPath { get; }

        private MenuItem[] _MenuItens;

        public MenuProvider(string MenuFileFullPath, ILogger Log)
        {
            this.Log = Log.CriarContexto("Menu Cache");
            this.MenuFileFullPath = MenuFileFullPath;

            if (!File.Exists(MenuFileFullPath))
            {
                var Ex = new InvalidOperationException("O Arquivo de menu informado não existe.");
                Log.AddVar("Caminho", MenuFileFullPath).ToError(Ex);
                throw Ex;
            }
        }

        private ILogger Log { get; set; }


        private MenuItem[] MesclarJsonMenus(string[] Menus)
        {

            var JsonMenuTrees = SplitMenus(Menus);
            var MenuTrees = ConverterMenuTree(JsonMenuTrees);

            var RootGroups = MenuTrees.GroupBy(X => X.Caption.ToLowerInvariant());

            var RootMenus = new List<MenuItem>();

            foreach (var RootGroup in RootGroups)
            {

                var CurItem = RootGroup.First();
                var IsFirst = true;

                foreach (var Root in RootGroup)
                {
                    if (IsFirst)
                    {
                        IsFirst = false;
                        continue;
                    }

                    CurItem.TentarMesclar(Root);

                }

                RootMenus.Add(CurItem);
            }

            return RootMenus.ToArray();

        }

        private MenuItem[] ConverterMenuTree(JToken[] MenuTrees)
        {
            var JSerializer = new JsonSerializer();
            JSerializer.Converters.Add(new StringArrayJsonConverter());
            JSerializer.NullValueHandling = NullValueHandling.Ignore;


            var Ret = new List<MenuItem>();

            foreach (var MenuTree in MenuTrees)
            {
                var Root = MenuTree.ToObject<MenuItem>(JSerializer);
                Ret.Add(Root);
            }

            return Ret.ToArray();
        }




        private JToken[] SplitMenus(string[] Menus)
        {

            var TkMenus = new List<JToken>();

            foreach (var MenuGrupo in Menus)
            {
                var Jtk = JToken.Parse(MenuGrupo);

                if (Jtk.Type == JTokenType.Array)
                {
                    foreach (var TkItem in Jtk)
                    {
                        TkMenus.Add(TkItem);
                    }

                } else
                {
                    TkMenus.Add(Jtk);
                }


            }

            return TkMenus.ToArray();
        }

        private string[] CarregarJsonsDeMenus()
        {
            try
            {
                return new[] { File.ReadAllText(this.MenuFileFullPath) };

            } catch (Exception Ex)
            {
                Log.AddVar("Arquivo", MenuFileFullPath).Error(Ex, "Ocorreu um erro acessando o arquivo de menus");
                throw;
            }
        }

        #region Implementation of IMenuCache

        public IMenuItem[] ObterMenus()
        {

            if (_MenuItens is null)
            {
                Log.AddVar("Arquivo", MenuFileFullPath).Information("Carregando definições do menu");
                var Menus = CarregarJsonsDeMenus();

                _MenuItens = MesclarJsonMenus(Menus);
                _MenuItens = RemoverInvisiveis(_MenuItens);
                _MenuItens.ForIn(X => X.SetarParentsNosSubMenus());

                Log.Information("{QuantMenus} Menus carregados", _MenuItens.Length);
            }

            return _MenuItens.Select(X => (IMenuItem)X.Clone()).ToArray();

        }



        private MenuItem[] RemoverInvisiveis(MenuItem[] MenuItens)
        {
            if (MenuItens is null) return null;

            var ColRet = new List<MenuItem>();
            foreach (var MenuItem in MenuItens)
            {
                MenuItem.SubMenus = RemoverInvisiveis(MenuItem.SubMenus);

                if (MenuItem.Visivel)
                {
                    ColRet.Add(MenuItem);
                }
            }

            return ColRet.ToArray();

        }

        #endregion


    }


}