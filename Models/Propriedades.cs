using System.Globalization;
using System.Text.RegularExpressions;
public static class Conversao
{
    public static double? ConverterDouble(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        // Remove tudo que não seja número, ponto ou vírgula
        string checarValor = Regex.Replace(valor, @"[^0-9.,]", "");

        // Troca ponto por vírgula
        checarValor = checarValor.Replace('.', ',');

        if (double.TryParse(checarValor, NumberStyles.Any, new CultureInfo("pt-BR"), out double valorParse))
        {
            valorParse = Math.Round(valorParse, 2);
            return valorParse;
        }
        return null;
    }
    public static double ConverterDouble(double valor)
    {
        return Math.Round(valor, 2);
    }
    public static int ConverterInt(string valor)
    {
        if (int.TryParse(valor, out int valorParse))
        {
            return valorParse;
        }
        else
        {
            return 0;
        }
    }
}
public class Produtos01
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public double Valor { get; set; }
    public int Quantidade { get; set; }
    public int Id_garantia { get; set; }
    public string Garantia { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int Id_categoria { get; set; }
    public int Ativo {get; set;}
    public int Desconto {get; set;}
}
public class Garantia
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}
public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}
public class Campanha
{
    public int Id {get; set;}
    public string Nome {get; set;} = string.Empty;
    public string Marca {get; set;} = string.Empty;
    public string Duracao {get; set;} = string.Empty;
    public int Desconto {get; set;}
    public int Ativo {get; set;}
    public int Categoria {get; set;}
}
public class Conta
{
    public string User { get; set; } = string.Empty;
    public string Pass { get; set; } = string.Empty;
    public int Xpto { get; set; }
}
public class ContaData
{
    public List<Conta> Conta {get; set;}
    public int Id {get;set;}
    public string CEP {get;set;} = string.Empty;
    public string Nome {get;set;} = string.Empty;
    public string Phone {get;set;} = string.Empty;
    public string Email {get;set;} = string.Empty;
}
public class EditarView // EditarProduto
{
    public Produtos01 Produto { get; set; }
    public List<Categoria> Categoria { get; set; }
    public List<Garantia> Garantia { get; set; }
}
public class EditarCategoriaView
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
}
public class AdminView
{
    public List<Produtos01> Produtos { get; set; }
    public List<Categoria> Categoria { get; set; }
    public List<Garantia> Garantia { get; set; }
    public List<Campanha> Campanha { get; set; }
}
public class MarcaView
{
    public List<Produtos01> Produtos {get; set;}
    public List<Campanha> Campanha {get; set;}
}