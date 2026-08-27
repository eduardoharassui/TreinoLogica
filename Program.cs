using System;

namespace AnalisarNumeros
{
    public class Program 
    {
        public static void Main(string[] args)
        {
            Console.Write("Digite o 1º número inteiro:");
            int numero = int.Parse(Console.ReadLine());
            Console.Write("Digite o 2º número inteiro:");
            int numero2 = int.Parse(Console.ReadLine());
            Console.Write("Digite o 3º número inteiro:");
            int numero3 = int.Parse(Console.ReadLine());

            int soma = numero + numero2 + numero3;

            double media = (double)soma / 3;

            Console.WriteLine("A soma dos três números é: " + soma);

            Console.WriteLine("A média dos três números é: " + media);

            if (numero > numero2 && numero > numero3)
            {
                Console.Write("O primerio número " + numero + " é o maior número.");
            }

            else if (numero2 > numero && numero2 > numero3)
            {
                Console.Write("O segundo número " + numero2 + " é o maior número.");
            }
            else if (numero3 > numero && numero3 > numero2)
            {
                Console.Write("O terceiro número " + numero3 + " é o maior número.");
            }

            if (numero < numero2 && numero < numero3)
            {
                Console.WriteLine("O menor número é: " + numero);
            }
            else if (numero2 < numero && numero2 < numero3)
            {
                Console.WriteLine("O menor número é: " + numero2);
            }
            else if (numero3 < numero && numero3 < numero2)
            {
                Console.WriteLine("O menor número é: " + numero3);
            }

            else
            {
                Console.WriteLine("Os números são iguais.");
            }
            int contadorPares = 0;
            int contadorImpares = 0;

            if (numero % 2 == 0)
            {
                contadorPares = contadorPares + 1;
            }
            else
            {
                contadorImpares = contadorImpares + 1;
            }

            if (numero2 % 2 == 0)
            {
                contadorPares = contadorPares + 1;
            }
            else
            {
                contadorImpares = contadorImpares + 1;
            }

            if (numero3 % 2 == 0)
            {
                contadorPares = contadorPares + 1;
            }
            else
            {
                contadorImpares = contadorImpares + 1;
            }

            Console.WriteLine("Quantidade de números pares: " + contadorPares);
            Console.WriteLine("Quantidade de números ímpares: " + contadorImpares);
        }
    }
}