using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task9_Itp_Argyn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, num2;
            char operators;
            Console.WriteLine("enter the first value: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the operators (# for combination, % for modulus, $ for permutation): ");
            operators = Convert.ToChar(Console.ReadLine());
            Console.WriteLine("enter the second value: ");
            num2 = Convert.ToInt32(Console.ReadLine());
            double q, w, e, t;
            q = num1 + num2;
            w = num1 - num2;
            e = num1 * num2;
            t = num1 / num2;
            if (operators == '+') { Console.WriteLine("answer is {0}", q); }
            else if (operators == '-') { Console.WriteLine("answer is {0}", w); }
            else if (operators == '*') { Console.WriteLine("answer is {0}", e); }
            else if (operators == '/') { Console.WriteLine("answer is {0}", t); }
            else if (operators == '#') 
            {
                Console.WriteLine("\nEnter the number of items to choose (k):");
                int k = Convert.ToInt32(Console.ReadLine());
                long combinationresult = CalculateCombination(num1 + num2, k);
                Console.WriteLine("answer is {0}", combinationresult); 
            }
            else if (operators == '%') 
            {
                
                double modulusResult = (num1 + num2 ) % num2;
                Console.WriteLine("answer is {0}", modulusResult); 
            }
            else if (operators == '$') 
            {
                Console.WriteLine("\nEnter the number of items to arrange (k):");
                int kPermutation = Convert.ToInt32(Console.ReadLine());
                long permutationResult = CalculatePermutation(num1 + num2, kPermutation);
                Console.WriteLine("answer is {0}", permutationResult); 
            }
            else { Console.WriteLine("your integor is wrong"); }
            Console.ReadLine();
        }

        static long CalculateCombination(int n, int k)
        {
            long result = 1;
            for (int i = 1; i <= k; i++) 
            {
                result *= n--;
                result /= i;
            }
            return result;
        }

        static long CalculatePermutation(int n, int k)
        {
            long result = 1;
            for(int i = 0;i <= k; i++)
            {
                result *= n--;
            }
            return result;
        }

    }
}
