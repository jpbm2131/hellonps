using Pnukee.Framework.Net;
using Pnukee.Framework.Net.Data.DataPacks;

namespace ANPS.Sistema.Disparos;

internal class DataPackAdapter : IDataPackConsumer
{
    public DataPackAdapter()
    {
    }

    #region Implementation of IDataPackConsumer

    public void ReceberDados(DataPack Dados)
    {
        if (!Dados.ConfirmarExistenciaDoCampo("Telefone"))
        {

            this.Erro = "A planilha não possui a coluna Telefone";
            return;

        }

        this.Telefone = Dados.ObterDataString("Telefone");

        var Idx = 1;
        var Vars = new List<string>();

        while (Dados.ConfirmarExistenciaDoCampo($"Var-{Idx}"))
        {
            Vars.Add((Dados.ObterDataString($"Var-{Idx}", string.Empty)));
            Idx++;
        }

        this.Variaveis = Vars.ToArray();

    }

    public string[] Variaveis { get; set; } = [];


    public string Telefone { get; private set; }

    public string Erro { get; private set; }

    public bool EhValida => this.Erro.IsNullOrEmpty();


    #endregion

    public string ToCSV()
    {
        if (!EhValida) return $"{this.Telefone},{string.Join(',', this.Variaveis)}";
        return $"{this.Telefone},{string.Join(',', this.Variaveis)}";

    }
}