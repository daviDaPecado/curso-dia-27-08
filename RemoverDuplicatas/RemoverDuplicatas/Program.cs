// Código para remover duplicatas
Console.WriteLine("Digite 10 números: ");
int[] numeros = new int[10];
int[] temporario = new int[10];
bool duplicado = false;
for(int i = 0; i < numeros.Length; i++)
{
    numeros[i] = int.Parse(Console.ReadLine());
}
//Encontrando números duplicados
int tamArray = 0;
for(int i = 0; i < numeros.Length; i++)
{
    duplicado = true;
    for(int j = 0; j < tamArray; i++)
    {
        if (temporario[i] == numeros[j])
        {
            duplicado = false;
            break;
        }
    }
    if (!duplicado)
    {
        temporario[tamArray] = numeros[i];
    }

}

int[] unicos = new int[tamArray];

for(int i = 0; i < unicos.Length; i++)
{
    unicos[i] = temporario[i];
}

for(int i = 0; i < unicos.Length; i++)
{
    Console.WriteLine(unicos[i]);
}