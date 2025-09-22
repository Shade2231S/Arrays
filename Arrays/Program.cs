using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    internal class Program

    {

        static string[] weapon = { "Rifle", "Pistol", "Shotgun", "Bow" };
        static string currentweappon = weapon[0];
        static int[] maxammo = {5, 3, 2, 1 };
        static int[] ammo = new int [4];
        static void Main(string[] args)
        {
        


            Console.WriteLine();
               ammo[0] = maxammo[0];
               ammo[1] = maxammo[1];
               ammo[2] = maxammo[2];
               ammo[3] = maxammo[3]; 
            Console.WriteLine();


            Console.WriteLine(weapon[0]);            
            Console.WriteLine(weapon[1]);
            Console.WriteLine(weapon[2]);
            Console.WriteLine(weapon[3]);

            Console.ReadKey();
            Moreammo(weapon[0]);

        }
        static void Moreammo(string member)
        {
            int IndexOfAmmo = Array.IndexOf(weapon, member);
            ammo[IndexOfAmmo] += 5;
        }
        static void Fire(string Gunname)
        {
            int IndexofGuns = Array.IndexOf(weapon, Gunname);    
            ammo[IndexofGuns] -= 1;
        }
    }
}
