using System;

namespace SimuladorSmartTV
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese marca: ");
            string marca = Console.ReadLine();

            Console.Write("Ingrese pulgadas: ");
            int pulgadas = Convert.ToInt32(Console.ReadLine());

            Console.Write("Es premium? (S/N): ");
            string premiumTexto = Console.ReadLine().ToUpper();

            bool esPremium;

            if (premiumTexto == "S")
            {
                esPremium = true;
            }
            else
            {
                esPremium = false;
            }

            SmartTV tv = new SmartTV(marca, pulgadas, esPremium);

            int op = 0;

            while (op != 6)
            {
                Console.Clear();

                Console.WriteLine($"SMART TV {tv.CodigoConfig}");

                Console.WriteLine($"Estado: {(tv.Encendido ? "ENCENDIDA" : "APAGADA")}");
                Console.WriteLine($"Canal: {tv.CanalActual}");

                if (tv.Volumen == 0)
                {
                    Console.WriteLine("Volumen: MUTE");
                }
                else
                {
                    Console.WriteLine($"Volumen: {tv.Volumen}");
                }

                Console.WriteLine();

                Console.WriteLine("1- Power");
                Console.WriteLine("2- CH+");
                Console.WriteLine("3- Ir a canal");
                Console.WriteLine("4- Vol+");
                Console.WriteLine("5- Vol-");
                Console.WriteLine("6- Salir");

                op = Convert.ToInt32(Console.ReadLine());

                string resultado = "";

                switch (op)
                {
                    case 1:

                        resultado = tv.Power();

                        break;

                    case 2:

                        resultado = tv.CambiarCanal();

                        break;

                    case 3:

                        Console.Write("Ingrese canal: ");
                        int canal = Convert.ToInt32(Console.ReadLine());

                        resultado = tv.CambiarCanal(canal);

                        break;

                    case 4:

                        resultado = tv.RegularVolumen(true);

                        break;

                    case 5:

                        resultado = tv.RegularVolumen(false);

                        break;
                }
            }
        }
    }
}