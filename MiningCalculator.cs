using System.Diagnostics;

namespace BlockchainMiner;

/// <summary>
/// Handles proof-of-work mining calculations with detailed step-by-step output
/// </summary>
public class MiningCalculator
{
    private bool _showDetailedSteps;
    private int _updateInterval;

    public MiningCalculator(bool showDetailedSteps = true, int updateInterval = 1000)
    {
        _showDetailedSteps = showDetailedSteps;
        _updateInterval = updateInterval;
    }

    /// <summary>
    /// Mines a block using proof-of-work algorithm with detailed mathematical walkthrough
    /// </summary>
    public void MineBlock(Block block, bool showEveryHash = false)
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║               PROOF-OF-WORK MINING PROCESS                    ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.WriteLine("MINING ALGORITHM: Proof of Work (PoW)");
        Console.WriteLine("════════════════════════════════════\n");

        Console.WriteLine("Objective:");
        Console.WriteLine($"  Find a nonce value such that:");
        Console.WriteLine($"  SHA-256(block_header + nonce) starts with {block.Difficulty} zeros\n");

        Console.WriteLine("Block Header Components:");
        Console.WriteLine($"  - Index:         {block.Index}");
        Console.WriteLine($"  - Timestamp:     {block.Timestamp:yyyy-MM-dd HH:mm:ss.fff}");
        Console.WriteLine($"  - Data:          {block.Data}");
        Console.WriteLine($"  - Previous Hash: {block.PreviousHash}");
        Console.WriteLine($"  - Nonce:         (to be calculated)\n");

        Console.WriteLine("Difficulty Target:");
        Console.WriteLine($"  Level: {block.Difficulty}");
        Console.WriteLine($"  Required: Hash must start with '{block.GetDifficultyTarget()}'");
        Console.WriteLine($"  Probability per attempt: 1 in {Math.Pow(16, block.Difficulty):N0}\n");

        Console.WriteLine("Expected attempts (average): {0:N0}\n", Math.Pow(16, block.Difficulty) / 2);

        // Start mining
        Stopwatch stopwatch = Stopwatch.StartNew();
        long attempts = 0;
        block.Nonce = 0;
        string hash = string.Empty;

        Console.WriteLine("Starting mining process...\n");
        Console.WriteLine("Press 'Q' to abort mining (will return best attempt)\n");

        long lastUpdate = 0;
        bool shouldAbort = false;

        while (true)
        {
            attempts++;
            block.Nonce++;

            // Calculate hash for current nonce
            string blockHeader = block.GetBlockHeader();
            hash = block.CalculateHash();

            // Show detailed steps for first few attempts or if requested
            if (showEveryHash || (attempts <= 3 && _showDetailedSteps))
            {
                ShowAttemptDetails(block, blockHeader, hash, attempts);
            }

            // Check if hash meets difficulty requirement
            if (block.IsHashValid(hash))
            {
                stopwatch.Stop();
                block.Hash = hash;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                    MINING SUCCESSFUL!                         ║");
                Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");
                Console.ResetColor();

                ShowMiningResults(block, attempts, stopwatch.Elapsed);
                return;
            }

            // Periodic progress updates
            if (attempts - lastUpdate >= _updateInterval)
            {
                ShowProgressUpdate(attempts, block.Nonce, hash, stopwatch.Elapsed);
                lastUpdate = attempts;

                // Check for user abort
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
                {
                    shouldAbort = true;
                    break;
                }
            }
        }

