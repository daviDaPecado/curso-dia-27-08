using System.ComponentModel.Design;

Console.Write("=== Calculdora de IMC ===");
bool calcularNovamente = false;

do
{
    Console.Write("digite seu peso(kg): ");
    double peso = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("digite sua altura(m): ");
    double altura = Convert.ToDouble(Console.ReadLine());

    double imc = peso / (altura * altura);

    if (imc < 18.5)
    {
        Console.WriteLine($"IMC de {imc} classificacao Baixo Peso");
    }
    else if (imc >= 18.6 && imc <= 24.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao normal peso");
    }
    else if (imc >= 25 && imc <= 29.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao sobrepeso");
    }
    else if (imc >= 30 && imc <= 34.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao obesidade grau 1");
    }
    else if (imc >= 35 && imc < 39.9)
    {
        Console.WriteLine($"IMC de {imc} classificacao obesidade grau 2");
    }
    else
    {
        Console.WriteLine($"IMC de {imc} classificacao obesidade grau 3");
    }

    switch (imc)
    {
        case <= 18.5:
            Console.WriteLine($"IMC de {imc:F2}classificacao Baixo Peso");
            break;
        case >= 18.6 and <= 24.9:
            Console.WriteLine($"IMC de {imc:F2} classificacao peso normal");
            break;
        default:
            Console.WriteLine($"IMC de {imc:F2} classificacao obesidade grau 3");
            break;
    }

    Console.WriteLine("deseja calcular o IMC novamente? (1 = sim, 2 = nao)");
    int desicao = Convert.ToInt32(Console.ReadLine());

    switch (desicao)
    {
        case 1:
            calcularNovamente = true;
            break;
        case 2:
            Console.WriteLine("\nobrigado OSoares_07");
            calcularNovamente = false;
            break;

    }
}while (    calcularNovamente == true);