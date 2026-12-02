namespace StockPilot.UI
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
            btnTestConnection_Click = new Button();
            SuspendLayout();
            // 
            // btnTestConnection_Click
            // 
            btnTestConnection_Click.Location = new Point(215, 175);
            btnTestConnection_Click.Name = "btnTestConnection_Click";
            btnTestConnection_Click.Size = new Size(188, 61);
            btnTestConnection_Click.TabIndex = 0;
            btnTestConnection_Click.Text = "sql bağlantısı";
            btnTestConnection_Click.UseVisualStyleBackColor = true;
            btnTestConnection_Click.Click += btnTestConnection_Click_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTestConnection_Click);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button btnTestConnection_Click;
    }
}
