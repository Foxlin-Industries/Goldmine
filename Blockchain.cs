namespace BlockchainMiner;

/// <summary>
/// Represents a simple blockchain with mining capabilities
/// </summary>
public class Blockchain
{
    public List<Block> Chain { get; private set; }
    public int Difficulty { get; set; }

    public Blockchain(int difficulty = 4)
    {
        Difficulty = difficulty;
        Chain = new List<Block>();
        CreateGenesisBlock();
    }

    /// <summary>
    /// Creates the first block in the chain
    /// </summary>
    private void CreateGenesisBlock()
    {
        var genesisBlock = new Block(0, "Genesis Block", "0", Difficulty);
        genesisBlock.Hash = genesisBlock.CalculateHash();
        Chain.Add(genesisBlock);

        Console.WriteLine("Genesis block created:");
        Console.WriteLine(genesisBlock);
        Console.WriteLine();
    }

    /// <summary>
    /// Gets the latest block in the chain
    /// </summary>
    public Block GetLatestBlock()
    {
        return Chain[Chain.Count - 1];
    }

    /// <summary>
    /// Adds a new block to the chain after mining
    /// </summary>
    public void AddBlock(string data, bool showDetailedMining = true)
    {
        Block previousBlock = GetLatestBlock();
        Block newBlock = new Block(
            Chain.Count,
            data,
            previousBlock.Hash,
            Difficulty
        );

        Console.WriteLine($"\n{'═',60}");
        Console.WriteLine($"Adding New Block to Chain");
        Console.WriteLine($"{'═',60}\n");

        MiningCalculator miner = new MiningCalculator(showDetailedMining);
        miner.MineBlock(newBlock);

        Chain.Add(newBlock);

        Console.WriteLine($"\nBlock successfully added to blockchain!");
        Console.WriteLine($"Blockchain length: {Chain.Count} blocks\n");
    }

    /// <summary>
    /// Validates the entire blockchain
    /// </summary>
    public bool ValidateChain()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              BLOCKCHAIN VALIDATION                            ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        for (int i = 1; i < Chain.Count; i++)
        {
            Block currentBlock = Chain[i];
            Block previousBlock = Chain[i - 1];

            Console.WriteLine($"Validating Block #{i}...");

            // Check if current block's hash is valid
            string recalculatedHash = currentBlock.CalculateHash();
            if (currentBlock.Hash != recalculatedHash)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Block hash mismatch!");
                Console.WriteLine($"    Stored:   {currentBlock.Hash}");
                Console.WriteLine($"    Computed: {recalculatedHash}");
                Console.ResetColor();
                return false;
            }

            // Check if previous hash matches
            if (currentBlock.PreviousHash != previousBlock.Hash)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Previous hash mismatch!");
                Console.WriteLine($"    Stored:   {currentBlock.PreviousHash}");
                Console.WriteLine($"    Expected: {previousBlock.Hash}");
                Console.ResetColor();
                return false;
            }

            // Check if hash meets difficulty
            if (!currentBlock.IsHashValid(currentBlock.Hash))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"  ✗ Hash doesn't meet difficulty requirement!");
                Console.WriteLine($"    Required: {currentBlock.Difficulty} leading zeros");
                Console.WriteLine($"    Found:    {HashVisualizer.CountLeadingZeros(currentBlock.Hash)} leading zeros");
                Console.ResetColor();
                return false;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✓ Block #{i} is valid");
            Console.ResetColor();
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n✓ Entire blockchain is valid ({Chain.Count} blocks)");
        Console.ResetColor();
        Console.WriteLine();

        return true;
    }

    /// <summary>
    /// Displays the entire blockchain
    /// </summary>
    public void DisplayChain()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                   BLOCKCHAIN CONTENTS                         ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        foreach (var block in Chain)
        {
            Console.WriteLine(block);
            Console.WriteLine($"{'─',60}\n");
        }

        Console.WriteLine($"Total Blocks: {Chain.Count}");
        Console.WriteLine($"Chain Difficulty: {Difficulty}");
        Console.WriteLine();
    }

    /// <summary>
    /// Shows blockchain statistics
    /// </summary>
    public void ShowStatistics()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 BLOCKCHAIN STATISTICS                         ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.WriteLine($"Total Blocks:       {Chain.Count}");
        Console.WriteLine($"Difficulty Level:   {Difficulty}");

        if (Chain.Count > 1)
        {
            long totalNonces = 0;
            int minLeadingZeros = int.MaxValue;
            int maxLeadingZeros = 0;

            foreach (var block in Chain.Skip(1)) // Skip genesis block
            {
                totalNonces += block.Nonce;
                int zeros = HashVisualizer.CountLeadingZeros(block.Hash);
                minLeadingZeros = Math.Min(minLeadingZeros, zeros);
                maxLeadingZeros = Math.Max(maxLeadingZeros, zeros);
            }

            double avgNonce = (double)totalNonces / (Chain.Count - 1);
            double expectedAttempts = Math.Pow(16, Difficulty) / 2;

            Console.WriteLine($"Average Nonce:      {avgNonce:N0}");
            Console.WriteLine($"Expected Avg:       {expectedAttempts:N0}");
            Console.WriteLine($"Min Leading Zeros:  {minLeadingZeros}");
            Console.WriteLine($"Max Leading Zeros:  {maxLeadingZeros}");
        }

        Console.WriteLine($"\nLatest Block Hash:  {GetLatestBlock().Hash}");
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates what happens when someone tries to tamper with a block
    /// </summary>
    public void DemonstrateTampering()
    {
        if (Chain.Count < 2)
        {
            Console.WriteLine("Need at least 2 blocks to demonstrate tampering.");
            return;
        }

        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              TAMPERING DEMONSTRATION                          ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        // Save original data
        Block targetBlock = Chain[1];
        string originalData = targetBlock.Data;
        string originalHash = targetBlock.Hash;

        Console.WriteLine("Original Block #1:");
        Console.WriteLine($"  Data: {originalData}");
        Console.WriteLine($"  Hash: {originalHash}\n");

        // Tamper with the block
        Console.WriteLine("Tampering with block data...");
        targetBlock.Data = "TAMPERED DATA - Unauthorized transaction!";

        string newHash = targetBlock.CalculateHash();
        Console.WriteLine($"  New Data: {targetBlock.Data}");
        Console.WriteLine($"  New Hash: {newHash}\n");

        // Try to validate
        Console.WriteLine("Attempting to validate tampered blockchain...\n");
        bool isValid = ValidateChain();

        // Restore original data
        targetBlock.Data = originalData;
        targetBlock.Hash = originalHash;

        if (!isValid)
        {
            Console.WriteLine("\nConclusion:");
            Console.WriteLine("═══════════");
            Console.WriteLine("The blockchain detected the tampering! This demonstrates");
            Console.WriteLine("the immutability property of blockchain - any change to a");
            Console.WriteLine("block invalidates its hash and breaks the chain.\n");
        }
    }
}
