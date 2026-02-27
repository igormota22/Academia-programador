using Teste1_Triangulo;

internal class Program 
{
    private static void Main(string[] args)
    {
        int opcao;

        while (true)
        {
            Console.WriteLine("Escolha uma opção:");
            Console.WriteLine("1 - Classificar triângulo");
            Console.WriteLine("2 - Sair");




            opcao = Convert.ToInt32(Convert.ToInt32(Console.ReadLine()));


            switch (opcao)
            {

                case 1:

                    Triangulo.ClassificarTriangulo();
                    Console.Clear();
                    break;
                   
                case 2:
                    return;
                    
                default:
                    Console.Clear();
                    Console.WriteLine("Opção invalida");
                    Console.ReadKey();
                    Console.Clear();
                    break;

            }
            
        }
        
        
    }
}