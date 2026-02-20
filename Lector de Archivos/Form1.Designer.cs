namespace Lector_de_Archivos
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
            components = new System.ComponentModel.Container();
            btn1 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            listBox1 = new ListBox();
            btnPlay = new Button();
            btnPause = new Button();
            btn3 = new Button();
            textBox1 = new TextBox();
            trackBar = new TrackBar();
            trackBar1 = new TrackBar();
            txtVol = new TextBox();
            ((System.ComponentModel.ISupportInitialize)trackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // btn1
            // 
            btn1.Location = new Point(12, 26);
            btn1.Name = "btn1";
            btn1.Size = new Size(94, 29);
            btn1.TabIndex = 1;
            btn1.Text = "Open";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(153, 26);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(1287, 344);
            listBox1.TabIndex = 3;
            listBox1.DoubleClick += listBox1_DoubleClick;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(478, 445);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(94, 29);
            btnPlay.TabIndex = 4;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPause
            // 
            btnPause.Location = new Point(713, 445);
            btnPause.Name = "btnPause";
            btnPause.Size = new Size(94, 29);
            btnPause.TabIndex = 5;
            btnPause.Text = "Pause";
            btnPause.UseVisualStyleBackColor = true;
            btnPause.Click += btnPause_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(931, 445);
            btn3.Name = "btn3";
            btn3.Size = new Size(94, 29);
            btn3.TabIndex = 6;
            btn3.Text = "Stop";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btnStop_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 445);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(449, 78);
            textBox1.TabIndex = 7;
            // 
            // trackBar
            // 
            trackBar.Location = new Point(478, 494);
            trackBar.Name = "trackBar";
            trackBar.Size = new Size(526, 56);
            trackBar.TabIndex = 8;
            trackBar.Scroll += trackBar_Scroll;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(1117, 467);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(274, 56);
            trackBar1.TabIndex = 9;
            trackBar1.Value = 50;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // txtVol
            // 
            txtVol.Location = new Point(1204, 412);
            txtVol.Name = "txtVol";
            txtVol.Size = new Size(111, 27);
            txtVol.TabIndex = 10;
            txtVol.Text = "Volumen:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1490, 716);
            Controls.Add(txtVol);
            Controls.Add(trackBar1);
            Controls.Add(trackBar);
            Controls.Add(textBox1);
            Controls.Add(btn3);
            Controls.Add(btnPause);
            Controls.Add(btnPlay);
            Controls.Add(listBox1);
            Controls.Add(btn1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)trackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn1;
        private System.Windows.Forms.Timer timer1;
        private ListBox listBox1;
        private Button btnPlay;
        private Button btnPause;
        private Button btn3;
        private TextBox textBox1;
        private TrackBar trackBar;
        private TrackBar trackBar1;
        private TextBox txtVol;
    }
}
