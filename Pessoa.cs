using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGenericoDeCadastro
{
    internal class Pessoa
    {
        public string Nome { get; }

        public bool Ativo { get; set; }

        public Pessoa(string nome)
        {
            this.Nome = nome;
            this.Ativo = true;
        }
    }
}
