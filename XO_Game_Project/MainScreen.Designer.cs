namespace XO_Game_Project
{
    partial class MainScreen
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
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.boxO_Winner = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblNumberOfRounds = new System.Windows.Forms.Label();
            this.boxX_Winner = new System.Windows.Forms.Button();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.button5 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ctrlGameField1 = new XO_Game_Project.ctrlGameField();
            this.boxX_RoundWinner = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.boxO_RoundWinner = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.LightGray;
            this.button1.Enabled = false;
            this.button1.Location = new System.Drawing.Point(45, 390);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(720, 1250);
            this.button1.TabIndex = 10;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGray;
            this.button2.Enabled = false;
            this.button2.Location = new System.Drawing.Point(2160, 390);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(720, 1250);
            this.button2.TabIndex = 11;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.Control;
            this.button3.Enabled = false;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(240, 435);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(300, 90);
            this.button3.TabIndex = 12;
            this.button3.Text = "Logs";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.Control;
            this.button4.Enabled = false;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(2385, 435);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(300, 90);
            this.button4.TabIndex = 13;
            this.button4.Text = "State";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.LightGray;
            this.button6.Enabled = false;
            this.button6.Location = new System.Drawing.Point(2010, 45);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(870, 285);
            this.button6.TabIndex = 15;
            this.button6.UseVisualStyleBackColor = false;
            // 
            // boxO_Winner
            // 
            this.boxO_Winner.BackColor = System.Drawing.SystemColors.ControlDark;
            this.boxO_Winner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.boxO_Winner.FlatAppearance.BorderSize = 0;
            this.boxO_Winner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.boxO_Winner.Location = new System.Drawing.Point(1725, 60);
            this.boxO_Winner.Name = "boxO_Winner";
            this.boxO_Winner.Size = new System.Drawing.Size(256, 256);
            this.boxO_Winner.TabIndex = 17;
            this.boxO_Winner.UseVisualStyleBackColor = false;
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(1260, 15);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(406, 191);
            this.lblResult.TabIndex = 18;
            this.lblResult.Text = "X - X";
            // 
            // lblNumberOfRounds
            // 
            this.lblNumberOfRounds.AutoSize = true;
            this.lblNumberOfRounds.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumberOfRounds.Location = new System.Drawing.Point(1320, 210);
            this.lblNumberOfRounds.Name = "lblNumberOfRounds";
            this.lblNumberOfRounds.Size = new System.Drawing.Size(254, 65);
            this.lblNumberOfRounds.TabIndex = 19;
            this.lblNumberOfRounds.Text = "Round X/X";
            // 
            // boxX_Winner
            // 
            this.boxX_Winner.BackColor = System.Drawing.SystemColors.ControlDark;
            this.boxX_Winner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.boxX_Winner.FlatAppearance.BorderSize = 0;
            this.boxX_Winner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.boxX_Winner.Location = new System.Drawing.Point(945, 60);
            this.boxX_Winner.Name = "boxX_Winner";
            this.boxX_Winner.Size = new System.Drawing.Size(256, 256);
            this.boxX_Winner.TabIndex = 16;
            this.boxX_Winner.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.boxX_Winner.UseVisualStyleBackColor = false;
            // 
            // comboBox1
            // 
            this.comboBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBox1.DropDownWidth = 210;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.comboBox1.Items.AddRange(new object[] {
            "Player1",
            "Player2",
            "Player3"});
            this.comboBox1.Location = new System.Drawing.Point(2025, 60);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.comboBox1.Size = new System.Drawing.Size(570, 131);
            this.comboBox1.TabIndex = 20;
            // 
            // comboBox2
            // 
            this.comboBox2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBox2.DropDownWidth = 210;
            this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.comboBox2.Items.AddRange(new object[] {
            "Mohammed",
            "Hussain"});
            this.comboBox2.Location = new System.Drawing.Point(330, 60);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(586, 131);
            this.comboBox2.TabIndex = 21;
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.LightGray;
            this.button5.Enabled = false;
            this.button5.Location = new System.Drawing.Point(45, 45);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(885, 285);
            this.button5.TabIndex = 14;
            this.button5.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.GridColor = System.Drawing.Color.DarkGray;
            this.dataGridView1.Location = new System.Drawing.Point(75, 570);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 92;
            this.dataGridView1.RowTemplate.Height = 37;
            this.dataGridView1.Size = new System.Drawing.Size(660, 915);
            this.dataGridView1.TabIndex = 24;
            // 
            // ctrlGameField1
            // 
            this.ctrlGameField1._TotalRounds = 5;
            this.ctrlGameField1.BackColor = System.Drawing.Color.Silver;
            this.ctrlGameField1.Location = new System.Drawing.Point(840, 390);
            this.ctrlGameField1.Name = "ctrlGameField1";
            this.ctrlGameField1.Size = new System.Drawing.Size(1250, 1427);
            this.ctrlGameField1.TabIndex = 25;
            this.ctrlGameField1.onGameFinshed += new System.Action(this.ctrlGameField1_onGameFinshed);
            this.ctrlGameField1.onRoundFinshed += new System.Action<char>(this.ctrlGameField1_onRoundFinshed);
            this.ctrlGameField1.onGameReset += new System.Action(this.ctrlGameField1_onGameReset);
            // 
            // boxX_RoundWinner
            // 
            this.boxX_RoundWinner.BackColor = System.Drawing.SystemColors.ControlDark;
            this.boxX_RoundWinner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.boxX_RoundWinner.FlatAppearance.BorderSize = 0;
            this.boxX_RoundWinner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.boxX_RoundWinner.Image = global::XO_Game_Project.Properties.Resources.reward;
            this.boxX_RoundWinner.Location = new System.Drawing.Point(960, 60);
            this.boxX_RoundWinner.Name = "boxX_RoundWinner";
            this.boxX_RoundWinner.Size = new System.Drawing.Size(256, 256);
            this.boxX_RoundWinner.TabIndex = 26;
            this.boxX_RoundWinner.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.boxX_RoundWinner.UseVisualStyleBackColor = false;
            this.boxX_RoundWinner.Visible = false;
            // 
            // button10
            // 
            this.button10.BackColor = System.Drawing.SystemColors.Control;
            this.button10.Image = global::XO_Game_Project.Properties.Resources.profile;
            this.button10.Location = new System.Drawing.Point(2610, 60);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(256, 256);
            this.button10.TabIndex = 23;
            this.button10.UseVisualStyleBackColor = false;
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.SystemColors.Control;
            this.button9.Image = global::XO_Game_Project.Properties.Resources.profile;
            this.button9.Location = new System.Drawing.Point(60, 60);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(256, 256);
            this.button9.TabIndex = 22;
            this.button9.UseVisualStyleBackColor = false;
            // 
            // boxO_RoundWinner
            // 
            this.boxO_RoundWinner.BackColor = System.Drawing.SystemColors.ControlDark;
            this.boxO_RoundWinner.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.boxO_RoundWinner.FlatAppearance.BorderSize = 0;
            this.boxO_RoundWinner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.boxO_RoundWinner.Image = global::XO_Game_Project.Properties.Resources.reward;
            this.boxO_RoundWinner.Location = new System.Drawing.Point(1725, 60);
            this.boxO_RoundWinner.Name = "boxO_RoundWinner";
            this.boxO_RoundWinner.Size = new System.Drawing.Size(256, 256);
            this.boxO_RoundWinner.TabIndex = 27;
            this.boxO_RoundWinner.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.boxO_RoundWinner.UseVisualStyleBackColor = false;
            this.boxO_RoundWinner.Visible = false;
            // 
            // MainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.ClientSize = new System.Drawing.Size(2939, 1837);
            this.Controls.Add(this.boxO_RoundWinner);
            this.Controls.Add(this.boxX_RoundWinner);
            this.Controls.Add(this.ctrlGameField1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button10);
            this.Controls.Add(this.button9);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lblNumberOfRounds);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.boxO_Winner);
            this.Controls.Add(this.boxX_Winner);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "MainScreen";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button boxX_Winner;
        private System.Windows.Forms.Button boxO_Winner;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblNumberOfRounds;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.DataGridView dataGridView1;
        private ctrlGameField ctrlGameField1;
        private System.Windows.Forms.Button boxX_RoundWinner;
        private System.Windows.Forms.Button boxO_RoundWinner;
    }
}

