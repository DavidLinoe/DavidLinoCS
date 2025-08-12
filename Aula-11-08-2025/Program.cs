using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula_11_08_2025
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Vamos resolver uma equacao de 2 grau" + "\n");
            Console.WriteLine("Digite o valor de A");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o valor de B");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o valor de C");
            int c = Convert.ToInt32(Console.ReadLine());

            int delta = (b * b) -( 4 * a * c);
            Console.WriteLine("Delta :" + delta);
            //int result =  ;



            Console.WriteLine("Digita um numero ai Uncle !");
            int number = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Seu numero é " + (number % 2 == 0 ? "PAR":"IMPAR"));

            Console.WriteLine("Digite a temperatura em F ");
            float temp = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine("A temperatura em C é : " + (5* ((temp - 32)/9)));



        }
    }
}
