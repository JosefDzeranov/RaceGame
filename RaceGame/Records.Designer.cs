namespace Race
{
    partial class Records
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
            resultsdataGridView = new DataGridView();
            UserName = new DataGridViewTextBoxColumn();
            Score = new DataGridViewTextBoxColumn();
            Coins = new DataGridViewTextBoxColumn();
            Time = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)resultsdataGridView).BeginInit();
            SuspendLayout();
            // 
            // resultsdataGridView
            // 
            resultsdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resultsdataGridView.Columns.AddRange(new DataGridViewColumn[] { UserName, Score, Coins, Time });
            resultsdataGridView.Location = new Point(12, 12);
            resultsdataGridView.Name = "resultsdataGridView";
            resultsdataGridView.RowTemplate.Height = 25;
            resultsdataGridView.Size = new Size(443, 415);
            resultsdataGridView.TabIndex = 0;
            // 
            // UserName
            // 
            UserName.HeaderText = "Name";
            UserName.Name = "UserName";
            // 
            // Score
            // 
            Score.HeaderText = "Score";
            Score.Name = "Score";
            // 
            // Coins
            // 
            Coins.HeaderText = "Coins";
            Coins.Name = "Coins";
            // 
            // Time
            // 
            Time.HeaderText = "Date";
            Time.Name = "Time";
            // 
            // Records
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 437);
            Controls.Add(resultsdataGridView);
            Name = "Records";
            Text = "Records";
            Load += Records_Load;
            ((System.ComponentModel.ISupportInitialize)resultsdataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView resultsdataGridView;
        private DataGridViewTextBoxColumn UserName;
        private DataGridViewTextBoxColumn Score;
        private DataGridViewTextBoxColumn Coins;
        private DataGridViewTextBoxColumn Time;
    }
}