using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    public class Funcionario
    {
        public string nome;
        public int idade;

        public virtual double Comissao()
        {
            return 5000;
        }
    
    }
}
