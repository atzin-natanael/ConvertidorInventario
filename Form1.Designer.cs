namespace TransformarTxT
{
    partial class Convertidor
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
            openFileDialog1 = new OpenFileDialog();
            btnOpen = new Button();
            saveFileDialog1 = new SaveFileDialog();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnOpen
            // 
            btnOpen.BackColor = SystemColors.ActiveCaption;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Location = new Point(665, 257);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(168, 62);
            btnOpen.TabIndex = 0;
            btnOpen.Text = "Abrir Excel";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            // 
            // Convertidor
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1457, 650);
            Controls.Add(btnOpen);
            Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Convertidor";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Convertidor";
            ResumeLayout(false);
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private Button btnOpen;
        private SaveFileDialog saveFileDialog1;
    }
}
