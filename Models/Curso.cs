using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace matriculaCursoTest.Models
{
    public class Curso
    {
        Random rnd = new Random();
        public Curso() { }
        public Curso(string nome)
        {
            Nome = nome;
        }
        public string Nome { get; set; }

        //Teste Usando Dicionário
        public Dictionary<int, string> AlunosMatriculados = new Dictionary<int, string>();
        //
        public int GerarRa(int min, int max)
        {
            int num = 0;
            bool condition = true;
            while (condition)
            {
                int random = rnd.Next(min, max);
                if (!AlunosMatriculados.ContainsKey(random))
                {
                    num = random;
                    condition = false;
                }
            }
            return num;
        }

        public void AdicionarAluno(Pessoa aluno)
        {
            int _ra = GerarRa(min: 1000, max: 9999);
            //Teste
            AlunosMatriculados.Add(_ra, aluno.NomeCompleto);
        }
        public void RemoverAluno(Pessoa aluno)
        {
            //Teste
            try
            {
                if (AlunosMatriculados.ContainsValue(aluno.NomeCompleto))
                {
                    foreach (var i in AlunosMatriculados)
                    {
                        if (i.Value.Equals(aluno.NomeCompleto))
                        {
                            AlunosMatriculados.Remove(i.Key);
                        }
                    }
                }
                else
                {
                    throw new Exception("Aluno não encontrado!");
                }
            }catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public int ObterQntdDeAlunosMatriculados()
        {
            //Teste
            int quantidade = AlunosMatriculados.Count;
            Console.WriteLine($"Quantidade de alunos {quantidade}");
            return quantidade;
        }
        public void ListarAlunos()
        {
            Console.WriteLine($"Alunos do curso de: {Nome}");
            //Teste
            foreach (var aluno in AlunosMatriculados)
            {
                Console.WriteLine($"Aluno: {aluno.Value} - RA: {aluno.Key}");
            }
            Console.WriteLine("");
        }
    }
}