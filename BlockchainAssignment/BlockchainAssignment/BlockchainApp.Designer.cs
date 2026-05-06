namespace BlockchainAssignment
{
    partial class BlockchainApp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.btnPrintBlock = new System.Windows.Forms.Button();
            this.txtBlockIndex = new System.Windows.Forms.TextBox();
            this.btnGenerateWallet = new System.Windows.Forms.Button();
            this.txtPublicKey = new System.Windows.Forms.TextBox();
            this.txtPrivateKey = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnValidateKeys = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtFee = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtReceiverKey = new System.Windows.Forms.TextBox();
            this.btnGenerateBlock = new System.Windows.Forms.Button();
            this.btnReadBlocks = new System.Windows.Forms.Button();
            this.btnReadTransaction = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnRunTests = new System.Windows.Forms.Button();
            this.btnCompareMining = new System.Windows.Forms.Button();
            this.cmbMiningPreference = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.SystemColors.InfoText;
            this.richTextBox1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.richTextBox1.Location = new System.Drawing.Point(18, 17);
            this.richTextBox1.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(984, 630);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // btnPrintBlock
            // 
            this.btnPrintBlock.Location = new System.Drawing.Point(33, 673);
            this.btnPrintBlock.Name = "btnPrintBlock";
            this.btnPrintBlock.Size = new System.Drawing.Size(121, 37);
            this.btnPrintBlock.TabIndex = 1;
            this.btnPrintBlock.Text = "Print Block";
            this.btnPrintBlock.UseVisualStyleBackColor = true;
            this.btnPrintBlock.Click += new System.EventHandler(this.btnPrintBlock_Click);
            // 
            // txtBlockIndex
            // 
            this.txtBlockIndex.AcceptsReturn = true;
            this.txtBlockIndex.Location = new System.Drawing.Point(160, 679);
            this.txtBlockIndex.Name = "txtBlockIndex";
            this.txtBlockIndex.Size = new System.Drawing.Size(44, 28);
            this.txtBlockIndex.TabIndex = 2;
            // 
            // btnGenerateWallet
            // 
            this.btnGenerateWallet.Location = new System.Drawing.Point(869, 673);
            this.btnGenerateWallet.Name = "btnGenerateWallet";
            this.btnGenerateWallet.Size = new System.Drawing.Size(133, 91);
            this.btnGenerateWallet.TabIndex = 3;
            this.btnGenerateWallet.Text = "Generate Wallet";
            this.btnGenerateWallet.UseVisualStyleBackColor = true;
            this.btnGenerateWallet.Click += new System.EventHandler(this.btnGenerateWallet_Click);
            // 
            // txtPublicKey
            // 
            this.txtPublicKey.Location = new System.Drawing.Point(497, 679);
            this.txtPublicKey.Name = "txtPublicKey";
            this.txtPublicKey.Size = new System.Drawing.Size(345, 28);
            this.txtPublicKey.TabIndex = 4;
            // 
            // txtPrivateKey
            // 
            this.txtPrivateKey.Location = new System.Drawing.Point(497, 736);
            this.txtPrivateKey.Name = "txtPrivateKey";
            this.txtPrivateKey.Size = new System.Drawing.Size(345, 28);
            this.txtPrivateKey.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(393, 682);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 18);
            this.label1.TabIndex = 6;
            this.label1.Text = "Public Key";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(384, 739);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 18);
            this.label2.TabIndex = 7;
            this.label2.Text = "Private Key";
            // 
            // btnValidateKeys
            // 
            this.btnValidateKeys.Location = new System.Drawing.Point(824, 783);
            this.btnValidateKeys.Name = "btnValidateKeys";
            this.btnValidateKeys.Size = new System.Drawing.Size(178, 32);
            this.btnValidateKeys.TabIndex = 8;
            this.btnValidateKeys.Text = "Validate Keys";
            this.btnValidateKeys.UseVisualStyleBackColor = true;
            this.btnValidateKeys.Click += new System.EventHandler(this.btnValidateKeys_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(33, 900);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(121, 84);
            this.button1.TabIndex = 9;
            this.button1.Text = "Create Transaction";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnCreateTransaction_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(169, 910);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 18);
            this.label3.TabIndex = 10;
            this.label3.Text = "Amount";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(179, 949);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 18);
            this.label4.TabIndex = 11;
            this.label4.Text = "Fee";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(241, 907);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(100, 28);
            this.txtAmount.TabIndex = 12;
            // 
            // txtFee
            // 
            this.txtFee.Location = new System.Drawing.Point(241, 946);
            this.txtFee.Name = "txtFee";
            this.txtFee.Size = new System.Drawing.Size(100, 28);
            this.txtFee.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(373, 927);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 18);
            this.label5.TabIndex = 14;
            this.label5.Text = "Receiver Key";
            // 
            // txtReceiverKey
            // 
            this.txtReceiverKey.Location = new System.Drawing.Point(495, 924);
            this.txtReceiverKey.Name = "txtReceiverKey";
            this.txtReceiverKey.Size = new System.Drawing.Size(345, 28);
            this.txtReceiverKey.TabIndex = 15;
            // 
            // btnGenerateBlock
            // 
            this.btnGenerateBlock.Location = new System.Drawing.Point(33, 760);
            this.btnGenerateBlock.Name = "btnGenerateBlock";
            this.btnGenerateBlock.Size = new System.Drawing.Size(121, 122);
            this.btnGenerateBlock.TabIndex = 16;
            this.btnGenerateBlock.Text = "Generate New Block";
            this.btnGenerateBlock.UseVisualStyleBackColor = true;
            this.btnGenerateBlock.Click += new System.EventHandler(this.btnGenerateBlock_Click);
            // 
            // btnReadBlocks
            // 
            this.btnReadBlocks.ForeColor = System.Drawing.Color.Black;
            this.btnReadBlocks.Location = new System.Drawing.Point(210, 673);
            this.btnReadBlocks.Name = "btnReadBlocks";
            this.btnReadBlocks.Size = new System.Drawing.Size(131, 37);
            this.btnReadBlocks.TabIndex = 17;
            this.btnReadBlocks.Text = "Read All";
            this.btnReadBlocks.UseVisualStyleBackColor = true;
            this.btnReadBlocks.Click += new System.EventHandler(this.btnReadBlocks_Click);
            // 
            // btnReadTransaction
            // 
            this.btnReadTransaction.Location = new System.Drawing.Point(172, 760);
            this.btnReadTransaction.Name = "btnReadTransaction";
            this.btnReadTransaction.Size = new System.Drawing.Size(167, 78);
            this.btnReadTransaction.TabIndex = 18;
            this.btnReadTransaction.Text = "Read Pending Transaction";
            this.btnReadTransaction.UseVisualStyleBackColor = true;
            this.btnReadTransaction.Click += new System.EventHandler(this.btnReadPendingTransaction_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(627, 783);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(182, 32);
            this.button2.TabIndex = 19;
            this.button2.Text = "Check Balance";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.btnCheckBalance_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(824, 822);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(178, 74);
            this.button3.TabIndex = 20;
            this.button3.Text = "Full Blockchain Validation";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.btnBlockchainValid_Click);
            // 
            // btnRunTests
            // 
            this.btnRunTests.Location = new System.Drawing.Point(627, 822);
            this.btnRunTests.Name = "btnRunTests";
            this.btnRunTests.Size = new System.Drawing.Size(182, 74);
            this.btnRunTests.TabIndex = 21;
            this.btnRunTests.Text = "Run Invalid Validation";
            this.btnRunTests.UseVisualStyleBackColor = true;
            this.btnRunTests.Click += new System.EventHandler(this.btnRunTests_Click);
            // 
            // btnCompareMining
            // 
            this.btnCompareMining.Location = new System.Drawing.Point(387, 783);
            this.btnCompareMining.Name = "btnCompareMining";
            this.btnCompareMining.Size = new System.Drawing.Size(224, 32);
            this.btnCompareMining.TabIndex = 22;
            this.btnCompareMining.Text = "Compare Mining";
            this.btnCompareMining.UseVisualStyleBackColor = true;
            this.btnCompareMining.Click += new System.EventHandler(this.btnCompareMining_Click);
            // 
            // cmbMiningPreference
            // 
            this.cmbMiningPreference.FormattingEnabled = true;
            this.cmbMiningPreference.Location = new System.Drawing.Point(172, 856);
            this.cmbMiningPreference.Name = "cmbMiningPreference";
            this.cmbMiningPreference.Size = new System.Drawing.Size(167, 26);
            this.cmbMiningPreference.TabIndex = 23;
            // 
            // BlockchainApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1022, 1011);
            this.Controls.Add(this.cmbMiningPreference);
            this.Controls.Add(this.btnCompareMining);
            this.Controls.Add(this.btnRunTests);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnReadTransaction);
            this.Controls.Add(this.btnReadBlocks);
            this.Controls.Add(this.btnGenerateBlock);
            this.Controls.Add(this.txtReceiverKey);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtFee);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnValidateKeys);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPrivateKey);
            this.Controls.Add(this.txtPublicKey);
            this.Controls.Add(this.btnGenerateWallet);
            this.Controls.Add(this.txtBlockIndex);
            this.Controls.Add(this.btnPrintBlock);
            this.Controls.Add(this.richTextBox1);
            this.ForeColor = System.Drawing.Color.Black;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "BlockchainApp";
            this.Text = "Blockchain App";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnPrintBlock;
        private System.Windows.Forms.TextBox txtBlockIndex;
        private System.Windows.Forms.Button btnGenerateWallet;
        private System.Windows.Forms.TextBox txtPublicKey;
        private System.Windows.Forms.TextBox txtPrivateKey;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnValidateKeys;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtFee;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtReceiverKey;
        private System.Windows.Forms.Button btnGenerateBlock;
        private System.Windows.Forms.Button btnReadBlocks;
        private System.Windows.Forms.Button btnReadTransaction;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnRunTests;
        private System.Windows.Forms.Button btnCompareMining;
        private System.Windows.Forms.ComboBox cmbMiningPreference;
    }
}

