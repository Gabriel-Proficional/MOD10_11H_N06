using estudo_em_casa;
Console.Write("Qual a tua idade?: ");
int idade = Convert.ToInt32(Console.ReadLine());

Console.Write("Qual o teu nome?: ");
string nome = Console.ReadLine();
Teste obj1 = new Teste(nome:nome, idade:idade, nome_diretor:"Paulo");
Console.WriteLine($"A soma é {obj1.Soma()}");
Console.WriteLine($"O nome do diretor é {Teste.Modar_diretor("Raul")}");
obj1.Cor="Amarelo";
Console.WriteLine($"O aluno é {obj1.Cor}");
string[] alunos = { "Gabriel", "João", "Pedro" };

Teste2 obj2 = new Teste2("Gabriel", 17, "Paulo", alunos);

obj2.MostrarElementos();