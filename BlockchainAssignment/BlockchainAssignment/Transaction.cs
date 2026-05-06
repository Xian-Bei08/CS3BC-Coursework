using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainAssignment
{
    public class Transaction
    {
        public string hash;
        public string signature;
        public string senderAddress;
        public string recipientAddress;
        public DateTime timestamp;
        public double amount;
        public double fee;

        public Transaction(string sender, string recipient, double amount, double fee, string privateKey)
        {
            this.senderAddress = sender;
            this.recipientAddress = recipient;
            this.amount = amount;
            this.fee = fee;
            this.timestamp = DateTime.Now;

            this.hash = CreateHash();
            this.signature = Wallet.Wallet.CreateSignature(sender, privateKey, hash);
        }

        public string CreateHash()
        {
            SHA256 hasher = SHA256Managed.Create();
            string input = senderAddress + recipientAddress + amount.ToString() + fee.ToString() + timestamp.ToString();
            byte[] hashByte = hasher.ComputeHash(Encoding.UTF8.GetBytes(input));
            string hash = string.Empty;
            foreach (byte x in hashByte)
                hash += String.Format("{0:x2}", x);
            return hash;
        }

        public string ReadTransaction()
        {
            return "Transaction Hash: " + hash +
                   "\nDigital Signature: " + signature +
                   "\nTimestamp: " + timestamp +
                   "\nTransferred: " + amount + " [TXHCoin]" +
                   "\nFees: " + fee +
                   "\nSender Address: " + senderAddress +
                   "\nReceiver Address: " + recipientAddress;
        }
    }
}
