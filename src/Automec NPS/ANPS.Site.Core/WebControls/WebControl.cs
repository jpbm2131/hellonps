using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pnukee.Framework.Net;

namespace ANPS.Site.Core.WebControls
{
    public class WebControl
    {
        private List<WebControl> _Controls;
        private readonly List<string> _Classes = new();
        private readonly Dictionary<string, string> _Atributos = new();
        private string _Renderizacao;

        public string CssClass { get; set; }

        public WebControl() : this("div")
        {
        }

        public WebControl(string TagName)
        {
            this.TagName = TagName;
        }

        public WebControl(string TagName, string CssClass) : this(TagName)
        {
            this.AddClass(CssClass);
        }

        public WebControl(string TagName, string CssClass = null, TagAttribute Attribute = default(TagAttribute)) : this(TagName)
        {
            this.AddClass(CssClass ?? string.Empty);
            this.AddAttribute(Attribute);
        }

        public WebControl(string TagName, string CssClass = null, IEnumerable<TagAttribute> Attributes = null) : this(TagName)
        {

            this.TagName = TagName;
            this.AddClass(CssClass ?? string.Empty);
            this.AddAttributes(Attributes ?? Array.Empty<TagAttribute>());

        }


        protected WebControl CriarControl(string TagName)
        {
            return new WebControl(TagName);
        }

        protected WebControl CriarControl(string TagName, string CssClass)
        {
            return new WebControl(TagName, CssClass);
        }

        protected WebControl CriarControl(string TagName, TagAttribute Attribute)
        {

            return new WebControl(TagName, null, Attribute);
        }
        protected WebControl CriarControl(string TagName, string CssClass, TagAttribute Attribute)
        {

            return new WebControl(TagName, CssClass, Attribute);
        }
        public WebControl CriarControl(string TagName, string CssClass, IEnumerable<TagAttribute> Attributes)
        {

            return new WebControl(TagName, CssClass, Attributes);

        }
        public WebControl CriarControl(string TagName, IEnumerable<TagAttribute> Attributes)
        {

            return new WebControl(TagName, null, Attributes);

        }

        public string TagName { get; protected set; }

        public string ID { get; set; }

        public List<WebControl> Controls => _Controls ??= [];

        public WebControl Append(string Tag, string CssClasses = null, TagAttribute Atributo = default(TagAttribute))
        {
            var Cnt = new WebControl(Tag);
            Cnt.AddClass(CssClasses);
            Cnt.AddAttribute(Atributo);

            this.Controls.Add(Cnt);
            return Cnt;

        }

        public WebControl Append(string Tag, string CssClasses)
        {
            return this.Append(Tag, CssClasses, Atributos: null!);
        }

        public WebControl Append(string Tag, string CssClasses = null, IEnumerable<TagAttribute> Atributos = null)
        {
            var Cnt = new WebControl(Tag);
            Cnt.AddClass(CssClasses);

            if (Atributos != null)
            {
                Cnt.AddAttributes(Atributos);
            }

            this.Controls.Add(Cnt);
            return Cnt;

        }

        public void AddAttributes(IEnumerable<TagAttribute> Atributos)
        {
            foreach (var AttrItem in Atributos)
            {
                this.AddAttribute(AttrItem);
            }
        }

        public void AddAttribute(string Nome, string Valor)
        {
            this.AddAttribute(new TagAttribute(Nome, Valor));
        }
        public void AddAttribute(TagAttribute Atributo)
        {

            if (string.IsNullOrEmpty(Atributo.Nome))
            {
                return;
            }

            if (_Atributos.ContainsKey(Atributo.Nome.ToLowerInvariant()))
            {
                _Atributos[Atributo.Nome.ToLowerInvariant()] = Atributo.Valor;
                return;
            }

            _Atributos.Add(Atributo.Nome.ToLowerInvariant(), Atributo.Valor);

        }

        public void AddClass(string CssClass)
        {
            if (string.IsNullOrEmpty(CssClass))
            {
                return;
            }

            var CssClasses = CssClass.Split(' ');
            foreach (var Classe in CssClasses)
            {
                var CssClasse = Classe.Trim().ToLowerInvariant();
                if (CssClasse.Length == 0)
                {
                    continue;
                }

                if (_Classes.Contains(CssClasse))
                {
                    continue;
                }

                _Classes.Add(CssClasse);

            }

        }

        public void RemoveClass(string CssClass)
        {
            _Classes.Remove(CssClass);
        }

        public void RemoveAttribute(string AttrNome)
        {
            if (string.IsNullOrWhiteSpace(AttrNome))
            {
                return;
            }

            if (_Atributos.ContainsKey(AttrNome.ToLowerInvariant()))
            {
                _Atributos.Remove(AttrNome.ToLowerInvariant());
            }
        }
        public TagAttribute[] Attributes => _Atributos.Select(X => new TagAttribute(X.Key, X.Value)).ToArray();
        public string[] CssClasses => _Classes.ToArray();

        protected virtual void ContruirComponente()
        {

        }



        public virtual string Render()
        {

            if (this.Renderizado) return _Renderizacao;

            this.ContruirComponente();

            if (!this.CssClass.IsNullOrEmpty())
            {
                AddClass(CssClass);
            }


            var Tag = new TagBuilder(this.TagName)
            {
                TagRenderMode = this.ObterRenderMode()
            };


            if (!this.ID.IsNullOrEmpty())
            {
                Tag.Attributes.Add("id", this.ID);
            }

            foreach (var AttrItem in _Atributos)
            {
                if (AttrItem.Value is null)
                {
                    Tag.Attributes.Add(AttrItem.Key, AttrItem.Key);
                } else
                {
                    Tag.Attributes.Add(AttrItem.Key, AttrItem.Value);
                }

            }

            foreach (var CssClass in this.CssClasses)
            {
                Tag.AddCssClass(CssClass);
            }

            foreach (var Control in this.Controls)
            {
                Tag.InnerHtml.AppendHtml(Control.Render());
            }

            using var Writer = new StringWriter();
            Tag.WriteTo(Writer, HtmlEncoder.Default);

            _Renderizacao = Writer.ToString();
            return _Renderizacao;


        }

        public bool Renderizado => !_Renderizacao.IsNullOrEmpty();

        protected virtual TagRenderMode ObterRenderMode()
        {
            switch (this.TagName.ToUpper())
            {
                case "INPUT": return TagRenderMode.SelfClosing;
                case "BR": return TagRenderMode.SelfClosing;
                case "HR": return TagRenderMode.SelfClosing;
                default: return TagRenderMode.Normal;
            }
        }

        public WebControl InserirTexto(string Texto)
        {
            this.Controls.Add(new LiteralWebControl(Texto));
            return this;
        }

        public WebControl Append(string TagName)
        {
            return this.Append(TagName, null, null!);
        }

        public string Html => this.Render();

        protected void PrependCssClass(string CssClass)
        {
            _Classes.Insert(0, CssClass);
        }


    }
}
