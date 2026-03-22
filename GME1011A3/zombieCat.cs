using GME1011A3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroInheritance
{
    internal class zombieCat : Minion
    {
        // cat zombi is tankie so it has armour
        public zombieCat(int health, int armour) : base(health, armour)
        {
            _armour = 5;
        }
        // deals between 5 and 10 damage
        public override int DealDamage()
        {
            Random rng = new Random();
            return rng.Next(5,11);
        }
        public int CatScratch()
        {
            Console.WriteLine("Mmmeeeooowww!!!");
            Random rng = new Random();
            return rng.Next(10,16);
        }
        public override string ToString()
        {
            return "ZombieCat[" + base.ToString() + "]";
        }
    }
}
