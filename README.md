# Blockchain Mining Calculator

An educational C# console application that demonstrates the mathematical foundations of blockchain mining using SHA-256 proof-of-work algorithm.

## Overview

This application allows you to walk through the complete mathematics of blockchain mining, from SHA-256 hash calculation to proof-of-work verification. It's designed for learning and understanding how blockchain mining actually works under the hood.

## Features

### 1. **SHA-256 Hash Calculation Walkthrough**
- Step-by-step demonstration of the SHA-256 hashing process
- Shows byte-level conversions
- Demonstrates the avalanche effect
- Binary and hexadecimal representations

### 2. **Proof-of-Work Mining**
- Interactive mining simulation
- Shows every nonce iteration
- Displays real-time hash rate
- Calculates probability and expected attempts
- Visual difficulty comparison

### 3. **Blockchain Management**
- Create and manage a full blockchain
- Add blocks with custom data
- Validate chain integrity
- Demonstrate tampering detection

### 4. **Educational Demonstrations**
- Difficulty level analysis
- Mining statistics
- Comparison across different difficulty levels
- Blockchain immutability proof

## How It Works

### Mining Process

1. **Block Header Construction**: Combines block index, timestamp, data, previous hash, and nonce
2. **SHA-256 Hashing**: Applies cryptographic hash function to the block header
3. **Difficulty Check**: Verifies if hash has required number of leading zeros
4. **Nonce Iteration**: If unsuccessful, increment nonce and repeat
5. **Success**: When valid hash is found, block is added to chain

### Difficulty Levels

Each difficulty level requires one additional leading zero in the hash:

| Difficulty | Average Attempts | Probability |
|------------|------------------|-------------|
| 1 | 16 | 6.25% |
| 2 | 256 | 0.39% |
| 3 | 4,096 | 0.024% |
| 4 | 65,536 | 0.0015% |
| 5 | 1,048,576 | 0.000095% |
| 6 | 16,777,216 | 0.0000060% |

## Building and Running

### Prerequisites
- .NET 8.0 SDK or later

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```

## Usage Examples

### Example 1: Understanding SHA-256
1. Select option `1` from the menu
2. Enter any text to see its SHA-256 hash calculation
3. Observe how tiny changes create completely different hashes

### Example 2: Mine Your First Block
1. Select option `2` to mine a single block
2. Enter transaction data (e.g., "Send 10 BTC to Alice")
3. Choose difficulty level (start with 4)
4. Watch the mining process in real-time

### Example 3: Create a Blockchain
1. Select option `3` to create a new blockchain
2. Use option `4` to add multiple blocks
3. Use option `5` to view the entire chain
4. Use option `6` to validate integrity

### Example 4: See Tampering Detection
1. Create a blockchain with at least 2 blocks
2. Select option `8` to demonstrate tampering
3. See how the blockchain detects unauthorized changes

## Mathematical Concepts Demonstrated

### SHA-256 Algorithm
- **Input**: Any length string
- **Output**: 256-bit (64 hexadecimal character) hash
- **Properties**:
  - Deterministic (same input = same output)
  - Avalanche effect (tiny input change = massive output change)
  - One-way (cannot reverse)
  - Collision-resistant

### Proof-of-Work
- **Goal**: Find nonce such that `SHA-256(block_header + nonce)` starts with N zeros
- **Difficulty**: Number of leading zeros required
- **Work**: Average attempts = 16^difficulty
- **Verification**: Instant (single hash computation)

### Blockchain Security
- **Immutability**: Changing any block invalidates all subsequent blocks
- **Chain validation**: Each block references previous block's hash
- **Tamper evidence**: Any modification breaks the cryptographic chain

## Educational Value

This application demonstrates:
- How cryptocurrency mining works
- Why mining requires computational power
- How difficulty affects mining time
- Why blockchains are immutable
- The role of cryptographic hash functions
- Proof-of-work consensus mechanism

## Real-World Comparison

**Bitcoin Network (for reference)**:
- Uses SHA-256 double hashing
- Current difficulty: ~19 leading zeros (in hexadecimal equivalent)
- Network hash rate: ~400 EH/s (exahashes per second)
- Block time: ~10 minutes (adjusted by difficulty changes)

This application operates at much lower difficulties for educational purposes and practical demonstration times.

## Key Concepts

### Nonce
A number that miners increment to find a valid hash. It's the "proof" in proof-of-work.

### Hash
A fixed-size alphanumeric string generated from input data. Acts as a digital fingerprint.

### Difficulty
The number of leading zeros required in the hash. Higher difficulty = more secure but slower.

### Block
Contains index, timestamp, data (transactions), previous hash, nonce, and resulting hash.

### Chain
Linked blocks where each block references the previous block's hash, creating immutability.

## Performance Notes

Mining time increases exponentially with difficulty:
- Difficulty 4: ~0.1-1 seconds
- Difficulty 5: ~2-10 seconds
- Difficulty 6: ~30-120 seconds
- Difficulty 7: ~8-30 minutes
- Difficulty 8+: Hours to days (not recommended)

Performance varies based on CPU speed.

## License

See LICENSE file for details.

## Disclaimer

This is an educational tool for understanding blockchain concepts. It is not intended for production use or actual cryptocurrency mining. Real cryptocurrency networks use much higher difficulty levels and additional security measures.
