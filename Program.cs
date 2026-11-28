Console.WriteLine("Digite seu nome");
var name = Console.ReadLine();
Console.WriteLine("Digite sua Idade");
var age = Console.ReadLine();
Console.WriteLine("Agora digite sua 1 nota");
double nota1 = double.Parse(Console.ReadLine());
Console.WriteLine("Agora Digite sua 2 nota");
double nota2 = double.Parse(Console.ReadLine());

var resultado = (nota1 + nota2) / 2;

if (resultado >= 7)
{
    Console.WriteLine("Você esta aprovaodo");
}

else if (resultado >=5 && resultado < 7)
{
    Console.WriteLine("Você esta de recuperação");
}

else
{
    Console.WriteLine("Você Bombo");
}

Console.WriteLine(name);
Console.WriteLine(age);
Console.WriteLine(resultado);




