namespace ANPS.Lib.Attributes;

[AttributeUsage(AttributeTargets.Class)]
public class SafeModelAttribute : Attribute
{
    public bool PermitirTodos { get; }

    public SafeModelAttribute(bool PermitirTodos)
    {
        this.PermitirTodos = PermitirTodos;
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class ModelPropAttribute : Attribute
{
}
[AttributeUsage(AttributeTargets.Property)]
public class ModelIgnoreAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property)]
public class ModelPropNomeAttribute : Attribute
{
    public string NomeProp { get; }
    public ModelPropNomeAttribute(string NomeProp)
    {
        this.NomeProp = NomeProp;
    }
}

[AttributeUsage(AttributeTargets.Property)]
public class ModelRawEnumAttribute : Attribute
{
}