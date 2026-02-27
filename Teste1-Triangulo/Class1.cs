using System;
using System.Collections.Generic;
using System.Text;

namespace Teste1_Triangulo
{
    internal class Triangulo
    {
       



        public static void ClassificarTriangulo()

        {
            int lado1, lado2, lado3;

            Console.Clear();

            Console.WriteLine("Informe o valor do lado 1");
            lado1 = Convert.ToInt32(Console.ReadLine());
            Console.Clear();

            Console.WriteLine("Informe o valor do lado 2");
            lado2 = Convert.ToInt32(Console.ReadLine());
            Console.Clear();

            Console.WriteLine("Informe o valor do lado 3");
            lado3 = Convert.ToInt32(Console.ReadLine());
            Console.Clear();

            if (lado1 < 0 || lado2 < 0 || lado3 < 0)
            {
                Console.WriteLine("Informe um valor maior ou igual a 0");
                
            }
            else if (lado1 == lado2 && lado1 == lado3 && lado3 == lado2)
            {
                Console.WriteLine("O triângulo é equilatero");
                
            }
            else if (lado1 == lado2 || lado2 == lado3 || lado1 == lado3)
            {
                Console.WriteLine("O triângulo é isóceles");
                
            }
            else
            {
                Console.WriteLine("O triângulo é escaleno");
            }
            Console.ReadKey();
            Console.Clear();
             
            
        }
       
        
     
    }
    
    
}
