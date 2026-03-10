using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGenericoDeCadastro
{
    internal class Cadastro<T> where T : Pessoa
    {
        private Dictionary<int, T> dictCadastro = new Dictionary<int, T>();

        public bool Adicionar(int id, T item)
        {
            if (!dictCadastro.TryGetValue(id, out var value))
            {
                dictCadastro.Add(id, item);
                return true;
            }
            return false;
        }

        public Dictionary<int, T> Listar()
        {
            if (dictCadastro.Count == 0)
            {
                return null;
            }
            return dictCadastro;
        }

        public Dictionary<int, T> Buscar(int id)
        {
            if (dictCadastro.TryGetValue(id, out var value))
            {
                return new Dictionary<int, T>() { { id, value } };
            }
            return null;
        }

        public bool RemoverPessoa(int id)
        {
            if (dictCadastro.TryGetValue(id, out var value) && dictCadastro[id] is Pessoa)
            {
                dictCadastro[id].Ativo = false;
                return true;
            }
            return false;
        }
    }

}
