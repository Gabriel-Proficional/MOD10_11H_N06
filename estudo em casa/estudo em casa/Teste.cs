using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace estudo_em_casa
{
    public class Teste
    {
        const int num=200;
        readonly int idade;
        string nome;
        public string Cor {  get; set; }
        private static string nom_diretor;
        public Teste(string nome, int idade,string nome_diretor)
        {
            this.nome = nome;
            this.idade = idade;
            nom_diretor = nome_diretor;
          
        }   
        public static string Modar_diretor(string nome_diretor)
        {
            nom_diretor=nome_diretor;
            return nom_diretor;
        }
        
        public int Soma()
        {
            return idade + num;
        }
    }
}
