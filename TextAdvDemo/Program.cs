//using System.Collections.Generic; // IMPORT LISTS
using System;
using System.Collections.Generic;

namespace TextAdvDemo
{
    class Program
    {
        //PLAYER VARS
        static Random randomNumGen = new Random();
        static int health = 100;
        static int score = 0;

        //ARRAYS -> LIST
        //WORLD
        //Rooms, clear the room tracker, inventory, etc.
        static List<string> rooms = new List<string>() { "Drawbridge", "Courtyard", "Barracks", "Throne Room" };
        //Dynamic and it collects the rooms I clear
        static List<string> clearedRooms = new List<string>(); //Track cleared rooms
        static List<string> inventory = new List<string>();  //Items are basic words

        //Encounter -> Monster, NPC, etc.
        static List<string> encounters = new List<string>() { "Evil Guard", "Evil Knight", "Evil King" };
        static List<int> monsterPower = new List<int>() { 10, 20, 25 }; //Damage counters

        static void Main(string[] args)
        {
            RunGame();
        }

        //METHOD LOGIC
        static void RunGame()
        {
            Console.WriteLine($"Welcome to this Castle Adventure");
            Console.WriteLine($"Try and cross the drawbridge. To win your adventure you need pass the courtyard, barracks and throne room");

            while (true)
            {
                //If player health is 0, end game
                if (health <= 0)
                {
                    Console.WriteLine("You lost!");
                    break; //Exit to the game loop
                }

                //IF they clear all the world areas they also EXIT the game
                if (clearedRooms.Count == rooms.Count)
                {
                    Console.WriteLine("You won!");
                    break;
                }

                //Main Game Menu Loop
                Console.WriteLine($"Current Player Stats Health:{health} Score:{score} ");
                Console.WriteLine("Where to next....");

                //LOOP list logic
                for (int i = 0; i < rooms.Count; i++)
                {
                    string updateStatusMsg = clearedRooms.Contains(rooms[i]) ? " (cleared)" : "";
                    Console.WriteLine($"{i + 1}.{rooms[i]}{updateStatusMsg}.");
                }

                //Invetory
                //Quit
                Console.WriteLine($"{rooms.Count + 1}. Inventory");
                Console.WriteLine($"{rooms.Count + 2}. Quit");

                Console.WriteLine("Enter a number: ");
                string input = Console.ReadLine(); //Why not just use conversion? I just wanted show another way
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid Number");
                    continue;// Dont leave the main game <- run the start of while again
                }

                if (choice == rooms.Count + 1)
                {
                    ShowInventory();
                    //CHOICE USE THIS LATER
                    Console.ReadKey();
                    continue;
                }
                if (choice == rooms.Count + 2)
                {
                    Console.WriteLine("You retreat to fight another day.");
                    break;
                }

                switch (choice)
                {
                    case 1:
                        DrawBridge();
                        break;
                    case 2:
                        Courtyard();
                        break;
                    case 3:
                        Barracks();
                        break;
                    case 4:
                        ThroneRoom();
                        break;
                    default:
                        Console.WriteLine("Invalid choice, try again");
                        break;
                }

                //CHOICE USE THIS LATER
                Console.ReadKey();
            }

            Console.WriteLine($"\nFinal Score: {score}");
            Console.WriteLine("Thanks for playing!");
        }

        static void DrawBridge()
        {
            //Random number + we can also do this enounter
            Console.WriteLine($"The drawbridge ahead has MONSTER");
            //Inventory check OR found item? Random is equal to how valuable the item is

            HandleRoomEnter("Drawbridge", onEnter: () =>
            {
                Console.WriteLine("The chains groan as the bridge lowers. A cold mist rolls in...");
                FindItemChance("Rusty Key", 60);
                RandomEncounter(); // Evil Guard / Evil Knight possible here
                AfterEncounterPrompt();
            });
        }

        static void Courtyard()
        {
            HandleRoomEnter("Courtyard", onEnter: () =>
            {
                Console.WriteLine("An overgrown courtyard. Crows scatter as you step forward.");
                FindItemChance("Healing Herb", 50);
                RandomEncounter();
                AfterEncounterPrompt();
            });
        }

        static void Barracks()
        {
            HandleRoomEnter("Barracks", onEnter: () =>
            {
                Console.WriteLine("Dusty bunks and broken spears. Something lurks in the shadows...");
                FindItemChance("Steel Dagger", 40);
                RandomEncounter();
                AfterEncounterPrompt();
            });
        }

        static void ThroneRoom()
        {
            HandleRoomEnter("Throne Room", onEnter: () =>
            {
                Console.WriteLine("Twin braziers flare as you enter. A spectral presence fills the hall...");
                BossEncounter();
                AfterEncounterPrompt();
            });
        }

        // ===== Helper Gameplay Methods (additions to finish the game) =====

        static void HandleRoomEnter(string roomName, Action onEnter)
        {
            Console.WriteLine($"\n== {roomName} ==");
            if (!clearedRooms.Contains(roomName))
            {
                onEnter?.Invoke();
                clearedRooms.Add(roomName);
            }
            else
            {
                Console.WriteLine("You’ve already cleared this area.");
                // small chance to find a tiny bonus on return
                if (randomNumGen.Next(1, 101) <= 20)
                {
                    Console.WriteLine("You spot a forgotten coin. +2 Score.");
                    score += 2;
                }
            }
        }

