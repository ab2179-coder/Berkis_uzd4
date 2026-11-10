using System;

class Program
{
    static void Main()
    {
        int skaits = 0;
        int summa = 0;
        int pozitivi = 0;
        int negativi = 0;
        int lielakais = 0;

        while (true)
        {
            Console.Write("Ievadi skaitli (0 - beigt): ");
            int skaitlis = int.Parse(Console.ReadLine());

            if (skaitlis == 0)
                break;

            if (skaitlis > 0)
                pozitivi++;
            else
                negativi++;

            if (skaits == 1 || skaitlis > lielakais)
                lielakais = skaitlis;
        }

        if (skaits == 0)
            Console.WriteLine("Nav ievadīts neviens skaitlis");
        else
        {
            Console.WriteLine("Skaits: " + skaits);
            Console.WriteLine("Summa: " + summa);
            Console.WriteLine("Vidējais: " + ((double)summa / skaits).ToString("0.00"));
            Console.WriteLine("Pozitīvi: " + pozitivi);
            Console.WriteLine("Negatīvi: " + negativi);
            Console.WriteLine("Lielākais: " + lielakais);
        }
    }
}




