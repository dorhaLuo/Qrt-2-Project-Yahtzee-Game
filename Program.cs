/*
 Dorothy Luo
 C# Programming Class, Section A

 This is a digital version of the boardgame YAHTZEE. The player rolls 5 dice to get special combinations and then get points.
 In this game, the player plays against himself; he can see his highest Grand Total at the end of the game.
 */


namespace YahtzeeGame
{
    internal class Program
    {
        
         public static class Globals
        {
            public static int gameCount = 0;
            public static int[] grandTotals = new int[3];
            // public static bool[,] filled = new bool[18, 3];
            // public static double average;
            // public static int rollCount_Within_1Turn;
            public static int diceCount = 5;
            public static int[] diceRoll = new int[diceCount];
            public static Random randomizer = new();

            public static string[,] scoreCard = new string[19, 4]
            {
                {"Category\t|",  "Game 1", "Game 2", "Game 3" }, // Row 0
                // Singles
                {"Ones\t\t|", "", "", "" },  // Row 1
                {"Twos\t\t|", "", "", "" },  // Row 2
                {"Threes\t\t|", "", "", "" },  // Row 3
                {"Fours\t\t|", "", "", "" },  // Row 4
                {"Fives\t\t|", "", "", "" },  // Row 5
                {"Sixes\t\t|", "", "", "" },  // Row 6
                {"Subtotal\t|", "", "", "" },  // Row 7
                {"Bonus\t\t|",  "", "", "" },  // Row 8
                // Specials
                {"3 of a kind\t|", "", "", "" },  // Row 9
                {"4 of a kind\t|", "", "", "" },  // Row 10
                {"Full House\t|", "", "", "" },  // Row 11
                {"Small Straight\t|", "", "", "" },  // Row 12
                {"Large Straight\t|", "", "", "" },  // Row 13
                {"Chance\t\t|", "", "", "" },  // Row 14
                {"YAHTZEE\t\t|", "", "", "" },  // Row 15
                // Totals
                {"Single Total\t|", "", "", "" },  // Row 16
                {"Special Total\t|", "", "", "" },  // Row 17
                {"Grand Total\t|", "", "", "" },  // Row 18
                
            }; // This array is adapted from Mr.M's code
        }
        
         
        


