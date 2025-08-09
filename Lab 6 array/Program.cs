using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_6_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] celsuisTemp = new float[5];
            float[] fahrenheitTemp = new float[5];

            Console.WriteLine("Enter 5 Celsius temperatures:");

            for (int i = 0; i < celsuisTemp.Length; i++)
            {
                Console.Write($"Celsius {i + 1}: ");
                celsuisTemp[i] = float.Parse(Console.ReadLine());
                fahrenheitTemp[i] = (celsuisTemp[i] * 9 / 5) + 32;
            }
            Console.WriteLine("\nCelsius to Fahrenheit conversion & Category:");
            for (int i = 0; i < celsuisTemp.Length; i++)
            {
                string category = fahrenheitTemp[i] < 32 ? "Freezing" :
                                  fahrenheitTemp[i] < 50 ? "Cold" :
                                  fahrenheitTemp[i] < 70 ? "Warm" : "Hot";
                Console.WriteLine($"Celsius: {celsuisTemp[i]}°C, Fahrenheit: {fahrenheitTemp[i]}°F, Category: {category}");
            }
            Console.ReadLine();
        }
      
        }
    }

