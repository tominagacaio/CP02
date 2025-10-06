using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace checkpoint02
{
    internal class Caminhao : Veiculo
    {
        public override void Acelerar()
        {
            Console.WriteLine("Caminhão acelerando lentamente...");
        }
    }
}
