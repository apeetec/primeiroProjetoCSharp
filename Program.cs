// See https://aka.ms/new-console-template for more information
Console.WriteLine("Olá, Mundo!");
Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine();
Console.WriteLine("Digite seu sobrenome:");
string sobrenome = Console.ReadLine();
Console.WriteLine("Digite sua idade:");
int idade = int.Parse(Console.ReadLine());

if (nome != null && sobrenome != null && idade > 8)
{
    Console.WriteLine($"Olá, {nome} {sobrenome}, você tem {idade} anos.");
    Console.WriteLine("Bem-vindo ao mundo da programação!");
    Console.WriteLine("Esse é meu primeiro programa em C# desde o curso da ETEC");
    Console.WriteLine("Estou muito feliz por estar aprendendo a programar!");
    Console.WriteLine("Esse vai ser um código simples de cálculo");
    Console.WriteLine("Digite o primeiro número:");
    double num1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Digite o segundo número:");
    double num2 = double.Parse(Console.ReadLine());
    double resultado = num1 + num2;
    while(resultado != 100)
    {
        Console.WriteLine("O programa será encerrado quando a soma dos números for igual a um resultado secreto");
        Console.WriteLine("Digite o primeiro número:");
        num1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite o segundo número:");
        num2 = double.Parse(Console.ReadLine());
        resultado = num1 + num2;
    }
    Console.WriteLine("Parabéns, você acerto o resultado secreto");
}


