using System.ComponentModel;
using ANPS.Lib.Attributes;
using Pnukee.Framework.Net.Utils;

namespace ANPS.Lib.Models;

public class EnumInfo<T> where T : Enum
{
    private readonly T _Item;
    public EnumInfo(T Item) : this(Convert.ToInt32(Item))
    {
    }
    public EnumInfo(int Valor)
    {

        Type TipoBase = Enum.GetUnderlyingType(typeof(T));
        object TypedValor = Valor;

        if (TipoBase == typeof(short))
        {
            if (Valor > short.MaxValue) throw new ArgumentOutOfRangeException($"O valor não pode ser maior que {short.MaxValue} para este enum");
            TypedValor = Convert.ToInt16(Valor);
        } else if (TipoBase == typeof(byte))
        {
            if (Valor < 0) throw new ArgumentOutOfRangeException(nameof(Valor), "O valor não pode ser menor que zero para este enum");
            if (Valor > byte.MaxValue) throw new ArgumentOutOfRangeException(nameof(Valor), $"O valor não pode ser maior que {byte.MaxValue} para este enum");
            TypedValor = Convert.ToByte(Valor);
        }

        if (!Enum.IsDefined(typeof(T), TypedValor))
        {
            throw new InvalidOperationException("O enum não possui o valor " + Valor);
        }

        this._Item = (T)Enum.ToObject(typeof(T), TypedValor);

        this.Tipo = this.ToNome(this._Item);

        this.Valor = Valor;


    }

    public EnumInfo(string Tipo)
    {

        if (!Enum.IsDefined(typeof(T), Tipo))
        {
            throw new InvalidOperationException("O enum não possui a enumeração " + Tipo);
        }

        this._Item = (T)Enum.Parse(typeof(T), Tipo);
        this.Tipo = this.ToNome(this._Item);
        this.Valor = this.Valor;

    }

    public T GetEnumItem()
    {
        return _Item;
    }
    [ModelProp]
    public int Valor { get; }
    [ModelProp]
    public string Tipo { get; }
    public override string ToString()
    {
        return this.Valor + " - " + this.Tipo;
    }
    private string ToNome(object Valor)
    {
        DescriptionAttribute Attribute = this.GeEnumtAttribute<DescriptionAttribute>(Valor);
        return (Attribute == null) ? StringEx.PCase(Valor.ToString().Replace("_", " ")) : Attribute.Description;
    }

    private AT GeEnumtAttribute<AT>(object Value) where AT : Attribute
    {
        object[] CustomAttributes = Value.GetType().GetMember(Value.ToString())[0].GetCustomAttributes(typeof(AT), false);
        return (CustomAttributes.Length != 0) ? (AT)Convert.ChangeType(CustomAttributes[0], typeof(AT)) : null;

    }
}