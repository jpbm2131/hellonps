using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Cadastal.Contatos;
using Pnukee.Framework.Net.Cadastal.Docs;
using Pnukee.Framework.Net.Cadastal.Locais;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Lib.Rest
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class EmailAttribute : ValidationAttribute
    {
        public bool Opcional { get; }

        public EmailAttribute(bool Opcional)
        {
            this.Opcional = Opcional;
        }

        public EmailAttribute()
        {
        }

        public override bool IsValid(object value)
        {
            if (!Opcional)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            } else
            {
                if (value is null || string.IsNullOrEmpty(value.ToString()))
                {
                    return true;
                }
            }

            var Validacao = Email.TryParse(value.ToString());
            if (Validacao is null)
            {
                ErrorMessage = "O parâmetro {0} deve ser um e-mail válido";
                return false;
            }


            return true;

        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class Requerido : RequiredAttribute
    {
        public Requerido()
        {
            ErrorMessage = "Parâmetro requerido: {0}";
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class RequeridoNonZeroDec : RequiredAttribute
    {
        public RequeridoNonZeroDec()
        {
            ErrorMessage = "Parâmetro requerido: {0}";
        }

        public override bool IsValid(object value)
        {
            var Ret = base.IsValid(value);
            if (!Ret) return false;

            if (Convert.ToDecimal(value) == 0)
            {
                this.ErrorMessage = "O parâmetro {0} deve ser um número diferente de zero.";
                return false;
            }

            return true;
        }
    }
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class RequeridoNonZero : RequiredAttribute
    {
        public RequeridoNonZero()
        {
            ErrorMessage = "Parâmetro requerido: {0}";
        }

        public override bool IsValid(object value)
        {
            var Ret = base.IsValid(value);
            if (!Ret) return false;

            if (Convert.ToInt64(value) <= 0)
            {
                this.ErrorMessage = "O parâmetro {0} deve ser um número inteiro maior que zero.";
                return false;
            }

            return true;
        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class Hora : ValidationAttribute
    {
        public bool Requerido { get; }

        public Hora(bool Requerido = false)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }

            if (value is null)
            {
                return false;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um horário no formato HH:mm (Ex. 23:59).";
                return false;
            }

            var R = new Regex(@"^(([0-1]{0,1}[0-9])|(2[0-3])):[0-5]{0,1}[0-9]$");
            if (!R.IsMatch(value.ToString()))
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um horário no formato HH:mm (Ex. 23:59).";
                return false;
            }

            return true;

        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class UF : ValidationAttribute
    {
        public bool Requerido { get; }

        public UF(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar uma UF como nome ou sigla do estado.";
                return false;
            }



            try
            {
                var UFTeste = UFs.ObterUF(value.ToString());
                return true;
            } catch (Exception)
            {
                this.ErrorMessage = "O parâmetro {0} deve representar uma UF como nome ou sigla do estado.";
                return false;
            }



        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class CNPJ : ValidationAttribute
    {
        public bool Requerido { get; }

        public CNPJ(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar apenas os numeros do CNPJ.";
                return false;
            }



            var CNPJ = Pnukee.Framework.Net.Cadastal.Docs.UDoc.TryParse(value.ToString());
            if (CNPJ.Tipo != UDocTipos.CNPJ)
            {
                this.ErrorMessage = "CNPJ inválido.";
                return false;
            }

            return true;

        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class CPF : ValidationAttribute
    {
        public bool Requerido { get; }

        public CPF(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar apenas os números do CPF.";
                return false;
            }



            var CPF = Pnukee.Framework.Net.Cadastal.Docs.UDoc.TryParse(value.ToString());
            if (CPF.Tipo != UDocTipos.CPF)
            {
                this.ErrorMessage = "CPF inválido.";
                return false;
            }

            return true;

        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class UDoc : ValidationAttribute
    {
        public bool Requerido { get; }

        public UDoc(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar apenas os números do CPF.";
                return false;
            }



            var UDocRet = Pnukee.Framework.Net.Cadastal.Docs.UDoc.TryParse(value.ToString());
            if (!UDocRet.Valido)
            {
                this.ErrorMessage = "Documento inválido.";
                return false;
            }

            return true;

        }
    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class Fone : ValidationAttribute
    {
        public bool Requerido { get; }

        public Fone(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um número de telefone.";
                return false;
            }

            var Tel = Telefone.TryParse(value.ToString());
            if (Tel is null)
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um número de telefone com DDD.";
                return false;
            }

            return true;
        }

    }

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
    public class CEP : ValidationAttribute
    {
        public bool Requerido { get; }

        public CEP(bool Requerido = true)
        {
            this.Requerido = Requerido;

        }

        public override bool IsValid(object value)
        {
            if (Requerido)
            {
                ErrorMessage = "Parâmetro requerido: {0}";

                if (value is null)
                {
                    return false;
                }

                if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
                {
                    if (value.ToString().IsNullOrEmpty())
                    {
                        return false;
                    }
                }

            }



            if (value is null)
            {
                return true;
            }

            if (Types.ObterTypeBase(value.GetType(), false) == TypesBasicos.STRING)
            {
                if (value.ToString().IsNullOrEmpty())
                {
                    return true;
                }
            } else
            {
                this.ErrorMessage = "O parâmetro {0} deve representar um número de cep.";
                return false;
            }

            if (value.ToString().SomenteNumeros().Length != 8)
            {
                this.ErrorMessage = "Cep Inválido";
                return false;
            }

            return true;
        }

    }
}
