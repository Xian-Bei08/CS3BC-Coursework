using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;

namespace BlockchainAssignment
{
    public class Blockchain
    {
        public List<Block> Blocks = new List<Block>();
        public List<Transaction> transactionPool = new List<Transaction>();
        public float difficulty = 4f;
        public long targetBlockTime = 10000; // milliseconds

        public Blockchain()
        {
            Blocks.Add(new Block()); // Creates the Genesis Block
        }

        public Block GetLastBlock()
        {
            return Blocks[Blocks.Count - 1];
        }

        public string ReadBlock(int index)
        {
            if (index < 0 || index >= Blocks.Count)
                return "Error: Block " + index + " does not exist. "
                     + "Valid range is 0 to " + (Blocks.Count - 1) + ".";

            return Blocks[index].Read();
        }

        public string ReadAllBlocks()
        {
            string output = "";
            foreach (Block b in Blocks)
                output += b.Read() + "\n";
            return output;
        }

        public void AddBlock(string minerAddress, string preference = "Greedy")
        {
            List<Transaction> chosen = SelectTransactions(preference, minerAddress);
            Block newBlock = new Block(GetLastBlock(), chosen, minerAddress, difficulty);
            Blocks.Add(newBlock);
            transactionPool = transactionPool.Except(chosen).ToList();
            AdjustDifficulty(newBlock.miningTime);
        }

        private string ValidateRewardTransaction(Block block, int blockIndex)
        {
            // Find all reward transactions
            List<Transaction> rewardTxs = block.transactionList
                .Where(t => t.senderAddress == "Mine Rewards")
                .ToList();

            // Check only one reward transaction exists
            if (rewardTxs.Count == 0)
                return "INVALID: Block " + blockIndex + " has no reward transaction.";

            if (rewardTxs.Count > 1)
                return "INVALID: Block " + blockIndex + " has multiple reward transactions.";

            // Calculate expected reward
            double totalFees = block.transactionList
                .Where(t => t.senderAddress != "Mine Rewards")
                .Sum(t => t.fee);

            double expectedReward = block.reward + totalFees;
            Transaction rewardTx = rewardTxs[0];

            // Check reward amount is correct
            if (rewardTx.amount != expectedReward)
                return "INVALID: Block " + blockIndex + " has incorrect reward amount. "
                     + "Expected: " + expectedReward + " Got: " + rewardTx.amount;

            // Check receiver address is not empty
            if (rewardTx.recipientAddress == "")
                return "INVALID: Block " + blockIndex + " reward has no recipient.";

            return null; // null means valid
        }

        public string ValidateBlockchain()
        {
            for (int i = 1; i < Blocks.Count; i++)
            {
                Block current = Blocks[i];
                Block previous = Blocks[i - 1];

                // Check 1: chain link
                if (current.prevHash != previous.hash)
                    return "INVALID: Block " + i + " has a broken chain link.";

                // Check 2: index continuity
                if (current.index != previous.index + 1)
                    return "INVALID: Block " + i + " has a non-continuous index.";

                // Check 3: PoW satisfaction
                string target = new string('0', (int)current.difficulty);
                if (!current.hash.StartsWith(target))
                    return "INVALID: Block " + i + " does not satisfy Proof-of-Work.";

                // Check 4: Merkle root
                if (current.merkleRoot != Block.CalculateMerkleRoot(current.transactionList))
                    return "INVALID: Block " + i + " Merkle root has been tampered with.";

                // Check 5: block hash
                if (current.hash != current.CreateHash())
                    return "INVALID: Block " + i + " hash has been tampered with.";

                // Check 6: reward transaction
                string rewardError = ValidateRewardTransaction(current, i);
                if (rewardError != null)
                    return rewardError;

                // Check 7: transaction validity
                foreach (Transaction t in current.transactionList)
                {
                    if (t.senderAddress == "Mine Rewards") continue;

                    // Check transaction hash
                    if (t.hash != t.CreateHash())
                        return "INVALID: Transaction hash tampered in Block " + i;

                    // Check transaction signature
                    bool sigValid = Wallet.Wallet.ValidateSignature(
                        t.senderAddress, t.hash, t.signature);
                    if (!sigValid)
                        return "INVALID: Transaction signature tampered in Block " + i;
                }
            }
            return "Blockchain is VALID.";
        }

        public double GetBalance(string address)
        {
            double balance = 0;
            foreach (Block b in Blocks)
                foreach (Transaction t in b.transactionList)
                {
                    if (t.recipientAddress == address) balance += t.amount;
                    if (t.senderAddress == address) balance -= (t.amount + t.fee);
                }
            return balance;
        }

        public void AdjustDifficulty(double lastMineTime)
        {
            if (lastMineTime < targetBlockTime)
                difficulty += 0.1f;   // too fast → harder
            else if (lastMineTime > targetBlockTime)
                difficulty -= 0.1f;   // too slow → easier

            difficulty = Math.Max(1f, difficulty); // never below 1
            difficulty = (float)Math.Round(difficulty, 1);
        }

        public List<Transaction> SelectTransactions(string preference, string minerAddress)
        {
            int max = 5;
            switch (preference)
            {
                case "Greedy":
                    return transactionPool.OrderByDescending(t => t.fee).Take(max).ToList();

                case "Altruistic":
                    return transactionPool.OrderBy(t => t.timestamp).Take(max).ToList();

                case "Random":
                    Random rng = new Random();
                    return transactionPool.OrderBy(_ => rng.Next()).Take(max).ToList();

                case "Address Preference":
                    var preferred = transactionPool
                        .Where(t => t.senderAddress == minerAddress || t.recipientAddress == minerAddress)
                        .Take(max).ToList();
                    var rest = transactionPool.Except(preferred).Take(max - preferred.Count).ToList();
                    return preferred.Concat(rest).ToList();

                default:
                    return transactionPool.Take(max).ToList();
            }
        }

    }
}
