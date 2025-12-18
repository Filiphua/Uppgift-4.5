using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Skriv ett heltal");
        string heltal = Console.ReadLine();
        string resultat = "";

        for (int i = 0; i < heltal.Length; i++)
        {
            string tecken = heltal[i].ToString();
            int siffra = int.Parse(tecken);
            if (siffra == 9)
            {
                resultat += "0";
            }
            else
            {
                resultat += (siffra + 1).ToString();
            }
            Console.WriteLine(resultat);

        }
    }
}