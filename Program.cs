// PARTE DAS FRUTAS //

Console.WriteLine("Escolha quais frutas você quer?");

List<string> frutas = new List<string>();

frutas.Add("Morango");
frutas.Add("Laranja");
frutas.Add("Banana");
frutas.Add("Manga");
frutas.Add("Uva");
frutas.Add("Sair");

for (int i = 0; i < frutas.Count; i++)
{
    Console.WriteLine($"{i} - {frutas[i]}");
}

Console.Write("Digite o número da fruta escolhida (Digite -1 ou 5 para sair): ");
List<int> listaEscolhaFrutas = new List<int>();

while (true)
{
    int escolhaFrutas = int.Parse(Console.ReadLine());

    if (escolhaFrutas == -1)
    {
        break;
    }

    if(escolhaFrutas == 5)
    {
        Console.WriteLine("Você não escolheu nehuma fruta, que pena!");        
        break;
    }

    listaEscolhaFrutas.Add(escolhaFrutas);
}

Console.WriteLine("Você escolheu estas frutas: ");
for (int i = 0; i < listaEscolhaFrutas.Count; i++)
{
    int indice = listaEscolhaFrutas[i];

    if (indice >= 0 && indice < frutas.Count)
    {
        Console.WriteLine(frutas[indice]);
    }
}

// PARTE DOS LEGUMES //

Console.WriteLine("\nAgora quais legumes você vai querer?");

List<string> legumes = new List<string>()
{
    "Pepino",
    "Tomate",
    "Alface",
    "Cebola",
    "Cenoura"
};

for (int i = 0; i < legumes.Count; i++)
{
    Console.WriteLine($"{i} - {legumes[i]}");
}

Console.Write("Digite o número do legume escolhido (-1 para sair): ");
List<int> listaEscolhaLegumes = new List<int>();

while (true)
{
    int escolhaLegume = int.Parse(Console.ReadLine());
    if (escolhaLegume == -1)
    {
        break;
    }


    if(escolhaLegume == 5)
    {
        Console.WriteLine("Você não escolheu nehum legume, que pena!");        
        break;
    }
    listaEscolhaLegumes.Add(escolhaLegume);
}

Console.WriteLine("Você escolheu estes legumes: ");
for (int i = 0; i < listaEscolhaLegumes.Count; i++)
{
    int indice = listaEscolhaLegumes[i];

    if (indice >= 0 && indice < legumes.Count)
    {
        Console.WriteLine(legumes[indice]);
    }
}

// PARTE DA DONA JOANA

// Lista que junta tudo que foi comprado
List<string> vendas = new List<string>();

// Adiciona as frutas compradas
foreach (int indice in listaEscolhaFrutas)
{
    if (indice >= 0 && indice < frutas.Count)
    {
        vendas.Add(frutas[indice]);
    }
}

// Adiciona os legumes comprados
foreach (int indice in listaEscolhaLegumes)
{
    if (indice >= 0 && indice < legumes.Count)
    {
        vendas.Add(legumes[indice]);
    }
}

Console.WriteLine("\n----- RELATÓRIO DA DONA JOANA -----");

// Caso ninguém tenha comprado nada
if (vendas.Count == 0)
{
    Console.WriteLine("Nenhum produto foi vendido hoje.");
}
else
{
    // Contagem simples
    string maisVendido = "";
    string menosVendido = "";

    int maiorQuantidade = 0;
    int menorQuantidade = int.MaxValue;

    // Lista com todos os produtos (frutas + legumes)
    List<string> todosProdutos = new List<string>();
    todosProdutos.AddRange(frutas);
    todosProdutos.AddRange(legumes);

    foreach (string produto in todosProdutos)
    {
        if (produto == "Sair") continue; // ignora "sair"

        int quantidade = vendas.Count(v => v == produto);

        if (quantidade > 0)
        {
            Console.WriteLine($"{produto}: vendeu {quantidade} unidade(s).");
        }

        // Atualiza o mais vendido
        if (quantidade > maiorQuantidade)
        {
            maiorQuantidade = quantidade;
            maisVendido = produto;
        }

        // Atualiza o menos vendido (que vendeu pelo menos 1)
        if (quantidade > 0 && quantidade < menorQuantidade)
        {
            menorQuantidade = quantidade;
            menosVendido = produto;
        }
    }

    Console.WriteLine("\n----- RESULTADOS -----");

    if (maiorQuantidade == 0)
    {
        Console.WriteLine("Nada foi vendido hoje!");
    }
    else
    {
        Console.WriteLine($"Produto mais vendido: {maisVendido} ({maiorQuantidade} vendas)");
        Console.WriteLine($"Produto menos vendido: {menosVendido} ({menorQuantidade} venda(s))");
    }

    Console.WriteLine("\nQuando for reabastecer:");

    Console.WriteLine($"• Comprar MAIS de: {maisVendido}");
    Console.WriteLine($"• Comprar MENOS de: {menosVendido}");
}