        static void ShowInventory()
        {
            Console.WriteLine("\n--- Inventory ---");
            if (inventory.Count == 0)
            {
                Console.WriteLine("(empty)");
                return;
            }
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine($"- {inventory[i]}");
            }
        }

        static void AfterEncounterPrompt()
        {
            Console.WriteLine("\nAfter encounter: [I] Inventory  [H] Use Healing Herb  [C] Continue");
            Console.Write("Press a key: ");
            string choice = (Console.ReadLine() ?? "").Trim().ToLower();

            if (choice == "i")
            {
                ShowInventory();
            }
            else if (choice == "h")
            {
                UseHealingHerb();
            }
            // any other key continues silently
        }

        static void UseHealingHerb()
        {
            int idx = inventory.IndexOf("Healing Herb");
            if (idx >= 0)
            {
                inventory.RemoveAt(idx);
                int before = health;
                health = Math.Min(100, health + 20);
                Console.WriteLine($"+20 HP (Health {before} -> {health}) [Healing Herb consumed]");
            }
            else
            {
                Console.WriteLine("No Healing Herb in inventory.");
            }
        }

        static void FindItemChance(string item, int percent)
        {
            int roll = randomNumGen.Next(1, 101);
            if (roll <= percent)
            {
                inventory.Add(item);
                Console.WriteLine($"You found a {item}!");

                if (item == "Healing Herb")
                {
                    health = Math.Min(100, health + 20);
                    Console.WriteLine("You brew a quick tonic. +20 Health.");
                }
                else if (item == "Steel Dagger")
                {
                    score += 10;
                    Console.WriteLine("Balanced and sharp. +10 Score.");
                }
                else if (item == "Rusty Key")
                {
                    score += 5;
                    Console.WriteLine("It might fit an old lock. +5 Score.");
                }
            }
        }

        static void RandomEncounter()
        {
            // choose between Evil Guard (10) or Evil Knight (20); keep Evil King for boss
            int idx = randomNumGen.Next(0, 2); // 0 or 1
            string monster = encounters[idx];
            int dmg = monsterPower[idx];

            // Odds preview based on score (+ dagger bonus)
            int hitChance = CalculateHitChance(isBoss: false);
            Console.WriteLine($"\nA {monster} appears! Fight (f) or run (r)?");
            Console.WriteLine($"Your current chance to win if you fight: {hitChance}% (based on score and gear).");
            Console.Write("Press f to fight, r to run: ");

            string action = (Console.ReadLine() ?? "").Trim().ToLower();

            switch (action)
            {
                case "f":
                    ResolveFight(monster, dmg, hitChance);
                    break;
                case "r":
                    AttemptRun(dmg);
                    break;
                default:
                    Console.WriteLine("You hesitate and the enemy strikes!");
                    TakeDamage(Math.Max(1, dmg / 2));
                    break;
            }

            // Clear prompt so the player knows what to press post-encounter
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

        static int CalculateHitChance(bool isBoss)
        {
            // Base 50%; score scales it; Steel Dagger helps; boss slightly harder
            int baseChance = 50;

            // Score scaling: every 10 score adds +3% (capped)
            int fromScore = Math.Min(30, (score / 10) * 3);

            // Gear bonus
            int gear = inventory.Contains("Steel Dagger") ? 15 : 0;

            // Boss penalty
            int bossPenalty = isBoss ? 10 : 0;

            int chance = baseChance + fromScore + gear - bossPenalty;

            // clamp 10..95 to avoid extremes
            return Math.Max(10, Math.Min(95, chance));
        }

        static void ResolveFight(string monster, int damage, int hitChance)
        {
            int roll = randomNumGen.Next(1, 101);
            bool win = roll <= hitChance;

            if (win)
            {
                int gain = 15 + randomNumGen.Next(0, 11);
                Console.WriteLine($"You defeat the {monster}! +{gain} Score.");
                score += gain;
            }
            else
            {
                Console.WriteLine($"The {monster} wounds you!");
                TakeDamage(damage);
            }
        }

        static void AttemptRun(int damage)
        {
            int roll = randomNumGen.Next(1, 101);
            bool escape = roll <= 60;

            if (escape)
            {
                Console.WriteLine("You slip away into the shadows.");
            }
            else
            {
                Console.WriteLine("You fail to escape and take a hit!");
                TakeDamage(Math.Max(1, damage / 2));
            }
        }

        static void TakeDamage(int amount)
        {
            health -= amount;
            if (health < 0) health = 0;
            Console.WriteLine($"-{amount} HP (Health now {health})");
        }

        static void BossEncounter()
        {
            // Uses the Evil King + power from your lists
            string boss = encounters[2];
            int bossDmg = monsterPower[2];

            int hitChance = CalculateHitChance(isBoss: true);

            Console.WriteLine($"{boss} rises from the throne and points a spectral blade at you.");
            Console.WriteLine("Fight (f) if you have the Rusty Key to break his chains, or run (r).");
            Console.WriteLine($"If you fight, your current chance to win: {hitChance}%.");
            Console.Write("Press f to fight, r to run: ");

            string action = (Console.ReadLine() ?? "").Trim().ToLower();

            switch (action)
            {
                case "f":
                    if (inventory.Contains("Rusty Key"))
                    {
                        Console.WriteLine("You turn the key in an ancient lock. The chains shatter—the king is vulnerable!");
                        // Slight boost after unlocking chains
                        int adjusted = Math.Min(95, hitChance + 10);
                        ResolveFight(boss, bossDmg + 10, adjusted);
                        if (health > 0)
                        {
                            Console.WriteLine("The spectral crown clatters to the floor. Treasure is yours!");
                            score += 50;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Your attacks pass through the king! Without the key, you are punished.");
                        TakeDamage(30);
                    }
                    break;

                case "r":
                    AttemptRun(20);
                    break;

                default:
                    Console.WriteLine("Paralyzed by fear, you take a glancing blow.");
                    TakeDamage(10);
                    break;
            }

            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
        }

    }

}
