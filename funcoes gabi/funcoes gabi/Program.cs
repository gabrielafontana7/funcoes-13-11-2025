//TREINO --- funçã0 sla oq
static void saudacaosimples()
{
    Console.WriteLine("Bem vindo ao SENAI");
}
int i = 0;
while (i < 1)
{
    saudacaosimples();
    i++;
}
//TREINO 2 --- função com parâmetro sem retorno 
static void Exibirmensagem(string nome, string tarefa)
{
    Console.WriteLine($"Meu nome é: {nome} e desenvolvo {tarefa}");
}
//essa função necessita dos parâmetros nome e tarefa do tipo string 
Exibirmensagem("Gabriela", "programas");
//TREINO 3 
static void somarnumeros(double n1, double n2)
{
    double resultado = n1 + n2;
     
    Console.WriteLine(resultado.ToString());
}
somarnumeros(35.5, 17.5);
//TREINO 4 
static double CalcIMC(double peso, double altura)
{
    double IMC = peso / Math.Pow(altura, 2);

    return IMC; 
}