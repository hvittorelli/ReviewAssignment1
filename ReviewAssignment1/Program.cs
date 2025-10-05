using System;

namespace ReviewAssignment1
{
    public class Character
    {
        public string Name { get; set; }
        public string Affinity { get; set; }
        public int Health { get; set; }
        public int Strength { get; set; }

        public Character(string name, string affinity, int health, int strength)
        {
            Name = name;
            Affinity = affinity;
            Health = health;
            Strength = strength;
        }

        public virtual void Attack()
        {
            Random rand = new Random();
            int damage = rand.Next(0, Strength);
            Console.WriteLine($"{Name} uses {Affinity} to attack for {damage} damage!!");
            Strength -= damage;
        }

        public void TakeDamage(int damage)
        {
            Health -= damage;
            Console.WriteLine($"{Name} takes {damage} damage. Remaining health = {Health}");
        }

        public virtual void Heal(int amount)
        {
            Health += amount;
            Strength += amount;
            Console.WriteLine($"{Name} drinks healing potion and gains {amount} health. Current Health = {Health} and Current Strengh = {Strength}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Affinity: {Affinity}, Health: {Health}, Strength: {Strength}");
        }
    }

    public class Wizard : Character
    {
        public int SpellPower { get; set; }
        public string Wand { get; set; }
        public int Level { get; set; }

        public Wizard(string name, string affinity, int health, int strength, int spellpower, string wand, int level) : base(name, affinity, health, strength)
        {
            SpellPower = spellpower;
            Wand = wand;
            Level = level;
        }

        public override void Attack()
        {
            int damage = SpellPower + new Random().Next(0, Strength + 1);
            Console.WriteLine($"{Name} attacks with {Wand}, dealing {damage} damage!");
            Strength -= damage;
        }

        public virtual void CastSpell(string spellName)
        {
            int damage = SpellPower + 10;
            Console.WriteLine($"{Name} casts {spellName} with {Wand}, dealing {damage} damage!");
        }

        public virtual void LevelUp()
        {
            Level += 1;
            SpellPower += 5;
            Console.WriteLine($"{Name} has leveled up! New Level = {Level}, SpellPower: {SpellPower}");
        }

        public void DisplayWizardInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"SpellPower: {SpellPower}, Wand: {Wand}, Level: {Level}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Wizard's Name: ");
            string name = ValidateString(Console.ReadLine());

            Console.Write("Wizard's Affinity (e.g. lightning, fire, wind, water, etc): ");
            string affinity = ValidateString(Console.ReadLine());

            int health = GetIntInput("Starting health (1-99): ");
            int strength = GetIntInput("Starting strength (1-49):  ");
            int spellPower = GetIntInput("Starting spell power (1-9): ");
            int level = GetIntInput("Staring level (1-5): ");

            Console.Write("Wizard's wand name: ");
            string wand = ValidateString(Console.ReadLine());

            Wizard wizard = new Wizard(name, affinity, health, strength, spellPower, wand, level);

            int selection = Menu();
            while (selection != 7)
            {
                switch (selection)
                {
                    case 1:
                        wizard.Attack();
                        break;

                    case 2:
                        Console.Write("Enter spell name: ");
                        string spell = Console.ReadLine();
                        wizard.CastSpell(spell);
                        break;

                    case 3:
                        wizard.LevelUp();
                        break;

                    case 4:
                        int amount = GetIntInput("Enter heal amount: ");
                        wizard.Heal(amount);
                        break;

                    case 5:
                        int damage = GetIntInput("Enter damage amount: ");
                        wizard.TakeDamage(damage);
                        break;

                    case 6:
                        wizard.DisplayWizardInfo();
                        break;

                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }
                selection = Menu();

            }
        }

        static int Menu()
        {
            Console.WriteLine("--- Game Menu ---");
            Console.WriteLine("1. Attack");
            Console.WriteLine("2. Cast Spell");
            Console.WriteLine("3. Level Up");
            Console.WriteLine("4. Heal");
            Console.WriteLine("5. Take Damage");
            Console.WriteLine("6. Display Info");
            Console.WriteLine("7. Exit");

            string choice = Console.ReadLine();
            int result;
            while (!int.TryParse(choice, out result) || result < 1 || result > 7)
            {
                Console.Write("Invalid input. Enter number between 1-7: ");
                choice = Console.ReadLine();
            }
            return result;
        }

        static int GetIntInput(string prompt)
        {
            int result;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out result))
            {
                Console.Write("Invalid input." + prompt);
            }
            return result;
        }

        static string ValidateString(string input)
        {
            while (string.IsNullOrEmpty(input))
            {
                Console.Write("Input cannot be empty. Please enter a valid string: ");
                input = Console.ReadLine();
            }
            return input;
        }

    }
}
