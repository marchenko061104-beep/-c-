using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Soundcloud_c_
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
            comboBox1 = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            progressBar1 = new ProgressBar();
            button4 = new Button();
            comboBox2 = new ComboBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            button5 = new Button();
            button6 = new Button();
            bindingSource1 = new BindingSource(components);
            button7 = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            trackBar1 = new TrackBar();
            button8 = new Button();
            button9 = new Button();
            listBoxPlaylist = new ListBox();
            textBox8 = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(21, 23);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(102, 371);
            button1.Name = "button1";
            button1.Size = new Size(35, 23);
            button1.TabIndex = 1;
            button1.Text = "◀◀";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(156, 371);
            button2.Name = "button2";
            button2.Size = new Size(35, 23);
            button2.TabIndex = 2;
            button2.Text = "■";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(207, 371);
            button3.Name = "button3";
            button3.Size = new Size(35, 23);
            button3.TabIndex = 3;
            button3.Text = "▶▶";
            button3.UseVisualStyleBackColor = true;
            // 
            // progressBar1
            // 
            progressBar1.BackColor = SystemColors.WindowFrame;
            progressBar1.ForeColor = SystemColors.InfoText;
            progressBar1.Location = new Point(102, 353);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(600, 2);
            progressBar1.TabIndex = 4;
            // 
            // button4
            // 
            button4.Location = new Point(782, 353);
            button4.Name = "button4";
            button4.Size = new Size(51, 41);
            button4.TabIndex = 5;
            button4.Text = "Add to Favorites";
            button4.UseVisualStyleBackColor = true;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(222, 23);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 6;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(696, 142);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(22, 23);
            textBox1.TabIndex = 7;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(811, 142);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(22, 23);
            textBox2.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(932, 142);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(22, 23);
            textBox3.TabIndex = 9;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(635, 113);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(83, 23);
            textBox4.TabIndex = 10;
            textBox4.Text = "Favorite tracks";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(750, 113);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(83, 23);
            textBox5.TabIndex = 11;
            textBox5.Text = "Total tracks";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(871, 113);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(83, 23);
            textBox6.TabIndex = 12;
            textBox6.Text = "Total playlists";
            // 
            // button5
            // 
            button5.Location = new Point(853, 353);
            button5.Name = "button5";
            button5.Size = new Size(51, 41);
            button5.TabIndex = 13;
            button5.Text = "Add to Playlist";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(72, 262);
            button6.Name = "button6";
            button6.Size = new Size(81, 48);
            button6.TabIndex = 15;
            button6.Text = "download a song";
            button6.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            button7.Location = new Point(922, 353);
            button7.Name = "button7";
            button7.Size = new Size(51, 41);
            button7.TabIndex = 16;
            button7.Text = "↻";
            button7.UseVisualStyleBackColor = true;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(269, 371);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(85, 45);
            trackBar1.TabIndex = 17;
            // 
            // button8
            // 
            button8.Location = new Point(222, 52);
            button8.Name = "button8";
            button8.Size = new Size(121, 23);
            button8.TabIndex = 18;
            button8.Text = "Create Playlist";
            button8.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Location = new Point(222, 81);
            button9.Name = "button9";
            button9.Size = new Size(121, 23);
            button9.TabIndex = 19;
            button9.Text = "Play Selected";
            button9.UseVisualStyleBackColor = true;
            // 
            // listBoxPlaylist
            // 
            listBoxPlaylist.FormattingEnabled = true;
            listBoxPlaylist.Location = new Point(222, 110);
            listBoxPlaylist.Name = "listBoxPlaylist";
            listBoxPlaylist.Size = new Size(121, 154);
            listBoxPlaylist.TabIndex = 20;
            // 
            // textBox8
            // 
            textBox8.BackColor = SystemColors.InactiveBorder;
            textBox8.Location = new Point(635, 324);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(66, 23);
            textBox8.TabIndex = 22;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(434, 197);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 23;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(997, 429);
            Controls.Add(pictureBox1);
            Controls.Add(textBox8);
            Controls.Add(listBoxPlaylist);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(trackBar1);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(comboBox2);
            Controls.Add(button4);
            Controls.Add(progressBar1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "Form1";
            TransparencyKey = Color.White;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboBox1;
        private Button button1;
        private Button button2;
        private Button button3;
        private ProgressBar progressBar1;
        private Button button4;
        private ComboBox comboBox2;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Button button5;
        private Button button6;
        private BindingSource bindingSource1;
        private Button button7;
        private System.Windows.Forms.Timer timer1;
        private TrackBar trackBar1;
        private Button button8;
        private Button button9;
        private ListBox listBoxPlaylist;
        private TextBox textBox8;
        private PictureBox pictureBox1;
    }
}