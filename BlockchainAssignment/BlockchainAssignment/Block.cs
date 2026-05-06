using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace BlockchainAssignment
{

    public class Block
    {
        public DateTime timestamp;
        public int index;
        public string hash;
        public string prevHash;
        public List<Transaction> transactionList = new List<Transaction>();
        public int nonce = 0;
        public float difficulty;   // Use float for later dynamic difficulty
        public double reward = 25.0;
        public string merkleRoot;
        public long miningTime; // in milliseconds

        //Genesis Block Constructor (no arguments)//
        public Block()
        {
            index = 0;
            timestamp = DateTime.Now;
            prevHash = string.Empty;
            difficulty = 4f;       // only hardcoded here for genesis
            merkleRoot = string.Empty;

            var sw = System.Diagnostics.Stopwatch.StartNew();
            hash = Mine();
            sw.Stop();
            miningTime = sw.ElapsedMilliseconds;
        }

        //Standard Block Constructor//
        public Block(Block lastBlock, List<Transaction> transactions,
             string minerAddress, float difficulty)
        {
            index = lastBlock.index + 1;
            timestamp = DateTime.Now;
            prevHash = lastBlock.hash;
            this.difficulty = difficulty;        // use blockchain's current difficulty
            // this.targetBlockTime = targetBlockTime;
            transactionList = transactions.ToList();
            AddRewardTransaction(minerAddress);
            merkleRoot = CalculateMerkleRoot(transactionList);

            var sw = System.Diagnostics.Stopwatch.StartNew();
            hash = Mine();
            sw.Stop();
            miningTime = sw.ElapsedMilliseconds;
        }

        //CreateHash//
        public string CreateHash()
        {
            SHA256 hasher = SHA256Managed.Create();

            string input = index.ToString() + timestamp.ToString() + prevHash + nonce.ToString() + difficulty.ToString() + merkleRoot;
            byte[] hashBytes = hasher.ComputeHash(Encoding.UTF8.GetBytes(input));

            string hash = string.Empty;
            foreach (byte b in hashBytes)
                hash += String.Format("{0:x2}", b);

            return hash;
        }

        // Returns a formatted string of this block's contents.
        // Used to display block info in the UI.
        public string Read()
        {
            string output = "Block Index: " + index + "\t Timestamp: " + timestamp
                          + "\nHash:          " + hash
                          + "\nPrevious Hash: " + prevHash
                          + "\nNonce:         " + nonce
                          + "\nDifficulty:    " + difficulty
                          + "\nMining Time:   " + miningTime + " ms"
                          + "\nTransactions:  " + transactionList.Count;

            foreach (Transaction t in transactionList)
                output += "\n" + t.ReadTransaction();

            return output + "\n";
        }

        public string Mine()
        {
            string hash = CreateHash();

            int fullZeros = (int)difficulty;
            string target = new string('0', fullZeros);
            int maxNextChar = (int)((1f - (difficulty - fullZeros)) * 16);

            while (true)
            {
                if (hash.StartsWith(target))
                {
                    if (hash.Length > fullZeros)
                    {
                        int nextChar = Convert.ToInt32(hash[fullZeros].ToString(), 16);
                        if (nextChar < maxNextChar)
                            break; // satisfies both full and fractional constraint
                    }
                    else break;
                }
                nonce++;
                hash = CreateHash();
            }
            return hash;
        }

        // Shared state between threads
        private volatile bool miningComplete = false;
        private string minedHash = "";
        private object mineLock = new object();

        public string MineThreaded(int threadCount)
        {
            miningComplete = false;
            minedHash = "";
            nonce = 0;

            Thread[] threads = new Thread[threadCount];

            for (int i = 0; i < threadCount; i++)
            {
                int startNonce = i; // each thread starts at a different nonce
                threads[i] = new Thread(() => MineSegment(startNonce, threadCount));
                threads[i].Start();
            }

            // Wait for all threads to finish
            foreach (Thread t in threads)
                t.Join();

            return minedHash;
        }

        private void MineSegment(int startNonce, int step)
        {
            int fullZeros = (int)difficulty;
            string target = new string('0', fullZeros);
            int maxNextChar = (int)((1f - (difficulty - fullZeros)) * 16);
            int localNonce = startNonce;
            SHA256 hasher = SHA256Managed.Create();

            while (!miningComplete)
            {
                string testHash = ComputeHashForNonce(localNonce, hasher);

                if (testHash.StartsWith(target))
                {
                    if (testHash.Length > fullZeros)
                    {
                        int nextChar = Convert.ToInt32(testHash[fullZeros].ToString(), 16);
                        if (nextChar < maxNextChar)
                        {
                            lock (mineLock)
                            {
                                if (!miningComplete)
                                {
                                    miningComplete = true;
                                    nonce = localNonce;
                                    minedHash = testHash;
                                }
                            }
                            return;
                        }
                    }
                    else
                    {
                        lock (mineLock)
                        {
                            if (!miningComplete)
                            {
                                miningComplete = true;
                                nonce = localNonce;
                                minedHash = testHash;
                            }
                        }
                        return;
                    }
                }
                localNonce += step;
            }
        }

        private string ComputeHashForNonce(int nonceValue, SHA256 hasher)
        {
            string input = index.ToString() + timestamp.ToString() + prevHash
                         + nonceValue.ToString() + difficulty.ToString() + merkleRoot;
            byte[] hashBytes = hasher.ComputeHash(Encoding.UTF8.GetBytes(input));
            string result = string.Empty;
            foreach (byte b in hashBytes)
                result += String.Format("{0:x2}", b);
            return result;
        }

        private void AddRewardTransaction(string minerAddress)
        {
            double fees = transactionList.Sum(t => t.fee);
            Transaction rewardTx = new Transaction("Mine Rewards", minerAddress, reward + fees, 0, "");
            transactionList.Add(rewardTx);
        }

        public static string CalculateMerkleRoot(List<Transaction> transactions)
        {
            if (transactions.Count == 0) return string.Empty;

            List<string> hashes = transactions.Select(t => t.hash).ToList();

            while (hashes.Count > 1)
            {
                if (hashes.Count % 2 != 0)
                    hashes.Add(hashes[hashes.Count - 1]); // duplicate last if odd

                List<string> newLevel = new List<string>();
                for (int i = 0; i < hashes.Count; i += 2)
                    newLevel.Add(HashCode.HashTools.CombineHash(hashes[i], hashes[i + 1]));

                hashes = newLevel;
            }
            return hashes[0];
        }
    }
}
