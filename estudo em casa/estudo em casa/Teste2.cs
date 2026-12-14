
using System;
using System.Collections.Generic;

namespace estudo_em_casa 
{
    public class Teste2 : Teste
    {
        List<string> nom_alunos = new List<string>();

        public Teste2(string nome, int idade, string nome_diretor, string[] elementos)
            : base(nome, idade, nome_diretor)
        {
            foreach (string aluno in elementos)
            {
                nom_alunos.Add(aluno);
            }
        }

        public void MostrarElementos()
        {
            foreach (string aluno in nom_alunos)
            {
                Console.WriteLine(aluno);
            }
        }
    }
}