        if (shouldAbort)
        {
            stopwatch.Stop();
            block.Hash = hash;
            Console.WriteLine("\n\nMining aborted by user.");
            Console.WriteLine($"Completed {attempts:N0} attempts in {stopwatch.Elapsed.TotalSeconds:F2} seconds");
            Console.WriteLine($"Best hash found: {hash}");
        }
    }

    /// <summary>
    /// Shows detailed information about a mining attempt
    /// </summary>
    private void ShowAttemptDetails(Block block, string blockHeader, string hash, long attemptNumber)
    {
        Console.WriteLine($"Attempt #{attemptNumber}:");
        Console.WriteLine($"  Nonce: {block.Nonce}");
        Console.WriteLine($"  Block Header: {TruncateString(blockHeader, 80)}");
        Console.WriteLine($"  SHA-256 Input Length: {blockHeader.Length} characters");
        Console.WriteLine($"  Computed Hash: {hash}");
        Console.WriteLine($"  Leading Zeros: {HashVisualizer.CountLeadingZeros(hash)}");

        if (block.IsHashValid(hash))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  ✓ VALID! Hash meets difficulty requirement!");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  ✗ Invalid. Incrementing nonce and trying again...");
            Console.ResetColor();
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Shows periodic progress updates during mining
    /// </summary>
    private void ShowProgressUpdate(long attempts, long currentNonce, string latestHash, TimeSpan elapsed)
    {
        double hashRate = attempts / elapsed.TotalSeconds;
        int leadingZeros = HashVisualizer.CountLeadingZeros(latestHash);

        Console.WriteLine($"[{elapsed:hh\\:mm\\:ss}] Attempts: {attempts,12:N0} | " +
                         $"Nonce: {currentNonce,12:N0} | " +
                         $"Hash Rate: {hashRate,10:N0} H/s | " +
                         $"Best: {leadingZeros} zeros");
    }

    /// <summary>
    /// Shows comprehensive mining results
    /// </summary>
    private void ShowMiningResults(Block block, long attempts, TimeSpan elapsed)
    {
        double hashRate = attempts / elapsed.TotalSeconds;
        double expectedAttempts = Math.Pow(16, block.Difficulty) / 2;
        double luck = (expectedAttempts / attempts) * 100;

        Console.WriteLine("Mining Statistics:");
        Console.WriteLine("══════════════════");
        Console.WriteLine($"  Total Attempts:      {attempts:N0}");
        Console.WriteLine($"  Expected Attempts:   {expectedAttempts:N0}");
        Console.WriteLine($"  Mining Luck:         {luck:F2}% (100% = average)");
        Console.WriteLine($"  Time Elapsed:        {elapsed.TotalSeconds:F3} seconds");
        Console.WriteLine($"  Hash Rate:           {hashRate:N2} hashes/second\n");

        Console.WriteLine("Solution Found:");
        Console.WriteLine("═══════════════");
        Console.WriteLine($"  Winning Nonce:  {block.Nonce:N0}");
        Console.WriteLine($"  Block Hash:     {block.Hash}\n");

        // Show hash analysis
        HashVisualizer.ShowDifficultyComparison(block.Hash, block.Difficulty);

        Console.WriteLine("\nMathematical Verification:");
        Console.WriteLine("═══════════════════════════");
        Console.WriteLine($"  Input: {block.GetBlockHeader()}");
        Console.WriteLine($"  SHA-256(Input) = {block.Hash}");
        Console.WriteLine($"  Leading Zeros: {HashVisualizer.CountLeadingZeros(block.Hash)}");
        Console.WriteLine($"  Required: {block.Difficulty}");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"  ✓ Verification: PASSED");
        Console.ResetColor();
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates single hash calculation with full walkthrough
    /// </summary>
    public void DemonstrateHashCalculation(string input)
    {
        HashVisualizer.ShowHashCalculationSteps(input, false);
    }

    /// <summary>
    /// Shows detailed difficulty analysis
    /// </summary>
    public void ShowDifficultyAnalysis(int minDifficulty = 1, int maxDifficulty = 8)
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              DIFFICULTY LEVEL ANALYSIS                        ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        Console.WriteLine("Difficulty in proof-of-work mining represents the number of leading");
        Console.WriteLine("zeros required in the hash output. Each additional zero makes mining");
        Console.WriteLine("approximately 16 times harder (in hexadecimal).\n");

        Console.WriteLine("Difficulty | Target Pattern | Avg. Attempts | Probability");
        Console.WriteLine("═══════════════════════════════════════════════════════════════════");

        for (int d = minDifficulty; d <= maxDifficulty; d++)
        {
            string target = new string('0', d) + "...";
            double avgAttempts = Math.Pow(16, d);
            double probability = 1.0 / Math.Pow(16, d);

            Console.WriteLine($"    {d,2}     | {target,-14} | {avgAttempts,13:N0} | {probability:E4}");
        }

        Console.WriteLine();
    }

    private string TruncateString(string str, int maxLength)
    {
        if (str.Length <= maxLength)
            return str;
        return str.Substring(0, maxLength - 3) + "...";
    }
}
