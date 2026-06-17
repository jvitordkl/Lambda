using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lambda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Atv1();
        }

        public static void String()
        {
            List<string> pessoas = new List<string>();

            pessoas.Add("Reinaldo Lima");
            pessoas.Add("Maria Joaquina");
            pessoas.Add("Pedro Silva Cardoso");
            pessoas.Add("Bianca da Silva Souza");
            pessoas.Add("Zelia Maria de Cavalho");
            pessoas.Add("Andriana Pereira de Lima");


            Console.WriteLine("############### FILTRO DE NOMES ###############\n");

            //Filtrando nomes
            //FirstOrDefault() => primeiro por padrão
            var pessoasPesquisado = pessoas.Where(p => p == "Pedro Silva Cardoso").FirstOrDefault();

            Console.WriteLine(pessoasPesquisado);

            Console.WriteLine("\n############### FILTRO DE NOMES ###############\n");


            var nomesFiltrados = pessoas.Where(p => p.Contains("Lima")).ToList();

            foreach (var nomes in nomesFiltrados)
            {
                Console.WriteLine($"Nome: {nomes}");
            }


            Console.WriteLine("\n############### NOMES EM ORDEM ALFABÉTICA ###############\n");

            var nomesOrdenados = pessoas.OrderBy(o => o).ToList();

            foreach (var nome in nomesOrdenados)
            {
                Console.WriteLine($"Nome: {nome}");
            }
        }

        public static void Numero()
        {
            List<double> valores = new List<double>();

            int cont = 0;
            Random rand = new Random();
            while(cont < 500)
            {
                valores.Add(rand.Next(1,500000));
                cont++;
            }


            //Quantos valores acima de 3000 foram gerados
            var qtdValor1 = valores.Where(x=>x>3000).Count();
            Console.WriteLine($"Quantos valores acimda de 3000 existem: {qtdValor1}");
            var percentual = ((qtdValor1*1.0)/(valores.Count()*1.0))*100;
            Console.WriteLine($"%{percentual}");

            double soma = valores.Sum(x => x);
            Console.WriteLine($"Total soma: {soma}");


            double media = valores.Average(x=>x);
            Console.WriteLine($"Total da Média: {media}");

            double maior = valores.Max(x=>x);
            Console.WriteLine($"Valor do maior número: {maior}");

            double menor = valores.Min(x=>x);
            Console.WriteLine($"Valor do menor número: {menor}");
        }

        public static void Atv1()
        {
            List<double> valores = new List<double>();

            int cont = 0;
            Random rand = new Random();
            while (cont < 500)
            {
                valores.Add(rand.Next(1, 500000));
                cont++;
            }

            var numerosFilOrd = valores.Where(x => x >= 50000).ToList();
            numerosFilOrd.Sort();
            numerosFilOrd.Reverse();

            foreach(double valor in numerosFilOrd)
            {
                Console.WriteLine($"Valor: {valor}");
            }
        }
    }
}
