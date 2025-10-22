namespace UdpClientProj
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
            connectByIpButton = new Button();
            ServerIpTextBox = new TextBox();
            productsResultTextBox = new TextBox();
            requestDataFromServerButton = new Button();
            productsListBox = new ListBox();
            SuspendLayout();
            // 
            // connectByIpButton
            // 
            connectByIpButton.Location = new Point(642, 52);
            connectByIpButton.Name = "connectByIpButton";
            connectByIpButton.Size = new Size(109, 41);
            connectByIpButton.TabIndex = 0;
            connectByIpButton.Text = "Проверить соединение";
            connectByIpButton.UseVisualStyleBackColor = true;
            connectByIpButton.Click += connectByIpButton_Click_Async;
            // 
            // ServerIpTextBox
            // 
            ServerIpTextBox.Location = new Point(630, 23);
            ServerIpTextBox.Name = "ServerIpTextBox";
            ServerIpTextBox.Size = new Size(135, 23);
            ServerIpTextBox.TabIndex = 1;
            ServerIpTextBox.Text = "127.0.0.1";
            // 
            // productsResultTextBox
            // 
            productsResultTextBox.Location = new Point(22, 12);
            productsResultTextBox.Multiline = true;
            productsResultTextBox.Name = "productsResultTextBox";
            productsResultTextBox.ReadOnly = true;
            productsResultTextBox.Size = new Size(570, 426);
            productsResultTextBox.TabIndex = 2;
            // 
            // requestDataFromServerButton
            // 
            requestDataFromServerButton.Location = new Point(642, 395);
            requestDataFromServerButton.Name = "requestDataFromServerButton";
            requestDataFromServerButton.Size = new Size(109, 43);
            requestDataFromServerButton.TabIndex = 3;
            requestDataFromServerButton.Text = "Получить данные";
            requestDataFromServerButton.UseVisualStyleBackColor = true;
            requestDataFromServerButton.Click += requestDataFromServerButton_Click_Async;
            // 
            // productsListBox
            // 
            productsListBox.FormattingEnabled = true;
            productsListBox.Location = new Point(615, 115);
            productsListBox.Name = "productsListBox";
            productsListBox.SelectionMode = SelectionMode.MultiSimple;
            productsListBox.Size = new Size(173, 274);
            productsListBox.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(productsListBox);
            Controls.Add(requestDataFromServerButton);
            Controls.Add(productsResultTextBox);
            Controls.Add(ServerIpTextBox);
            Controls.Add(connectByIpButton);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button connectByIpButton;
        private TextBox ServerIpTextBox;
        private TextBox productsResultTextBox;
        private Button requestDataFromServerButton;
        private ListBox productsListBox;
    }
}
