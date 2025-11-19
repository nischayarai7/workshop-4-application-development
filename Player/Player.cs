using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Player
{
    public class Player
    {
        // Add properties, methods, and constructors as needed

        public string playerName;
        public int level;
        public int health;

        // Default constructor - only prints message
        public Player()
        {
            Console.WriteLine("Default constructor has been called.");
        }
        //parameterized constructor which will set the value of all three fields. 
        public Player(string name, int lvl, int hp)
        {
            playerName = name;
            level = lvl;
            health = hp;
        }
    }
}
