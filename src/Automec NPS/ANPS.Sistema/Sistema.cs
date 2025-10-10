using ANPS.Data;
using ANPS.Lib.SvcsDedicados;
using ANPS.Sistema.Bridges;
using ANPS.UIBuilder;
using Pnukee.Framework.Net;
using Serilog;

namespace ANPS.Sistema
{
    public partial class Sistema
    {
        private Services.Services _Services;

        public Sistema(Configs.Configs Configs, DataServices DServices, ILogger Logger)
        {
            this.Configs = Configs;
            this.DataServices = DServices;
            this.Logger = Logger;
            this.NPSStorer = new UINPSStorer(this, DServices);
        }

        public Configs.Configs Configs { get; }
        public Services.Services Services => _Services ??= new Services.Services(this);
        internal DataServices DataServices { get; }
        public ILogger Logger { get; }
        public INPSUIStore NPSStorer { get; }

        public Task<RetOk> EnviarEmail(EMail Email)
        {
            var Sender = new EmailSender(Configs.Email);
            return Sender.EnviarEmail(Email);
        }


    }

}
