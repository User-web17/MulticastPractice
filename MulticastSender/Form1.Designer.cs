namespace MulticastSender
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
            btnSend = new Button();
            txtMessage = new TextBox();
            rtxtMessagePool = new RichTextBox();
            lblMessagePool = new Label();
            label1 = new Label();
            cmbTypes = new ComboBox();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSend.Location = new Point(440, 275);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(94, 29);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(187, 275);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(247, 27);
            txtMessage.TabIndex = 1;
            // 
            // rtxtMessagePool
            // 
            rtxtMessagePool.Location = new Point(187, 81);
            rtxtMessagePool.Name = "rtxtMessagePool";
            rtxtMessagePool.ReadOnly = true;
            rtxtMessagePool.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtxtMessagePool.Size = new Size(347, 188);
            rtxtMessagePool.TabIndex = 2;
            rtxtMessagePool.Text = "";
            // 
            // lblMessagePool
            // 
            lblMessagePool.AutoSize = true;
            lblMessagePool.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessagePool.Location = new Point(187, 43);
            lblMessagePool.Name = "lblMessagePool";
            lblMessagePool.Size = new Size(139, 26);
            lblMessagePool.TabIndex = 3;
            lblMessagePool.Text = "Message Pool";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(590, 43);
            label1.Name = "label1";
            label1.Size = new Size(142, 26);
            label1.TabIndex = 4;
            label1.Text = "Message Type";
            // 
            // cmbTypes
            // 
            cmbTypes.FormattingEnabled = true;
            cmbTypes.Items.AddRange(new object[] { "News", "Educational", "Entertainment", "Advertising", "Urgent" });
            cmbTypes.Location = new Point(581, 81);
            cmbTypes.Name = "cmbTypes";
            cmbTypes.Size = new Size(151, 28);
            cmbTypes.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbTypes);
            Controls.Add(label1);
            Controls.Add(lblMessagePool);
            Controls.Add(rtxtMessagePool);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private TextBox txtMessage;
        private RichTextBox rtxtMessagePool;
        private Label lblMessagePool;
        private Label label1;
        private ComboBox cmbTypes;
    }
}
