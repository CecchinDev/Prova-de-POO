using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Desenvolvedor : Funcionario
    {
        public override void CalcularBonificacao()
        {
            Console.WriteLine("Calculando bonificação do desenvolvedor...");
        }
    }
}