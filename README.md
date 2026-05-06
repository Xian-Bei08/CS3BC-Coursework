# BlockchainAssignment

A C# Windows Forms application implementing a functional blockchain from scratch, developed as part of the CS3BC – Blockchain and Security coursework at the University of Reading.

---

## Project Structure

```
BlockchainAssignment/
├── Block.cs                  # Block data structure, SHA-256 hashing, Proof-of-Work mining
├── Blockchain.cs             # Chain management, validation, difficulty adjustment, transaction selection
├── BlockchainApp.cs          # Windows Forms UI and event handlers
├── BlockchainApp.Designer.cs # Auto-generated UI layout
├── Transaction.cs            # Transaction data structure and digital signature
├── HashCode/
│   └── HashTools.cs          # Hash combination and byte/string conversion utilities (provided)
├── Wallet/
│   └── Wallet.cs             # ECDSA key pair generation and signature utilities (provided)
└── Program.cs                # Application entry point
```

---

## Features

### Core Blockchain
- **Genesis Block** – automatically created on startup with no previous hash
- **Block structure** – each block stores index, timestamp, hash, previous hash, nonce, difficulty, mining time, Merkle root, and a list of transactions
- **SHA-256 hashing** – each block's hash is computed from its index, timestamp, previous hash, nonce, difficulty, and Merkle root

### Transactions & Wallets
- **Wallet generation** – ECDSA public/private key pair generation via `Wallet.cs`
- **Key validation** – verify that a public/private key pair matches
- **Transaction creation** – create signed transactions with amount and fee fields
- **Transaction pool** – pending transactions are queued before being included in a mined block
- **Balance checking** – traverse the full chain to compute a wallet's current balance

### Proof-of-Work Mining
- **Single-threaded mining** – sequential nonce search until hash satisfies difficulty target
- **Multi-threaded mining** – parallel nonce search across all available CPU cores, with thread-safe result handling
- **Mining comparison** – side-by-side benchmark of single vs multi-threaded mining with speedup factor

### Dynamic Difficulty Adjustment
- Difficulty adjusts automatically after each block is mined
- Target block time: **10,000 ms**
- Difficulty increments by `0.1` if too fast, decrements by `0.1` if too slow
- Minimum difficulty: `1.0`
- Fractional difficulty supported for fine-grained control

### Transaction Selection Strategies
Miners can choose how transactions are selected from the pool (max 5 per block):

| Strategy | Behaviour |
|---|---|
| **Greedy** | Highest fee transactions first |
| **Altruistic** | Oldest transactions first (by timestamp) |
| **Random** | Random selection |
| **Address Preference** | Prioritise transactions involving the miner's own address |

### Validation
- **Hash coherence** – checks `prevHash` matches the previous block's `hash`
- **Index continuity** – verifies block indices are sequential
- **Proof-of-Work check** – confirms hash satisfies the difficulty target
- **Block hash re-computation** – recalculates and compares hash to detect tampering
- **Merkle root validation** – detects tampered transactions inside a block
- **Reward transaction validation** – ensures exactly one valid reward transaction per block
- **Transaction signature verification** – verifies each transaction's digital signature

---

## Getting Started

### Prerequisites
- Windows OS
- Visual Studio 2019 or later
- .NET Framework 4.7.2

### Running the Application
1. Clone or download the repository
2. Open `BlockchainAssignment.sln` in Visual Studio
3. Build the solution (`Ctrl + Shift + B`)
4. Run the application (`F5`)

---

## How to Use

1. **Generate a Wallet** – Click `Generate Wallet` to create a public/private key pair
2. **Create Transactions** – Enter an amount, fee, and receiver public key, then click `Create Transaction`
3. **Read Pending Transactions** – Click `Read Pending Transaction` to view the transaction pool
4. **Mine a Block** – Select a mining preference from the dropdown and click `Generate New Block`
5. **View Blocks** – Enter a block index and click `Print Block`, or click `Read All` to view the full chain
6. **Check Balance** – Click `Check Balance` to view the current wallet's balance
7. **Validate Chain** – Click `Full Blockchain Validation` to verify chain integrity
8. **Run Invalid Validation** – Click `Run Invalid Validation` to test tamper detection
9. **Compare Mining** – Click `Compare Mining` to benchmark single vs multi-threaded mining

---

## Coin

The cryptocurrency implemented in this project is named **TXHCoin**. The base mining reward is **25 TXHCoin** per block, plus all collected transaction fees.

---

## Notes
- `HashTools.cs` and `Wallet.cs` were provided pre-built as part of the coursework scaffolding
- The `.vs/` folder and `bin/` folder are included in the zip but can be ignored — Visual Studio will regenerate them on build
- Multi-threaded mining uses `Environment.ProcessorCount` threads by default
