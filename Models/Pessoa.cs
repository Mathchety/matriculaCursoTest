using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace matriculaCursoTest.Models
{
    public class Pessoa
    {
        public Pessoa() { }
        public Pessoa(string nome, string sobrenome)
        {
            Nome = nome;
            Sobrenome = sobrenome;
        }

        private string _nome;
        private string _sobrenome;
        private int _idade;
        private string plural;
        public string Nome
        {
            get => _nome.ToUpper();

            set
            {
                if (value == "")
                {
                    throw new ArgumentException("Preencha o campo Nome");
                }
                _nome = value;
            }
        }

        public string Sobrenome
        {
            get => _sobrenome.ToUpper();

            set
            {
                if (value == "")
                {
                    throw new ArgumentException("Preencha o campo Sobrenome");
                }
                _sobrenome = value;
            }
        }

        public string NomeCompleto => $"{Nome} {Sobrenome}";
        public int Idade
        {
            get => _idade;

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Idade inválida");
                }
                _idade = value;
            }
        }

        public void Apresentar()
        {
            plural = _idade == 1 ? "ano" : "anos";
            Console.WriteLine($"Olá me chamo {NomeCompleto} e tenho {Idade} {plural}.");
        }
    }
}