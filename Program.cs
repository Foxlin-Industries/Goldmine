using System;

namespace BlockchainMiner;

class Program
{
    private static Blockchain? blockchain;
    private static MiningCalculator calculator = new MiningCalculator();

    static void Main(string[] args)
    {
        Console.Clear();
        ShowWelcomeBanner();

        bool running = true;
        while (running)
        {
            ShowMenu();
            string? choice = Console.ReadLine();

            try
            {
                switch (choice?.Trim())
                {
                    case "1":
                        DemonstrateHashCalculation();
                        break;
                    case "2":
                        MineSingleBlock();
                        break;
                    case "3":
                        CreateBlockchain();
                        break;
                    case "4":
                        AddBlockToChain();
                        break;
                    case "5":
                        DisplayBlockchain();
                        break;
                    case "6":
                        ValidateBlockchain();
                        break;
                    case "7":
                        ShowDifficultyAnalysis();
                        break;
                    case "8":
                        DemonstrateTampering();
                        break;
                    case "9":
                        ShowBlockchainStatistics();
                        break;
                    case "10":
                        CompareDifficulties();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("\nThank you for using Blockchain Mining Calculator!");
                        break;
                    default:
                        Console.WriteLine("\nInvalid option. Please try again.");
                        break;
                }

                if (running && choice != "0")
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void ShowWelcomeBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                                                               ║");
        Console.WriteLine("║         BLOCKCHAIN MINING CALCULATOR                          ║");
        Console.WriteLine("║         Educational Proof-of-Work Demonstration               ║");
        Console.WriteLine("║                                                               ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("This application demonstrates the mathematical foundations of");
        Console.WriteLine("blockchain mining using SHA-256 proof-of-work algorithm.");
        Console.WriteLine();
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                        MAIN MENU                              ║");
        Console.WriteLine("╠═══════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  1. Demonstrate Hash Calculation (SHA-256 walkthrough)        ║");
        Console.WriteLine("║  2. Mine a Single Block                                       ║");
        Console.WriteLine("║  3. Create New Blockchain                                     ║");
        Console.WriteLine("║  4. Add Block to Chain                                        ║");
        Console.WriteLine("║  5. Display Blockchain                                        ║");
        Console.WriteLine("║  6. Validate Blockchain                                       ║");
        Console.WriteLine("║  7. Show Difficulty Analysis                                  ║");
        Console.WriteLine("║  8. Demonstrate Tampering Detection                           ║");
        Console.WriteLine("║  9. Show Blockchain Statistics                                ║");
        Console.WriteLine("║ 10. Compare Different Difficulties                            ║");
        Console.WriteLine("║  0. Exit                                                      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝");
        Console.Write("\nEnter your choice: ");
    }

    static void DemonstrateHashCalculation()
    {
        Console.Clear();
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║            SHA-256 HASH CALCULATION DEMO                      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.Write("Enter text to hash (or press Enter for default): ");
        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            input = "Hello, Blockchain!";
            Console.WriteLine($"Using default: {input}");
        }

        calculator.DemonstrateHashCalculation(input);

        // Show a few variations
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║          DEMONSTRATING AVALANCHE EFFECT                      ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.WriteLine("SHA-256 has the 'avalanche effect' - tiny input changes");
        Console.WriteLine("drastically change the output.\n");

        string hash1 = Block.CalculateSHA256(input);
        string input2 = input + " ";
        string hash2 = Block.CalculateSHA256(input2);

        Console.WriteLine($"Input 1: \"{input}\"");
        Console.WriteLine($"Hash 1:  {hash1}\n");

        Console.WriteLine($"Input 2: \"{input2}\" (added one space)");
        Console.WriteLine($"Hash 2:  {hash2}\n");

        int differentChars = 0;
        for (int i = 0; i < hash1.Length; i++)
        {
            if (hash1[i] != hash2[i]) differentChars++;
        }

        Console.WriteLine($"Characters changed: {differentChars} out of 64 ({(differentChars/64.0)*100:F1}%)");
    }

    static void MineSingleBlock()
    {
        Console.Clear();
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 MINE A SINGLE BLOCK                           ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.Write("Enter block data (e.g., 'Transfer 10 BTC to Alice'): ");
        string? data = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(data))
        {
            data = "Sample transaction data";
        }

        Console.Write("Enter difficulty level (1-6, default 4): ");
        string? diffInput = Console.ReadLine();
        int difficulty = 4;
        if (!string.IsNullOrWhiteSpace(diffInput) && int.TryParse(diffInput, out int parsed))
        {
            difficulty = Math.Clamp(parsed, 1, 6);
        }

        Console.Write("Show detailed steps for first 3 attempts? (y/n, default y): ");
        bool showDetails = Console.ReadLine()?.Trim().ToLower() != "n";

        Block block = new Block(1, data, "0000000000000000000000000000000000000000000000000000000000000000", difficulty);

        MiningCalculator miner = new MiningCalculator(showDetails);
        miner.MineBlock(block);

        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    FINAL BLOCK                                ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");
        Console.WriteLine(block);
    }

    static void CreateBlockchain()
    {
        Console.Clear();
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 CREATE NEW BLOCKCHAIN                         ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.Write("Enter difficulty level (1-6, default 4): ");
        string? diffInput = Console.ReadLine();
        int difficulty = 4;
        if (!string.IsNullOrWhiteSpace(diffInput) && int.TryParse(diffInput, out int parsed))
        {
            difficulty = Math.Clamp(parsed, 1, 6);
        }

        Console.WriteLine($"\nCreating blockchain with difficulty {difficulty}...\n");
        blockchain = new Blockchain(difficulty);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("✓ Blockchain created successfully!");
        Console.ResetColor();
    }

    static void AddBlockToChain()
    {
        if (blockchain == null)
        {
            Console.WriteLine("\nNo blockchain exists. Please create one first (Option 3).");
            return;
        }

        Console.Clear();
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                   ADD BLOCK TO CHAIN                          ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.Write("Enter block data: ");
        string? data = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(data))
        {
            data = $"Block {blockchain.Chain.Count} transaction data";
        }

        blockchain.AddBlock(data);
    }

