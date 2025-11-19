using System;

namespace MeuPrograma
{
    class Program
    {
        public static void Main(string[] args)
        {
            // --- a area de declaracao de variaveis e inicializacao e aqui ---
            //criando um vetor(array) com 50 posicoes e inicializando soma
            int[] numeros = new int[5];
            int soma = 0;
            Console.WriteLine("digite 5 numeros inteiros:"); 

            for (int i = 0; i < numeros.Length; i++)
            {
                Console.Write("digite um valor inteiro " + (i + 1) + ": "); 
                numeros[i] = int.Parse(Console.ReadLine());
                soma += numeros[i]; 
            }

            double media = (double)soma / numeros.Length; 

            // --- encontrar valor mais proximo ---

            int numeroMaisProximo = numeros[0]; 
            double menorDiferenca = Math.Abs(numeros[0] - media);
            for (int i = 1; i < numeros.Length; i++) 
            {
                double diferencaAtual = Math.Abs(numeros[i] - media); 

                if (diferencaAtual < menorDiferenca)
                {
                    menorDiferenca = diferencaAtual;
                    numeroMaisProximo = numeros[i];
                }
            }
            
            Console.WriteLine("O valor na lista que mais se aproxima da média é: " + numeroMaisProximo);
        }
    }
}