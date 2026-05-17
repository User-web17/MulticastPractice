namespace MulticastReceiver
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtxtInbox = new RichTextBox();
            lblInbox = new Label();
            btnClearTxt = new Button();
            label1 = new Label();
            btnSubmitTypes = new Button();
            cbNews = new CheckBox();
            cbEntertainment = new CheckBox();
            cbEducational = new CheckBox();
            cbAdvertising = new CheckBox();
            SuspendLayout();
            // 
            // rtxtInbox
            // 
            rtxtInbox.Location = new Point(155, 80);
            rtxtInbox.Name = "rtxtInbox";
            rtxtInbox.Size = new Size(348, 245);
            rtxtInbox.TabIndex = 0;
            rtxtInbox.Text = "";
            // 
            // lblInbox
            // 
            lblInbox.AutoSize = true;
            lblInbox.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInbox.Location = new Point(155, 51);
            lblInbox.Name = "lblInbox";
            lblInbox.Size = new Size(67, 26);
            lblInbox.TabIndex = 1;
            lblInbox.Text = "Inbox";
            // 
            // btnClearTxt
            // 
            btnClearTxt.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClearTxt.Location = new Point(409, 331);
            btnClearTxt.Name = "btnClearTxt";
            btnClearTxt.Size = new Size(94, 29);
            btnClearTxt.TabIndex = 2;
            btnClearTxt.Text = "Clear";
            btnClearTxt.UseVisualStyleBackColor = true;
            btnClearTxt.Click += btnClearTxt_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(571, 96);
            label1.Name = "label1";
            label1.Size = new Size(151, 26);
            label1.TabIndex = 3;
            label1.Text = "Message Types";
            // 
            // btnSubmitTypes
            // 
            btnSubmitTypes.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSubmitTypes.Location = new Point(595, 277);
            btnSubmitTypes.Name = "btnSubmitTypes";
            btnSubmitTypes.Size = new Size(94, 29);
            btnSubmitTypes.TabIndex = 4;
            btnSubmitTypes.Text = "Submit";
            btnSubmitTypes.UseVisualStyleBackColor = true;
            btnSubmitTypes.Click += btnSubmitTypes_Click;
            // 
            // cbNews
            // 
            cbNews.AutoSize = true;
            cbNews.Location = new Point(588, 142);
            cbNews.Name = "cbNews";
            cbNews.Size = new Size(67, 24);
            cbNews.TabIndex = 5;
            cbNews.Text = "News";
            cbNews.UseVisualStyleBackColor = true;
            // 
            // cbEntertainment
            // 
            cbEntertainment.AutoSize = true;
            cbEntertainment.Location = new Point(588, 202);
            cbEntertainment.Name = "cbEntertainment";
            cbEntertainment.Size = new Size(124, 24);
            cbEntertainment.TabIndex = 6;
            cbEntertainment.Text = "Entertainment";
            cbEntertainment.UseVisualStyleBackColor = true;
            // 
            // cbEducational
            // 
            cbEducational.AutoSize = true;
            cbEducational.Location = new Point(588, 172);
            cbEducational.Name = "cbEducational";
            cbEducational.Size = new Size(109, 24);
            cbEducational.TabIndex = 7;
            cbEducational.Text = "Educational";
            cbEducational.UseVisualStyleBackColor = true;
            // 
            // cbAdvertising
            // 
            cbAdvertising.AutoSize = true;
            cbAdvertising.Location = new Point(588, 232);
            cbAdvertising.Name = "cbAdvertising";
            cbAdvertising.Size = new Size(106, 24);
            cbAdvertising.TabIndex = 8;
            cbAdvertising.Text = "Advertising";
            cbAdvertising.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cbAdvertising);
            Controls.Add(cbEducational);
            Controls.Add(cbEntertainment);
            Controls.Add(cbNews);
            Controls.Add(btnSubmitTypes);
            Controls.Add(label1);
            Controls.Add(btnClearTxt);
            Controls.Add(lblInbox);
            Controls.Add(rtxtInbox);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtxtInbox;
        private Label lblInbox;
        private Button btnClearTxt;
        private Label label1;
        private Button btnSubmitTypes;
        private CheckBox cbNews;
        private CheckBox cbEntertainment;
        private CheckBox cbEducational;
        private CheckBox cbAdvertising;
    }
}
