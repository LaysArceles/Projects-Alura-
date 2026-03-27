using System.Reflection.Metadata;
using System.Xml;

// List<string> listBandas = new List<string> {"Nazareth","Veigh","Black Sabbath","Metallica", "AC/DC", "Iron Maiden", "Guns N' Roses", "Led Zeppelin" };
int lugar= 0;
Dictionary<string, List<int>> ListBandas =  new Dictionary<string, List<int>>();
ListBandas.Add("Nazareth", new List<int>{10,8,9});
ListBandas.Add("Veigh", new List<int>{10,10,9});
ListBandas.Add("Black Sabbath", new List<int>{7,6,9});
ListBandas.Add("Metalica", new List<int>{2,6,10});


void logo()
{
    Console.WriteLine(@"
    
 ██████╗ █████╗ ██████╗ ███████╗███████╗███╗  ██╗  ██████╗ █████╗ ██╗   ██╗███╗  ██╗██████╗
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗ ██║ ██╔════╝██╔══██╗██║   ██║████╗ ██║██╔══██╗
╚█████╗ ██║  ╚═╝██████╔╝█████╗  █████╗  ██╔██╗██║ ╚█████╗ ██║  ██║██║   ██║██╔██╗██║██║  ██║
 ╚═══██╗██║  ██╗██╔══██╗██╔══╝  ██╔══╝  ██║╚████║  ╚═══██╗██║  ██║██║   ██║██║╚████║██║  ██║
██████╔╝╚█████╔╝██║  ██║███████╗███████╗██║ ╚███║ ██████╔╝╚█████╔╝╚██████╔╝██║ ╚███║██████╔╝
╚═════╝  ╚════╝ ╚═╝ ╚═╝╚══════╝╚══════╝╚═╝   ╚══╝╚═════╝  ╚════╝  ╚═════╝ ╚═╝  ╚══╝╚═════╝
    ");
}
;
void ExibirMenu()
{
    
    Console.WriteLine("\nDigite 1 para registrar uma banda ");
    Console.WriteLine("Digite 2 para mostrar todas as bandas ");
    Console.WriteLine("Digite 3 para avaliar a banda ");
    Console.WriteLine("Digite 4 para exibir a média de uma banda");
    Console.WriteLine("Digite 0 para sair\n");
    Console.Write("\nDigite a sua opção: ");

    string opcaoEscolida = Console.ReadLine()!;
    int opcaoInteiro = int.Parse(opcaoEscolida);

    switch (opcaoInteiro)
    {
        case 1:
            CreadBandas();
            break;
        case 2:
            GetBandas();

            break;
        case 3:
            NotaBandas();
            break;
        case 4:
            MediaBanda();
            break;
        case 0:
            Console.WriteLine("saindo... ");
            break;
        default:
            Console.WriteLine("você escolheu uma opcao invalida ");
            break;

    }
}
void CreadBandas()
{

    Console.Clear();
    titleOptions("Registro de bandas");
    Console.WriteLine("Digite nome da banda: ");
    string NameBanda = Console.ReadLine()!;
    Console.WriteLine($"{NameBanda} foi cadastrada! ");
    // listBandas.Add(NameBanda); array
    ListBandas.Add(NameBanda,new List<int>());
    Thread.Sleep(3000);
    Console.Clear();
    ExibirMenu();
}

void GetBandas()
{
    Console.Clear();
    titleOptions(" Bandas Registradas");
    
        foreach (string i in ListBandas.Keys)
    {
        lugar++;
        Console.WriteLine($"{lugar}° banda {i}");   
    }
    Console.WriteLine("\nDigite enter para ir para tela incial ");
    Console.ReadKey();
    ExibirMenu(); 

    Console.Clear();
}

void titleOptions(string titleO)
{
    int lengthTitle = titleO.Length;
    int lenspace= lengthTitle/2;
    string space = string.Empty.PadLeft(lenspace,' ');
    lengthTitle = lengthTitle + lengthTitle;
    string underline = string.Empty.PadLeft(lengthTitle,'_');
    Console.WriteLine(space+titleO);
    Console.WriteLine(underline + "\n");
    
}

void NotaBandas()
{
    Console.Clear();
    titleOptions("Adicionar notas");
     foreach (string i in ListBandas.Keys)
    {
        lugar++;
        Console.WriteLine($"{lugar}° banda {i}");   
    }
    Console.WriteLine("Escreva o nome da banda: ");
    string bandaEscolida = Console.ReadLine()!;
    
    if(ListBandas.ContainsKey(bandaEscolida))
    {
        Console.WriteLine("Digite Sua nota para ela de 1 a 10");
        int notaBanda = int.Parse(Console.ReadLine()!);
        ListBandas[bandaEscolida].Add(notaBanda);
        Console.WriteLine($"Sua Nota foi adicionada na banda {bandaEscolida}");
        Thread.Sleep(3000);
        
    }
    else  Console.WriteLine($"A Banda {bandaEscolida} não encontrada");
    
    Console.ReadKey();
    ExibirMenu(); 
}

void MediaBanda()
{
    Console.Clear();
    titleOptions("Media da Sua Banda");
     foreach (string i in ListBandas.Keys)
    {
        lugar++;
        Console.WriteLine($"{lugar}° banda {i}");   
    }
    Console.WriteLine("Escreva o nome da banda: ");
    string bandaEscolida = Console.ReadLine()!;

    if (ListBandas.ContainsKey(bandaEscolida))
    {
        double media =  ListBandas[bandaEscolida].Average();
        Console.WriteLine($"A media de notas da banda {bandaEscolida} é de {media}");
        Console.WriteLine("\n\n click em qualquer tecla");
        Console.ReadKey();
        ExibirMenu();
    } else  Console.WriteLine($"A Banda {bandaEscolida} não encontrada");
    Console.ReadKey();
        ExibirMenu();
}
Console.Clear();
logo();
    ExibirMenu();
    
