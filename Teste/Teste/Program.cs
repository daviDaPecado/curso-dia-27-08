//Console.WriteLine("Digite o seu nome: ");

//string nome = Console.ReadLine();

//Console.WriteLine("Digite a sua idade:");
//int idade = int.Parse(Console.ReadLine());

//double altura = 1.80;

//bool fezAviversario = false;

//Console.WriteLine("Nome: " + nome);
//Console.WriteLine("idade: " + idade);

//// Coleta o primeiro numero da soma
//Console.WriteLine("Digite o primeiro numero");
//int num1 = int.Parse(Console.ReadLine());

//// Coleta o segundo numero da soma
//Console.WriteLine("Digite o segundo numero");
//int num2 = int.Parse(Console.ReadLine());

//// Faz a soma dos dois numeros
//int soma = num1 + num2;

////Mostra a soma na tela
//Console.WriteLine("O resultado da soma e = " + soma);


//Console.WriteLine($"Ola {nome}, com {idade} anos(s) de idade e {altura} de altura");




Console.WriteLine("Digite o nome do produto");
string nomeProduto = Console.ReadLine();

Console.WriteLine("Digite a quantidade de produto");
int quantidade = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o valor do produto");
double valorUnitario = double.Parse(Console.ReadLine());

Console.WriteLine("\nDigite quando voce tem para pagar");
double temDeDinheiro = double.Parse(Console.ReadLine());

double valorAPagar = valorUnitario - quantidade;


Console.WriteLine($"\nvoce esta comprando {quantidade} {nomeProduto}(s) no valor de {valorUnitario} cada, saindo no total {valorAPagar} e seu troco e de {temDeDinheiro - valorAPagar}");


