using System.Security.Cryptography;
using System.Text;

namespace BlockchainMiner;

/// <summary>
/// Represents a block in the blockchain with all necessary components for mining
/// </summary>
public class Block
{
    public int Index { get; set; }
    public DateTime Timestamp { get; set; }
    public string Data { get; set; }
    public string PreviousHash { get; set; }
    public long Nonce { get; set; }
    public string Hash { get; set; }
    public int Difficulty { get; set; }

    public Block(int index, string data, string previousHash, int difficulty = 4)
    {
        Index = index;
        Timestamp = DateTime.UtcNow;
        Data = data;
        PreviousHash = previousHash;
        Difficulty = difficulty;
        Nonce = 0;
        Hash = string.Empty;
    }

    /// <summary>
    /// Calculates the block header data that will be hashed
    /// </summary>
    public string GetBlockHeader()
    {
        return $"{Index}{Timestamp:yyyy-MM-dd HH:mm:ss.fff}{Data}{PreviousHash}{Nonce}";
    }

    /// <summary>
    /// Calculates SHA-256 hash of the block
    /// </summary>
    public string CalculateHash()
    {
        string blockHeader = GetBlockHeader();
        return CalculateSHA256(blockHeader);
    }

    /// <summary>
    /// Performs SHA-256 hashing with detailed byte-level operations
    /// </summary>
    public static string CalculateSHA256(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(inputBytes);

            // Convert to hexadecimal string
            StringBuilder sb = new StringBuilder();
            foreach (byte b in hashBytes)
            {
                sb.Append(b.ToString("x2"));
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Gets the target difficulty string (number of leading zeros required)
    /// </summary>
    public string GetDifficultyTarget()
    {
        return new string('0', Difficulty);
    }

    /// <summary>
    /// Checks if the hash meets the difficulty requirement
    /// </summary>
    public bool IsHashValid(string hash)
    {
        return hash.StartsWith(GetDifficultyTarget());
    }

    public override string ToString()
    {
        return $"Block #{Index}\n" +
               $"Timestamp: {Timestamp:yyyy-MM-dd HH:mm:ss.fff}\n" +
               $"Data: {Data}\n" +
               $"Previous Hash: {PreviousHash}\n" +
               $"Nonce: {Nonce}\n" +
               $"Hash: {Hash}\n" +
               $"Difficulty: {Difficulty} (requires {Difficulty} leading zeros)";
    }
}
