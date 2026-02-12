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
        public List<Pessoa> Alunos { get; set; }
        public List<int> Ra { get; set; }

        public int GerarRa(int min, int max)
        {
            int num = 0;
            bool condition = true;
            while (condition)
            {
                int random = rnd.Next(min, max);
                if (!Ra.Contains(random))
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
            Alunos.Add(aluno);
            Ra.Add(_ra); 
            
        }
        public bool RemoverAluno(Pessoa aluno)
        {
            int index = Alunos.IndexOf(aluno);
            Alunos.Remove(aluno); 

           return Ra.Remove(Ra[index]);
        }
        public int ObterQntdDeAlunosMatriculados()
        {
            int quantidade = Alunos.Count;
            return quantidade;
        }
        public void ListarAlunos()
        {
            Console.WriteLine($"Alunos do curso de: {Nome}");
            foreach (Pessoa aluno in Alunos)
            {
                Console.WriteLine($"Aluno: {aluno.NomeCompleto} - RA: {Ra[Alunos.IndexOf(aluno)]}");
            } 
            Console.WriteLine("");
        }
    }
}