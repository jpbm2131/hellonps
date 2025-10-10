using ANPS.Lib.Attributes;

namespace ANPS.Shared.DTOs.Campanhas
{
    [SafeModel(true)]
    public class TemplateWPP
    {
        public OmniCanal Canal { get; set; }
        public int RegistroID { get; set; }
        public string Nome { get; set; }
        public TemplateStatus Status { get; set; }
        public string DadosTemplate { get; set; }
        public bool Ativo { get; set; }
        public string TemplateType { get; set; }
        public string GatewayTemplateID { get; set; }
        public string Motivo { get; set; }
    }

    [SafeModel(true)]
    public class OmniCanal
    {
        public int RegistroID { get; set; }
        public string Nome { get; set; }
    }

    [SafeModel(true)]
    public class TemplateStatus
    {
        public int Valor { get; set; }
        public string Tipo { get; set; }
    }

}