        static void Main()
        {
        StartGame:

            Console.ForegroundColor = ConsoleColor.Yellow;
            Globals.gameCount++;

            bool[,] filled = new bool[18, 3]; // This can actually be replaced by a single-column array
            // All score-boxes are intialized to being OPEN(not filled)
            for (int i = 0; i < 18; i++)
            {
                filled[i, Globals.gameCount - 1] = false; 
            }


            Console.WriteLine("<This is you {0} game>", Globals.gameCount);
            Console.Write("Enter your user name: \t");
            string user = Console.ReadLine();
            Console.WriteLine("Hello " + user + "! Are you ready? Here we go!\n");

            for (int i = 0; i < 13; i++)
                ATurn();


            // 13 turns later.......

            Console.WriteLine("\nCongratulations {0}, you've arrived at the end of the game.", user);

            if (Globals.gameCount < 3)
            {
                Console.WriteLine("\nThat was fun! Let's play it again :D\n\n\n");
                goto StartGame;
            }
            else
            {
                Console.WriteLine("\nHow did you like that {0}? \n", user);
                Console.WriteLine("You've played this game for {0} time, and your grand totals are: ", Globals.gameCount);
                for(int i = 0; i < Globals.gameCount; i++)
                {
                    Console.WriteLine("game #{0}: {1}", i+1, Globals.grandTotals[i]);
                }
                Console.WriteLine(user + ", your highest score is {0}, your lowest score is {1}, and you average score is {2}",
                    TotalSummary()[0], TotalSummary()[1], TotalSummary()[2]);


                Console.WriteLine("\nI hope you enjoyed this game, {0}, see you later. Bye!\n", user);
            } 




            /* Methods and Functions start from here!*/
            
            // A method that uses methods and functions to opperate a turn of the game
            void ATurn()
            {
                Globals.diceRoll = Roll();   // Roll the dice...
                OutputDice(1);              // Output the dice...
                KeepDice(2);               // "Want to keep some dice?"
                KeepDice(3);              // "Want to keep some dice?"
                Menu();                  // Choose a score...
                outputScores();         // Show the scores
            }



            // The rolling the dice
            int[] Roll()
            {
                // REMINDER: public static Random randomizer = new(); 

                int[] dice = new int[5];

                for (int j = 0; j < 5; j++)
                {
                    dice[j] = Globals.randomizer.Next(1, 7);
                }

                return dice;
            }// End of Roll function


            // Printing the dice
            void OutputDice(int rollCount_Within_1Turn)
            {
                Console.WriteLine("\nRoll #{0}", rollCount_Within_1Turn);
                if (rollCount_Within_1Turn == 3)
                {
                    Console.WriteLine(user + ", this is your last roll, the Final Values of the Dice are:");
                }
                Console.WriteLine();
                for (int i = 0; i < Globals.diceCount; i++)
                {
                    Console.WriteLine("dice #{0}:\t{1}", i+1, Globals.diceRoll[i]);
                }
                Console.WriteLine();
            }


            /*
            // Version 2.0
            // Ask user which dices to keep
            int[] KeepDice2(int rollCount_Within_1Turn)
            {
                // which dice do you want to KEEP
                Console.WriteLine("\n{0}, do you want to any KEEP dice? Please enter y(yes) or n(no) for all the dice. " +
                    "\n(Please separate with commas, and if you don't give a desired answer, I'll reroll all dice)", user);

                string[] keepOrNot = new string[5];
                keepOrNot = Console.ReadLine().Split(",");

                for (int k = 0; k < Globals.diceRoll.Length; k++)
                {
                    try
                    {
                        if (char.ToLower(keepOrNot[k][0]) == 'y')
                            continue;
                        else
                            Globals.diceRoll[k] = Globals.randomizer.Next(1, 7);
                    }
                    catch (Exception)
                    {
                        Globals.diceRoll[k] = Globals.randomizer.Next(1, 7);
                    }
                }

                OutputDice(rollCount_Within_1Turn);
                return Globals.diceRoll;
            } // End of KeepDice function 
            */


            // Version 3.0
            // Ask user which dices to keep
            int[] KeepDice(int rollCount_Within_1Turn)
            {
                // which dice do you want to KEEP
                Console.WriteLine("\n{0}, which dice do you want to KEEP? Please enter the dice# for all the dice. " +
                    "\n(Please enter 5 numbers separated with commas, and if you don't give a desired answer, I'll reroll all dice)", user);

                string[] keepOrNot = {"0","0","0","0","0"};
                keepOrNot = Console.ReadLine().Split(",");
                // Convert the numbers to int
                int[] diceToKeep = {0,0,0,0,0};
                int No_dice = 0;  // No means No. or #
                bool[] keep = new bool[5]; 

                foreach(string number in keepOrNot)
                {
                    try
                    {
                        diceToKeep[No_dice] = Convert.ToInt32(keepOrNot[No_dice]);
                        No_dice++;
                    }
                    catch (Exception)
                    {
                        continue;
                    }
                    
                }

                for (int m = 0; m < Globals.diceRoll.Length; m++) // thirft through the user input and try to match them with the dice
                {
                    for (int n = 1; n <= 5; n++)  // n represents the dice#
                    {
                        if (diceToKeep[m] == n)  // if the input matches a dice# (1 or 2 or 3 or 4 or 5)
                        { 
                            keep[n-1] = true;   // We cannot use keep[m] because m is the position (顺序排位) of the input, not the dice#
                            break;
                        }
                    }
                }

                for (int o = 0; o < Globals.diceRoll.Length; o++)
                {
                    if (keep[o] == false) // If the 
                        Globals.diceRoll[o] = Globals.randomizer.Next(1, 7);
                }

                OutputDice(rollCount_Within_1Turn);
                return Globals.diceRoll;
            } // End of KeepDice function





            // Use a Menu/switch to ask for which function

            string[,] Menu()
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                int gameCount = Globals.gameCount - 1; // The gameCount here is going to be used a the column value for filled(declared below)

                bool showMenu = true;
                string choice;
                int choiceIndex;

                string[,] state = new string[18, 3];

                // This shows the user if a choice is open
                for (int i = 0; i < 18; i++)
                {
                    state[i, gameCount] = "\t<Open>";
                }

                for (int i = 0; i < 18; i++)
                {
                    if (filled[i, gameCount] == true)
                    {
                        state[i, gameCount] = "\t<Unavailable>";
                    }
                }

                
                

                // Check for Yahtzee Bonus
                YahtzeeBonus(filled[12, gameCount]);

                while (showMenu)
                {
                    Console.WriteLine("\nScore Options: \n");

                    Console.WriteLine(" 1. Sum of the Ones {0}", state[0, gameCount]);
                    Console.WriteLine(" 2. Sum of the Twos {0}", state[1, gameCount]);
                    Console.WriteLine(" 3. Sum of the Threes {0}", state[2, gameCount]);
                    Console.WriteLine(" 4. Sum of the Fours {0}", state[3, gameCount]);
                    Console.WriteLine(" 5. Sum of the Fives {0}", state[4, gameCount]);
                    Console.WriteLine(" 6. Sum of the Sixes {0}", state[5, gameCount]);
                    Console.WriteLine(" 7. 3 of a kind {0}", state[6, gameCount]);
                    Console.WriteLine(" 8. 4 of a kind {0}", state[7, gameCount]);
                    Console.WriteLine(" 9. Full House \t{0}", state[8, gameCount]);
                    Console.WriteLine(" 10. Small Straight {0}", state[9, gameCount]);
                    Console.WriteLine(" 11. Large Straight {0}", state[10, gameCount]);
                    Console.WriteLine(" 12. Chance  \t{0}", state[11, gameCount]);
                    Console.WriteLine(" 13. YAHTZEE \t{0}", state[12, gameCount]);
                    Console.WriteLine(" * When you get a 2nd yahtzee,{0}, you can choose any score-box " +
                        "\nand you'll automatically receive an extra 100 points", user);

                    Console.Write("\nSO, what is your choice {0}:   ", user);
                    choice = Console.ReadLine();


                    // This will catch an entry that is NOT a number
                    try
                    {
                        choiceIndex = Convert.ToInt32(choice);
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("\n Try again, {0}, please enter a NUMBER to match the menu of choices.\n",user);
                        continue;
                    }

                    // When all the required blanks have been filled, choiceIndex gets assigned a value instead of getting the value from the user
                    Totals_Express:

                    switch (choiceIndex)
                    {
                        // Sum-of-dice Section (choices 1-6)
                        case 1:
                            // filled[0] is the first value of a bool array. It's initialized to be false for when the score-box is vacant
                            if (filled[0, gameCount]) // If there's already a score, this will make the player choose again
                            {
                                Console.WriteLine("Sorry " + user +":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Sum_of1s();
                            filled[0, gameCount] = true;

                            if (SumAllFilled())
                            {
                                choiceIndex = 14;     // 14 is the subtotal of all the sum-of-dice
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 2:
                            if (filled[1, gameCount])
                            {
                                Console.WriteLine("Sorry " + user +":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Sum_of2s();
                            filled[1, gameCount] = true;

                            if (SumAllFilled())
                            {
                                choiceIndex = 14;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 3:
                            if (filled[2, gameCount])
                            {
                                Console.WriteLine("Sorry " + user +":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Sum_of3s();
                            filled[2, gameCount] = true;

                            if (SumAllFilled())
                            {
                                choiceIndex = 14;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 4:
                            if (filled[3, gameCount])
                            {
                                Console.WriteLine("Sorry " + user +":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Sum_of4s();
                            filled[3, gameCount] = true;

                            if (SumAllFilled())
                            {
                                choiceIndex = 14;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 5:
                            if (filled[4, gameCount])
                            {
                                Console.WriteLine("Sorry " + user +":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Sum_of5s();
                            filled[4, gameCount] = true;

                            if (SumAllFilled())
                            {
                                choiceIndex = 14;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 6:
                            if (filled[5, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Sum_of6s();
                            filled[5, gameCount] = true;

                            if (SumAllFilled())
                            {
                                choiceIndex = 14;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;


                        // Special-Combination Section
                        case 7:
                            if (filled[6, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            _3ofaKind();
                            filled[6, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;      // 17 is the subtotal of all the special-combination scores
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 8:
                            if (filled[7, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            _4ofaKind();
                            filled[7, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 9:
                            if (filled[8, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            FullHouse();
                            filled[8, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 10:
                            if (filled[9, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            SmallStraight();
                            filled[9, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 11:
                            if (filled[10, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            LargeStraight();
                            filled[10, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 12:
                            if (filled[11, gameCount])
                            {
                                Console.WriteLine("Sorry " + user + ":( This score-box has already been filled, please choose another");
                                break;
                            }
                            Chance();
                            filled[11, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        case 13:
                            Yahtzee();
                            filled[12, gameCount] = true;

                            if (SpecialsAllFilled())
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;
                            

                        // Here starts the total scores
                        case 14: // Calculate the subtotal of the 1st section
                            if (SumAllFilled())
                            {
                                AddToScoreCard(7, Subtotal(gameCount));
                                filled[13, gameCount] = true;
                                choiceIndex = 15; // Goes to case15 to check for bonus
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;
                        case 15: // Add a bonus if qualified
                            if (filled[13, gameCount])
                            {
                                if (Subtotal(gameCount) >= 63)
                                    AddToScoreCard(8, 35);
                                else
                                    AddToScoreCard(8, 0);
                                filled[14, gameCount] = true;
                                choiceIndex = 16;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        // Single totals(at the bottom of the score card)
                        case 16:
                            if (filled[13,gameCount]) // This refers to case14, or the subtotals
                            {
                                // Add the Subtotal and Bonus together, then put them into the scoreCard
                                AddToScoreCard(16, Subtotal(gameCount)+ Convert.ToInt32(Globals.scoreCard[8,gameCount+1]));
                                filled[15, gameCount] = true;
                            }
                            if (filled[16, gameCount]) // Refers to case17, or the SpecialTotals
                            {
                                choiceIndex = 18;
                                goto Totals_Express;
                            }
                            else
                            {
                                choiceIndex = 17;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        // Special Totals
                        case 17:
                            if (SpecialsAllFilled()) 
                            {
                                AddToScoreCard(17, SpecialTotals(gameCount));
                                filled[16, gameCount] = true;
                            }
                            if (filled[15, gameCount]) // Refers to case16, or the SingleTotals
                            {
                                choiceIndex = 18;
                                goto Totals_Express;
                            }
                            showMenu = false;
                            break;

                        // Grand Total
                        case 18:
                            if (filled[15, gameCount] && filled[16, gameCount]) // Refers to the SingleTotals and the SpecialTotals
                            {
                                // Add the SpecialTotals and the SingleTotals(subtotal + bonus)
                                AddToScoreCard(18, GrandTotal(gameCount));
                                filled[17, gameCount] = true;
                                Globals.grandTotals[gameCount] = GrandTotal(gameCount);
                            }
                            showMenu = false;
                            break;
                        
                        default:
                            Console.WriteLine("\n {0}, please enter a number from 1 to 13 to match the score choices.\n", user);
                            break;

                    } // End of switch/menu



                }    // End of while loop


                /* Qualification functions */

                // Check for the qualification of Single-Total
                bool SumAllFilled()
                {
                    bool sumFilled = false;
                    if (filled[0, gameCount] && filled[1, gameCount] && filled[2, gameCount]
                                && filled[3, gameCount] && filled[4, gameCount] && filled[5, gameCount])
                    {
                        sumFilled = true;
                    }
                    return sumFilled;
                }


                // Check for the qualification of Special-Total
                bool SpecialsAllFilled()
                {
                    bool specialsFilled = false;
                    if (filled[6, gameCount] && filled[7, gameCount] && filled[8, gameCount]
                        && filled[9, gameCount] && filled[10, gameCount] && filled[11, gameCount] && filled[12, gameCount])
                    {
                        specialsFilled = true;
                    }
                    return specialsFilled;
                }


                Console.ForegroundColor = ConsoleColor.Yellow;
                return Globals.scoreCard;
            } //End of Menu function


            



            /* ScoreCard Functions  */


            // Sum-of-dice Section (choices 1-6)

            string[,] Sum_of1s()
            {
                int sum = 0;

                for(int i = 0; i < Globals.diceCount; i++) // This looks through the dice
                {
                    if(Globals.diceRoll[i] == 1) // Check for 1s
                        sum+=1; // Add a 1
                }
                Console.WriteLine("\nThe sum of the 1s has been calculated.");  // Notify the player

                // If none of the dice are 1s, the score will be 0
                Globals.scoreCard[1, Globals.gameCount] = sum.ToString(); // Add the sum to the score-card

                return Globals.scoreCard; // Return the score-card with a new value

                // The next several functions are basically the same
            }

            string[,] Sum_of2s()
            {
                int sum = 0;

                for (int i = 0; i < Globals.diceCount; i++)
                {
                    if (Globals.diceRoll[i] == 2)
                        sum += 2;
                }
                Console.WriteLine("\nThe sum of the 2s has been calculated.");

                Globals.scoreCard[2, Globals.gameCount] = sum.ToString();

                return Globals.scoreCard;
            }

            string[,] Sum_of3s()
            {
                int sum = 0;

                for (int i = 0; i < Globals.diceCount; i++)
                {
                    if (Globals.diceRoll[i] == 3)
                        sum += 3;
                }
                Console.WriteLine("\nThe sum of the 3s has been calculated.");

                Globals.scoreCard[3, Globals.gameCount] = sum.ToString();

                return Globals.scoreCard;
            }

            string[,] Sum_of4s()
            {
                int sum = 0;

                for (int i = 0; i < Globals.diceCount; i++)
                {
                    if (Globals.diceRoll[i] == 4)
                        sum += 4;
                }
                Console.WriteLine("\nThe sum of the 4s has been calculated.");

                Globals.scoreCard[4, Globals.gameCount] = sum.ToString();

                return Globals.scoreCard;
            }

            string[,] Sum_of5s()
            {
                int sum = 0;

                for (int i = 0; i < Globals.diceCount; i++)
                {
                    if (Globals.diceRoll[i] == 5)
                        sum += 5;
                }
                Console.WriteLine("\nThe sum of the 5s has been calculated.");

                Globals.scoreCard[5, Globals.gameCount] = sum.ToString();

                return Globals.scoreCard;
            }

            string[,] Sum_of6s()
            {
                int sum = 0;

                for (int i = 0; i < Globals.diceCount; i++)
                {
                    if (Globals.diceRoll[i] == 6)
                        sum += 6;
                }
                Console.WriteLine("\nThe sum of the 6s has been calculated.");

                Globals.scoreCard[6, Globals.gameCount] = sum.ToString();

                return Globals.scoreCard;
            }


            // Special-Combination Section

            string[,] _3ofaKind()
            {
                List<int> sortDice = new List<int>();
                foreach (int num in Globals.diceRoll) // populate the List with the dice
                    sortDice.Add(num);
                sortDice.Sort();

                // Now that the dice values are in order, I can check if the adjacent ones are =
                // btw, my dad helped me come up with this idea

                int equalNum = 0;
                for (int i = 1; i < sortDice.Count; i++)  // Starts checking with the 2nd value, so i=1
                {
                    if (sortDice[i - 1] == sortDice[i]) // If there are reapeated values...
                        equalNum++;
                    if (i == 4 && equalNum >= 2) // This is needed b/c I started checking with the 2nd value
                        equalNum += 1;
                }

                int sum = 0;
                if(equalNum >= 3)
                {
                    foreach (int num in Globals.diceRoll) 
                        sum += num; // Adds all the dice values
                }
                // else is not needed here because if the dice don't qualify, score = 0, and sum is already 0

                Globals.scoreCard[9, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
                // The following functions have a similar structure 
            }

            string[,] _4ofaKind()
            {
                List<int> sortDice = new List<int>();
                foreach (int num in Globals.diceRoll)
                {
                    sortDice.Add(num);
                }
                sortDice.Sort();

                int equalNum = 0;
                for (int i = 1; i < sortDice.Count; i++)  // Starts checking with the 2nd value, so i=1
                {
                    if (sortDice[i - 1] == sortDice[i]) // If there are reapeated values...
                        equalNum++;
                    if (i == 4 && equalNum >= 3) // This is needed b/c I started checking with the 2nd value
                        equalNum += 1;
                }

                int sum = 0;
                if (equalNum >= 4)
                {
                    foreach (int num in Globals.diceRoll)
                        sum += num;
                }

                Globals.scoreCard[10, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
            }

            string[,] FullHouse()
            {
                bool qualify = false;
                List<int> sortDice = new List<int>();
                foreach (int num in Globals.diceRoll)
                {
                    sortDice.Add(num);
                }
                sortDice.Sort();

                // Scenario 1       1st 2 =    /\   last 3 are =
                if (sortDice[0] == sortDice[1] && sortDice[2] == sortDice[3] && sortDice[3] == sortDice[4])
                    qualify = true;

                // Scenario 2                       1st 3 are =              /\  last 2 are =
                if (sortDice[0] == sortDice[1] && sortDice[1] == sortDice[2] && sortDice[3] == sortDice[4])
                    qualify = true;

                int sum = 0;
                if (qualify) // THhe score for a FullHouse is always 25
                    sum = 25;

                Globals.scoreCard[11, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
            }

            string[,] SmallStraight() 
            {
                // Sort the dice values in ascending order
                List<int> sortDice = new List<int>();
                foreach (int num in Globals.diceRoll)
                {
                    sortDice.Add(num);
                }
                sortDice.Sort();


                // Looks through the organized sortDice and remove any repeated values
                int unwantedDice;
                int straightLength = 0; // Represents the # of values that line up to form a straight

                for (int i = 1; i < sortDice.Count; i++)// Starts checking with the 2nd value, so i=1
                {
                    if (sortDice[i-1] == sortDice[i]) 
                    {
                        unwantedDice = sortDice[i];  // I don't want to get rid of the value, b/c it might confuse me later
                        sortDice.Remove(i); // remove the repeated value
                        sortDice.Add(unwantedDice); // then put it back at the end, to ensure sortDice has 5 values
                    }

                    if (sortDice[i - 1] + 1 == sortDice[i]) 
                        straightLength += 1;
                    if (i == 4 && straightLength >= 3) // This is needed b/c I started checking with the 2nd value
                        straightLength += 1;
                }


                int sum = 0;
                if (straightLength >= 4) // The score for a SmallStraight is always 30
                    sum = 30;

                Globals.scoreCard[12, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
            }

            string[,] LargeStraight()
            {
                // Sort the dice values in ascending order
                List<int> sortDice = new List<int>();
                foreach (int num in Globals.diceRoll)
                {
                    sortDice.Add(num);
                }
                sortDice.Sort();


                int straightLength = 0; // This represents the # of values that line up to form a straight
                for (int i = 1; i < sortDice.Count; i++)  // Starts checking with the 2nd value, so i=1
                {
                    if (sortDice[i - 1] == sortDice[i]) // If there are reapeated values, loop ends and straightLength < 5
                        break;
                    else
                    {
                        if (sortDice[i - 1] + 1 == sortDice[i]) // Starts checking with the 2nd value
                            straightLength += 1;
                        if(i == 4 && straightLength >= 4) // This is needed b/c I started checking with the 2nd value
                            straightLength += 1; 
                    }
                }

                int sum = 0;
                if (straightLength == 5) // The score for a LargeStraight is always 40
                    sum = 40;

                Globals.scoreCard[13, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
            }

            string[,] Chance()
            {
                int sum = 0;

                foreach (int num in Globals.diceRoll)
                {
                    sum += num;
                }

                Globals.scoreCard[14, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
            }


            // Yahtzee Section

            // Checks if the dice qualify for yahtzee
            int YahtzeeQualify() 
            {
                List<int> sortDice = new List<int>();
                foreach (int num in Globals.diceRoll)
                {
                    sortDice.Add(num);
                }
                sortDice.Sort();

                int equalNum = 0;
                for (int i = 1; i < sortDice.Count; i++)  // Starts checking with the 2nd value, so i=1
                {
                    if (sortDice[i - 1] == sortDice[i]) // If there are reapeated values...
                        equalNum++;
                    if (i == 4 && equalNum >= 4) // This is needed b/c I started checking with the 2nd value
                        equalNum += 1;
                }
                return equalNum;
            }
            // Yahtzee-score function
            string[,] Yahtzee()
            {
                int sum = 0;
                if (YahtzeeQualify() == 5) // The score for a Yahtzee is always 50
                    sum = 50;

                Globals.scoreCard[15, Globals.gameCount] = sum.ToString();
                return Globals.scoreCard;
            }
            // Yahtzee-score function
            string[,] YahtzeeBonus(bool filled)
            {
                int sum = 0;
                if (YahtzeeQualify() == 5) // Checks if the dice qualify for yahtzee
                {
                    if (filled)
                    {
                        sum = Convert.ToInt32( Globals.scoreCard[15, Globals.gameCount]);
                        sum += 100;
                        Globals.scoreCard[15, Globals.gameCount] = sum.ToString();
                        // If the Yahtzee score-box is empty right now, nothing is going to be added
                    }
                }
                    return Globals.scoreCard;
            }


            // Totals Section
            int Subtotal(int gameCount)
            {
                int sum = 0;
                for (int i = 1; i <= 6; i++) // The sum scores starts from index 1 of Globals.scoreCard
                {
                    sum += Convert.ToInt32(Globals.scoreCard[i, gameCount + 1]);
                }
                return sum;
            } // Subtotal of the Singles

            
            int SpecialTotals(int gameCount)
            {
                int sum = 0;
                for (int i = 9; i <= 15; i++)
                {
                    sum += Convert.ToInt32(Globals.scoreCard[i, gameCount + 1]);
                }
                return sum;
            } // Total of the special combinations

            int GrandTotal(int gameCount)
            {
                int total = 0;
                // Add the SpecialTotals and the SingleTotals(subtotal + bonus)
                total = SpecialTotals(gameCount) + Subtotal(gameCount) + Convert.ToInt32(Globals.scoreCard[8, gameCount + 1]);
                return total;
            }


            // Add to the Score Card
            string[,] AddToScoreCard(int rowCount, int score)
            {
                Globals.scoreCard[rowCount, Globals.gameCount] = score.ToString();
                return Globals.scoreCard;
            }


            // Output the Score Card
            void outputScores() // This is adapted from Mr.M's code
            {
                Console.WriteLine("\nCurrent Score Card");
                Console.WriteLine("\n--------------------------------------------------");

                for (int r = 0; r < 19; r++)  // r for row
                {
                    for (int c = 0; c < 4; c++) // c for column
                    {
                        Console.Write("{0}\t", Globals.scoreCard[r, c]);
                    }

                    if (r == 0 || r == 6 || r == 7 || r == 8 || r == 15 || r == 16 || r == 17 || r == 18)
                    {
                        Console.Write("\n--------------------------------------------------");
                    }
                    Console.WriteLine();
                }
            } // End of outputScores Method 

            // Total summary, used after the game has been played 3 times
            double[] TotalSummary()
            {
                int totals = 0;
                double averageScore;
                double[] summary = new double[3];

                List<int> sortTotals = new List<int>();

                foreach (int score1 in Globals.grandTotals) // populate the List with the scores
                    sortTotals.Add(score1);
                sortTotals.Sort(); // sort the scores


                foreach(int score2 in Globals.grandTotals)
                {
                    totals += score2;
                }

                averageScore = (totals / sortTotals.Count);

                summary[0] = sortTotals[sortTotals.Count - 1]; // This is the highest score
                summary[1] = sortTotals[0]; // This is the lowest score
                summary[2] = Math.Round(averageScore, 2); // This is the average score to 2 decimal points


                return summary;
            } 


            Console.ReadKey();
        } // End of Main
    }
} // end of namespace