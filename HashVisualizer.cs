using System.Security.Cryptography;
using System.Text;

namespace BlockchainMiner;

/// <summary>
/// Provides detailed visualization of SHA-256 hashing process
/// </summary>
public static class HashVisualizer
{
    /// <summary>
    /// Shows step-by-step SHA-256 calculation with mathematical details
    /// </summary>
    public static void ShowHashCalculationSteps(string input, bool showBinaryDetails = false)
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║          SHA-256 HASH CALCULATION WALKTHROUGH                 ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        // Step 1: Show input
        Console.WriteLine("STEP 1: Input Data");
        Console.WriteLine("─────────────────");
        Console.WriteLine($"Input String: {input}");
        Console.WriteLine($"Length: {input.Length} characters\n");

        // Step 2: Convert to bytes
        Console.WriteLine("STEP 2: Convert to UTF-8 Bytes");
        Console.WriteLine("───────────────────────────────");
        byte[] inputBytes = Encoding.UTF8.GetBytes(input);
        Console.WriteLine($"Byte count: {inputBytes.Length}");

        if (inputBytes.Length <= 100 || showBinaryDetails)
        {
            Console.WriteLine("\nByte representation (first 64 bytes):");
            int displayCount = Math.Min(64, inputBytes.Length);
            for (int i = 0; i < displayCount; i++)
            {
                if (i % 16 == 0) Console.Write($"\n  {i:D3}: ");
                Console.Write($"{inputBytes[i]:X2} ");
            }
            if (inputBytes.Length > 64)
            {
                Console.Write($"\n  ... ({inputBytes.Length - 64} more bytes)");
            }
            Console.WriteLine();
        }
        Console.WriteLine();

        // Step 3: SHA-256 Algorithm overview
        Console.WriteLine("STEP 3: SHA-256 Algorithm Overview");
        Console.WriteLine("───────────────────────────────────");
        Console.WriteLine("SHA-256 (Secure Hash Algorithm 256-bit) performs:");
        Console.WriteLine("  1. Message padding to 512-bit blocks");
        Console.WriteLine("  2. Initialize 8 hash values (h0 through h7)");
        Console.WriteLine("  3. Process each 512-bit block through 64 rounds");
        Console.WriteLine("  4. Each round uses:");
        Console.WriteLine("     - Bitwise operations (AND, OR, XOR, NOT)");
        Console.WriteLine("     - Modular addition (mod 2^32)");
        Console.WriteLine("     - Right rotations and right shifts");
        Console.WriteLine("     - Round constants (K) and message schedule (W)");
        Console.WriteLine("  5. Produce final 256-bit (32-byte) hash\n");

        // Step 4: Perform actual hash
        Console.WriteLine("STEP 4: Computing SHA-256 Hash");
        Console.WriteLine("───────────────────────────────");

        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] hashBytes = sha256.ComputeHash(inputBytes);

            Console.WriteLine("Raw hash output (32 bytes):");
            for (int i = 0; i < hashBytes.Length; i++)
            {
                if (i % 16 == 0) Console.Write($"\n  {i:D2}: ");
                Console.Write($"{hashBytes[i]:X2} ");
            }
            Console.WriteLine("\n");

            // Step 5: Convert to hex
            Console.WriteLine("STEP 5: Convert to Hexadecimal String");
            Console.WriteLine("──────────────────────────────────────");
            StringBuilder hexHash = new StringBuilder();
            foreach (byte b in hashBytes)
            {
                hexHash.Append(b.ToString("x2"));
            }

            Console.WriteLine($"Final Hash: {hexHash}\n");

            // Step 6: Show hash properties
            Console.WriteLine("STEP 6: Hash Analysis");
            Console.WriteLine("─────────────────────");
            Console.WriteLine($"Hash Length: 64 hexadecimal characters (256 bits)");
            Console.WriteLine($"Leading Zeros: {CountLeadingZeros(hexHash.ToString())}");
            Console.WriteLine($"Hash as Decimal (first 20 digits): {HashToDecimalString(hashBytes)}");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Shows detailed comparison of hash against difficulty target
    /// </summary>
    public static void ShowDifficultyComparison(string hash, int difficulty)
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║            DIFFICULTY TARGET COMPARISON                       ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════════════╝\n");

        string target = new string('0', difficulty);
        string hashPrefix = hash.Substring(0, Math.Min(difficulty + 5, hash.Length));

        Console.WriteLine($"Difficulty Level: {difficulty}");
        Console.WriteLine($"Required Pattern: {difficulty} leading zeros");
        Console.WriteLine($"Target String:    {target}...");
        Console.WriteLine($"Hash Prefix:      {hashPrefix}...");

        int leadingZeros = CountLeadingZeros(hash);
        Console.WriteLine($"\nLeading Zeros in Hash: {leadingZeros}");

        if (leadingZeros >= difficulty)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"✓ VALID: Hash has {leadingZeros} leading zeros (≥ {difficulty} required)");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"✗ INVALID: Hash has {leadingZeros} leading zeros (< {difficulty} required)");
            Console.ResetColor();
        }

        // Calculate probability
        double probability = Math.Pow(16, -difficulty);
        Console.WriteLine($"\nProbability of Success: 1 in {Math.Pow(16, difficulty):N0}");
        Console.WriteLine($"Or approximately: {probability * 100:E2}%");
        Console.WriteLine();
    }

    /// <summary>
    /// Counts leading zeros in a hexadecimal hash string
    /// </summary>
    public static int CountLeadingZeros(string hash)
    {
        int count = 0;
        foreach (char c in hash)
        {
            if (c == '0') count++;
            else break;
        }
        return count;
    }

    /// <summary>
    /// Converts hash bytes to decimal representation (partial, for display)
    /// </summary>
    private static string HashToDecimalString(byte[] hashBytes)
    {
        // Take first 8 bytes and convert to ulong
        ulong value = 0;
        for (int i = 0; i < Math.Min(8, hashBytes.Length); i++)
        {
            value = (value << 8) | hashBytes[i];
        }
        return value.ToString();
    }

    /// <summary>
    /// Shows binary representation of a hash (first 32 bits)
    /// </summary>
    public static void ShowBinaryRepresentation(string hash)
    {
        Console.WriteLine("\nBinary Representation (first 64 bits):");
        Console.WriteLine("───────────────────────────────────────");

        for (int i = 0; i < Math.Min(16, hash.Length); i += 2)
        {
            string hexByte = hash.Substring(i, 2);
            byte byteValue = Convert.ToByte(hexByte, 16);
            string binary = Convert.ToString(byteValue, 2).PadLeft(8, '0');

            if (i % 8 == 0) Console.WriteLine();
            Console.Write($"{binary} ");
        }
        Console.WriteLine("\n");
    }
}
