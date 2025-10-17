Console.WriteLine("Digite a 1º nota:");
double nota1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a 2º nota:");
double nota2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a 3º nota:");
double nota3 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o peso 1");
double peso1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o peso 2");
double peso2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o peso 3");
double peso3 = double.Parse(Console.ReadLine());

double media = (nota1 * nota1) + (nota2 * nota2) + (nota3 * nota3);

    double soma = peso1 + peso2 + peso3;


Console.WriteLine("Média do aluno:" + media.ToString("f2"));

if (media >= 7.0)
    Console.WriteLine("Aluno Aprovado!");

else
    Console.WriteLine("Aluno Reprovado!");
Console.ReadKey();