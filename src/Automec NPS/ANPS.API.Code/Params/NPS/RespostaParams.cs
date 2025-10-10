using ANPS.Lib.Rest;
using ANPS.Shared.DTOs.NPS;

namespace ANPS.API.Code.Params.NPS
{
    public class RespostaParams
    {
        [RequeridoNonZero]
        public int EtapaNum { get; set; }

        public string Valor { get; set; }


        public Resposta ToDTO(int NPSID)
        {
            return new Resposta
            {
                RegistroID = 0,
                NPSID = NPSID,
                EtapaNum = this.EtapaNum,
                Valor = this.Valor
            };
        }
    }
}