    static void DisplayBlockchain()
    {
        if (blockchain == null)
        {
            Console.WriteLine("\nNo blockchain exists. Please create one first (Option 3).");
            return;
        }

        Console.Clear();
        blockchain.DisplayChain();
    }

    static void ValidateBlockchain()
    {
        if (blockchain == null)
        {
            Console.WriteLine("\nNo blockchain exists. Please create one first (Option 3).");
            return;
        }

        Console.Clear();
        blockchain.ValidateChain();
    }

    static void ShowDifficultyAnalysis()
    {
        Console.Clear();
        calculator.ShowDifficultyAnalysis(1, 8);

        Console.WriteLine("\nKey Insights:");
        Console.WriteLine("═════════════");
        Console.WriteLine("• Each difficulty level increases mining time by ~16x");
        Console.WriteLine("• Bitcoin currently uses difficulty equivalent to ~19 leading zeros");
        Console.WriteLine("• Higher difficulty = more secure network");
        Console.WriteLine("• Difficulty adjusts based on network hash rate");
    }

    static void DemonstrateTampering()
    {
        if (blockchain == null)
        {
            Console.WriteLine("\nNo blockchain exists. Please create one first (Option 3).");
            return;
        }

        Console.Clear();
        blockchain.DemonstrateTampering();
    }

    static void ShowBlockchainStatistics()
    {
        if (blockchain == null)
        {
            Console.WriteLine("\nNo blockchain exists. Please create one first (Option 3).");
            return;
        }

        Console.Clear();
        blockchain.ShowStatistics();
    }

    static void CompareDifficulties()
    {
        Console.Clear();
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║            DIFFICULTY COMPARISON EXPERIMENT                   ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.WriteLine("This will mine the same block at different difficulty levels");
        Console.WriteLine("to demonstrate how difficulty affects mining time.\n");

        Console.Write("Enter block data: ");
        string? data = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(data))
        {
            data = "Test block for difficulty comparison";
        }

        Console.Write("Start difficulty (1-5): ");
        int startDiff = int.TryParse(Console.ReadLine(), out int sd) ? Math.Clamp(sd, 1, 5) : 1;

        Console.Write("End difficulty (2-6): ");
        int endDiff = int.TryParse(Console.ReadLine(), out int ed) ? Math.Clamp(ed, 2, 6) : 3;

        if (endDiff <= startDiff) endDiff = startDiff + 1;

        string previousHash = "0000000000000000000000000000000000000000000000000000000000000000";

        Console.WriteLine("\nStarting comparison...\n");

        for (int diff = startDiff; diff <= endDiff; diff++)
        {
            Console.WriteLine($"\n{'═',60}");
            Console.WriteLine($"Testing Difficulty Level: {diff}");
            Console.WriteLine($"{'═',60}");

            Block block = new Block(diff, data, previousHash, diff);
            MiningCalculator miner = new MiningCalculator(false, 5000);

            var startTime = DateTime.UtcNow;
            miner.MineBlock(block, false);
            var elapsed = DateTime.UtcNow - startTime;

            Console.WriteLine($"\nDifficulty {diff} completed in {elapsed.TotalSeconds:F2} seconds");
            Console.WriteLine($"Nonce found: {block.Nonce:N0}");
            Console.WriteLine($"Hash: {block.Hash}");
        }

        Console.WriteLine("\n\nComparison complete!");
    }
}
