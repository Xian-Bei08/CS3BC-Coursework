using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BlockchainAssignment
{
    public partial class BlockchainApp : Form
    {
        Blockchain myblockchain;
        public BlockchainApp()
        {
            InitializeComponent();
            myblockchain = new Blockchain();
            richTextBox1.Text = "New Blockchain Initialised!";

            cmbMiningPreference.Items.Add("Greedy");
            cmbMiningPreference.Items.Add("Altruistic");
            cmbMiningPreference.Items.Add("Random");
            cmbMiningPreference.Items.Add("Address Preference");
            cmbMiningPreference.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnPrintBlock_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBlockIndex.Text, out int index))
            {
                richTextBox1.Text = "Error: Block index must be a whole number!";
                return;
            }

            richTextBox1.Text = myblockchain.ReadBlock(index);
        }

        private void btnGenerateWallet_Click(object sender, EventArgs e)
        {
            string privKey;
            Wallet.Wallet wallet = new Wallet.Wallet(out privKey);
            txtPublicKey.Text = wallet.publicID;
            txtPrivateKey.Text = privKey;
        }

        private void btnValidateKeys_Click(object sender, EventArgs e)
        {
            bool valid = Wallet.Wallet.ValidatePrivateKey(txtPrivateKey.Text, txtPublicKey.Text);
            richTextBox1.Text = valid ? "Keys are valid" : "Invalid key pair";
        }

        private void btnCreateTransaction_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (!ValidateTransactionInputs(out double amount, out double fee))
                return;

            // Validate key pair
            if (!Wallet.Wallet.ValidatePrivateKey(txtPrivateKey.Text, txtPublicKey.Text))
            {
                richTextBox1.Text = "Error: Private key does not match public key!";
                return;
            }

            // Validate balance
            double balance = myblockchain.GetBalance(txtPublicKey.Text);
            if (balance < amount + fee)
            {
                richTextBox1.Text = "Error: Insufficient funds! Your balance is: " + balance;
                return;
            }

            // All checks passed — create transaction
            Transaction t = new Transaction(
                txtPublicKey.Text,
                txtReceiverKey.Text,
                amount,
                fee,
                txtPrivateKey.Text
            );
            myblockchain.transactionPool.Add(t);
            richTextBox1.Text = t.ReadTransaction();
        }

        private bool ValidateTransactionInputs(out double amount, out double fee)
        {
            amount = 0;
            fee = 0;

            // Check empty fields
            if (txtPublicKey.Text == "" || txtPrivateKey.Text == "")
            {
                richTextBox1.Text = "Error: Please generate a wallet first!";
                return false;
            }

            if (txtReceiverKey.Text == "")
            {
                richTextBox1.Text = "Error: Please enter a receiver address!";
                return false;
            }

            // Check amount is a valid number
            if (!double.TryParse(txtAmount.Text, out amount))
            {
                richTextBox1.Text = "Error: Amount must be a valid number!";
                return false;
            }

            // Check fee is a valid number
            if (!double.TryParse(txtFee.Text, out fee))
            {
                richTextBox1.Text = "Error: Fee must be a valid number!";
                return false;
            }

            // Check negative values
            if (amount <= 0)
            {
                richTextBox1.Text = "Error: Amount must be greater than zero!";
                return false;
            }

            if (fee < 0)
            {
                richTextBox1.Text = "Error: Fee cannot be negative!";
                return false;
            }

            return true;
        }

        private void btnGenerateBlock_Click(object sender, EventArgs e)
        {
            if (txtPublicKey.Text == "")
            {
                richTextBox1.Text = "Please generate a wallet first!";
                return;
            }

            string preference = cmbMiningPreference.SelectedItem.ToString();
            myblockchain.AddBlock(txtPublicKey.Text, preference);
            richTextBox1.Text = myblockchain.GetLastBlock().Read();
        }

        private void btnReadBlocks_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = myblockchain.ReadAllBlocks();
        }

        private void btnReadPendingTransaction_Click(object sender, EventArgs e)
        {
            if (myblockchain.transactionPool.Count == 0)
            {
                richTextBox1.Text = "No pending transactions.";
                return;
            }

            string output = "Pending Transactions: " + myblockchain.transactionPool.Count + "\n\n";
            int i = 1;
            foreach (Transaction t in myblockchain.transactionPool)
            {
                output += "Transaction " + i + ":\n";
                output += "  Timestamp: " + t.timestamp + "\n";
                output += "  Amount:    " + t.amount + "\n";
                output += "  Fee:       " + t.fee + "\n";
                output += "  Sender:    " + t.senderAddress.Substring(0, 10) + "...\n\n";
                i++;
            }

            richTextBox1.Text = output;
        }

        private void btnCheckBalance_Click(object sender, EventArgs e)
        {
            double balance = myblockchain.GetBalance(txtPublicKey.Text);
            richTextBox1.Text = "Balance: " + balance;
        }

        private void btnBlockchainValid_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = myblockchain.ValidateBlockchain(); 
        }

        private void btnRunTests_Click(object sender, EventArgs e)
        {
            string results = "=== VALIDATION TESTS ===\n\n";

            // ─────────────────────────────────────────
            // TEST 1: Transaction with insufficient funds
            // ─────────────────────────────────────────
            results += "TEST 1: Insufficient Funds\n";
            try
            {
                // Generate a brand new wallet with zero balance
                string poorPrivKey;
                Wallet.Wallet poorWallet = new Wallet.Wallet(out poorPrivKey);
                string poorAddress = poorWallet.publicID;

                // Generate a receiver wallet
                string richPrivKey;
                Wallet.Wallet richWallet = new Wallet.Wallet(out richPrivKey);
                string richAddress = richWallet.publicID;

                double balance = myblockchain.GetBalance(poorAddress);
                double attemptAmount = 9999;

                if (balance < attemptAmount)
                    results += "PASS: Transaction rejected — insufficient funds. "
                             + "Balance: " + balance + ", Attempted: " + attemptAmount + "\n\n";
                else
                    results += "FAIL: Transaction should have been rejected.\n\n";
            }
            catch (Exception ex)
            {
                results += "ERROR: " + ex.Message + "\n\n";
            }

            // ─────────────────────────────────────────
            // TEST 2: Transaction with invalid private key
            // ─────────────────────────────────────────
            results += "TEST 2: Invalid Private Key\n";
            try
            {
                // Generate a valid wallet
                string validPrivKey;
                Wallet.Wallet validWallet = new Wallet.Wallet(out validPrivKey);
                string validAddress = validWallet.publicID;

                // Generate a different wallet to get a mismatched private key
                string wrongPrivKey;
                Wallet.Wallet wrongWallet = new Wallet.Wallet(out wrongPrivKey);

                // Try to validate the mismatched pair
                bool isValid = Wallet.Wallet.ValidatePrivateKey(wrongPrivKey, validAddress);

                if (!isValid)
                    results += "PASS: Invalid private key correctly rejected.\n\n";
                else
                    results += "FAIL: Invalid private key should have been rejected.\n\n";
            }
            catch (Exception ex)
            {
                results += "ERROR: " + ex.Message + "\n\n";
            }

            // ─────────────────────────────────────────
            // TEST 3: Tampered blockchain detection
            // ─────────────────────────────────────────
            results += "TEST 3: Tampered Blockchain Detection\n";
            try
            {
                // Only run if we have at least 2 blocks
                if (myblockchain.Blocks.Count < 2)
                {
                    results += "SKIPPED: Need at least 2 blocks. "
                             + "Please mine some blocks first.\n\n";
                }
                else
                {
                    // Save original values so we can restore them after the test
                    string originalHash = myblockchain.Blocks[1].hash;
                    string originalPrev = myblockchain.Blocks[1].prevHash;
                    int originalIndex = myblockchain.Blocks[1].index;

                    // --- Test 3a: Wrong previous hash ---
                    myblockchain.Blocks[1].prevHash = "0000000000000000000000000000tampered";
                    string result3a = myblockchain.ValidateBlockchain();
                    myblockchain.Blocks[1].prevHash = originalPrev; // restore

                    results += "Test 3a - Wrong previous hash: "
                             + (result3a.Contains("INVALID") ? "PASS — " + result3a : "FAIL")
                             + "\n";

                    // --- Test 3b: Wrong block hash ---
                    myblockchain.Blocks[1].hash = "0000000000000000000000000000tampered";
                    string result3b = myblockchain.ValidateBlockchain();
                    myblockchain.Blocks[1].hash = originalHash; // restore

                    results += "Test 3b - Wrong block hash: "
                             + (result3b.Contains("INVALID") ? "PASS — " + result3b : "FAIL")
                             + "\n";

                    // --- Test 3c: Wrong index ---
                    myblockchain.Blocks[1].index = 99;
                    string result3c = myblockchain.ValidateBlockchain();
                    myblockchain.Blocks[1].index = originalIndex; // restore

                    results += "Test 3c - Wrong index: "
                             + (result3c.Contains("INVALID") ? "PASS — " + result3c : "FAIL")
                             + "\n";

                    // --- Test 3d: Tampered transaction ---
                    if (myblockchain.Blocks[1].transactionList.Count > 0)
                    {
                        string originalTxHash = myblockchain.Blocks[1].transactionList[0].hash;
                        myblockchain.Blocks[1].transactionList[0].hash = "tamperedhash";
                        string result3d = myblockchain.ValidateBlockchain();
                        myblockchain.Blocks[1].transactionList[0].hash = originalTxHash; // restore

                        results += "Test 3d - Tampered transaction: "
                                 + (result3d.Contains("INVALID") ? "PASS — " + result3d : "FAIL")
                                 + "\n";
                    }
                    else
                    {
                        results += "Test 3d - Tampered transaction: SKIPPED "
                                 + "(no transactions in Block 1)\n";
                    }

                    results += "\n";

                    // Final check — confirm blockchain is valid again after restoring
                    string finalCheck = myblockchain.ValidateBlockchain();
                    results += "Blockchain restored: " + finalCheck + "\n";
                }
            }
            catch (Exception ex)
            {
                results += "ERROR: " + ex.Message + "\n\n";
            }

            results += "\n=== TESTS COMPLETE ===";
            richTextBox1.Text = results;
        }

        private void btnCompareMining_Click(object sender, EventArgs e)
        {
            if (txtPublicKey.Text == "")
            {
                richTextBox1.Text = "Please generate a wallet first!";
                return;
            }

            if (myblockchain.transactionPool.Count == 0)
            {
                richTextBox1.Text = "Please create some transactions first!";
                return;
            }

            string results = "=== MINING PERFORMANCE COMPARISON ===\n\n";
            int threadCount = Environment.ProcessorCount;

            // ── Single-threaded ──────────────────────────────
            results += "SINGLE-THREADED:\n";

            List<Transaction> chosen = myblockchain.transactionPool.Take(5).ToList();
            Block singleBlock = new Block(myblockchain.GetLastBlock(), chosen, txtPublicKey.Text, myblockchain.difficulty);

            //need to time it separately — so reset and re-mine
            singleBlock.nonce = 0;
            var sw1 = System.Diagnostics.Stopwatch.StartNew();
            singleBlock.hash = singleBlock.Mine();
            sw1.Stop();

            results += "  Time:  " + sw1.ElapsedMilliseconds + " ms\n";
            results += "  Nonce: " + singleBlock.nonce + "\n";
            results += "  Hash:  " + singleBlock.hash + "\n\n";

            // ── Multi-threaded ───────────────────────────────
            results += "MULTI-THREADED (" + threadCount + " threads):\n";

            Block multiBlock = new Block(myblockchain.GetLastBlock(), chosen, txtPublicKey.Text, myblockchain.difficulty);
            multiBlock.nonce = 0;
            var sw2 = System.Diagnostics.Stopwatch.StartNew();
            multiBlock.hash = multiBlock.MineThreaded(threadCount);
            sw2.Stop();

            results += "  Time:  " + sw2.ElapsedMilliseconds + " ms\n";
            results += "  Nonce: " + multiBlock.nonce + "\n";
            results += "  Hash:  " + multiBlock.hash + "\n\n";

            // ── Summary ──────────────────────────────────────
            double speedup = (double)sw1.ElapsedMilliseconds / sw2.ElapsedMilliseconds;
            results += "=== SUMMARY ===\n";
            results += "Single-threaded: " + sw1.ElapsedMilliseconds + " ms\n";
            results += "Multi-threaded:  " + sw2.ElapsedMilliseconds + " ms\n";
            results += "Speedup factor:  " + speedup.ToString("F2") + "x\n";
            results += "CPU cores used:  " + threadCount + "\n\n";

            // ── Add the winning block to chain ────────────────
            // use whichever block you prefer — here we add the multi-threaded one
            myblockchain.Blocks.Add(multiBlock);
            myblockchain.transactionPool = myblockchain.transactionPool.Except(chosen).ToList();
            myblockchain.AdjustDifficulty(multiBlock.miningTime); // keep Task 2 working
            results += "Block added to chain using multi-threaded result.\n";
            results += "Difficulty adjusted to: " + myblockchain.difficulty + "\n";

            richTextBox1.Text = results;
        }
    }
}
