using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projeto05
{
    internal class Conversão
    {
        // Método responsável por converter milhas marítimas em quilômetros
        public double ConverterMilhasParaKm(double milhasMaritimas)
        {
            // 1 milha marítima possui 1.852 metros
            // Dividindo por 1000, temos o valor em quilômetros
            return (milhasMaritimas * 1852) / 1000;
        }
    }
}