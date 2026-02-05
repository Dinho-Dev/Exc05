namespace test00
{
    class Program
            {
        static void Main(string[] args)
        {
            string firstName = "";
            double n1, n2, n3,soma = 0;
            Console.WriteLine("Digite Seu Nome: ");
            firstName = Console.ReadLine();
            Console.WriteLine("Digite sua Primeira Nota: ");
            n1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite sua Segunda Nota: ");
            n2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Digite sua Terceira Nota: ");
            n3 = Convert.ToDouble(Console.ReadLine());
            soma = (n1 + n2 + n3)/3;
            Console.WriteLine($"Seja Bem-Vindo {firstName}!\n");
            Console.WriteLine($"Sua Media é {soma}.\n");
            if (soma>=7)
            {
                Console.WriteLine("Aprovado!!!");
               
            }
            else if(soma>=5 && soma<7)
                {
                Console.WriteLine("Recuperação!!!");
            }
            else 
            {
                Console.WriteLine("Reprovado!!!");
                    }

        }
    }
}