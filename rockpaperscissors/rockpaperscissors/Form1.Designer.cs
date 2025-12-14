namespace rockpaperscissors
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.kulbtntas = new System.Windows.Forms.Button();
            this.kulbtnkgt = new System.Windows.Forms.Button();
            this.kulbtnmks = new System.Windows.Forms.Button();
            this.btn_pctas = new System.Windows.Forms.Button();
            this.btn_pckgt = new System.Windows.Forms.Button();
            this.btn_pcmks = new System.Windows.Forms.Button();
            this.lbl_durum = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_pcskor = new System.Windows.Forms.Label();
            this.lbl_kulskor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // kulbtntas
            // 
            this.kulbtntas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kulbtntas.Location = new System.Drawing.Point(50, 50);
            this.kulbtntas.Name = "kulbtntas";
            this.kulbtntas.Size = new System.Drawing.Size(121, 47);
            this.kulbtntas.TabIndex = 0;
            this.kulbtntas.Text = "TAŞ";
            this.kulbtntas.UseVisualStyleBackColor = true;
            this.kulbtntas.Click += new System.EventHandler(this.kulbtntas_Click);
            // 
            // kulbtnkgt
            // 
            this.kulbtnkgt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kulbtnkgt.Location = new System.Drawing.Point(50, 200);
            this.kulbtnkgt.Name = "kulbtnkgt";
            this.kulbtnkgt.Size = new System.Drawing.Size(121, 47);
            this.kulbtnkgt.TabIndex = 0;
            this.kulbtnkgt.Text = "KAĞIT";
            this.kulbtnkgt.UseVisualStyleBackColor = true;
            this.kulbtnkgt.Click += new System.EventHandler(this.kulbtnkgt_Click);
            // 
            // kulbtnmks
            // 
            this.kulbtnmks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.kulbtnmks.Location = new System.Drawing.Point(50, 355);
            this.kulbtnmks.Name = "kulbtnmks";
            this.kulbtnmks.Size = new System.Drawing.Size(121, 47);
            this.kulbtnmks.TabIndex = 0;
            this.kulbtnmks.Text = "MAKAS";
            this.kulbtnmks.UseVisualStyleBackColor = true;
            this.kulbtnmks.Click += new System.EventHandler(this.kulbtnmks_Click_1);
            // 
            // btn_pctas
            // 
            this.btn_pctas.BackColor = System.Drawing.Color.White;
            this.btn_pctas.Enabled = false;
            this.btn_pctas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_pctas.Location = new System.Drawing.Point(630, 50);
            this.btn_pctas.Name = "btn_pctas";
            this.btn_pctas.Size = new System.Drawing.Size(121, 47);
            this.btn_pctas.TabIndex = 0;
            this.btn_pctas.Text = "TAŞ";
            this.btn_pctas.UseVisualStyleBackColor = false;
            this.btn_pctas.Click += new System.EventHandler(this.kulbtntas_Click);
            // 
            // btn_pckgt
            // 
            this.btn_pckgt.BackColor = System.Drawing.Color.White;
            this.btn_pckgt.Enabled = false;
            this.btn_pckgt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_pckgt.Location = new System.Drawing.Point(630, 200);
            this.btn_pckgt.Name = "btn_pckgt";
            this.btn_pckgt.Size = new System.Drawing.Size(121, 47);
            this.btn_pckgt.TabIndex = 0;
            this.btn_pckgt.Text = "KAĞIT";
            this.btn_pckgt.UseVisualStyleBackColor = false;
            this.btn_pckgt.Click += new System.EventHandler(this.kulbtnkgt_Click);
            // 
            // btn_pcmks
            // 
            this.btn_pcmks.BackColor = System.Drawing.Color.White;
            this.btn_pcmks.Enabled = false;
            this.btn_pcmks.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_pcmks.Location = new System.Drawing.Point(630, 355);
            this.btn_pcmks.Name = "btn_pcmks";
            this.btn_pcmks.Size = new System.Drawing.Size(121, 47);
            this.btn_pcmks.TabIndex = 0;
            this.btn_pcmks.Text = "MAKAS";
            this.btn_pcmks.UseVisualStyleBackColor = false;
            // 
            // lbl_durum
            // 
            this.lbl_durum.AutoSize = true;
            this.lbl_durum.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_durum.Location = new System.Drawing.Point(202, 58);
            this.lbl_durum.Name = "lbl_durum";
            this.lbl_durum.Size = new System.Drawing.Size(0, 39);
            this.lbl_durum.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(254, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(184, 39);
            this.label2.TabIndex = 1;
            this.label2.Text = "Bilgisayar :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(254, 249);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(182, 39);
            this.label3.TabIndex = 1;
            this.label3.Text = "Kullanıcı   :";
            // 
            // lbl_pcskor
            // 
            this.lbl_pcskor.AutoSize = true;
            this.lbl_pcskor.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_pcskor.Location = new System.Drawing.Point(444, 200);
            this.lbl_pcskor.Name = "lbl_pcskor";
            this.lbl_pcskor.Size = new System.Drawing.Size(0, 39);
            this.lbl_pcskor.TabIndex = 1;
            // 
            // lbl_kulskor
            // 
            this.lbl_kulskor.AutoSize = true;
            this.lbl_kulskor.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_kulskor.Location = new System.Drawing.Point(444, 249);
            this.lbl_kulskor.Name = "lbl_kulskor";
            this.lbl_kulskor.Size = new System.Drawing.Size(0, 39);
            this.lbl_kulskor.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbl_kulskor);
            this.Controls.Add(this.lbl_pcskor);
            this.Controls.Add(this.lbl_durum);
            this.Controls.Add(this.btn_pcmks);
            this.Controls.Add(this.btn_pckgt);
            this.Controls.Add(this.kulbtnmks);
            this.Controls.Add(this.btn_pctas);
            this.Controls.Add(this.kulbtnkgt);
            this.Controls.Add(this.kulbtntas);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button kulbtntas;
        private System.Windows.Forms.Button kulbtnkgt;
        private System.Windows.Forms.Button kulbtnmks;
        private System.Windows.Forms.Button btn_pctas;
        private System.Windows.Forms.Button btn_pckgt;
        private System.Windows.Forms.Button btn_pcmks;
        private System.Windows.Forms.Label lbl_durum;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbl_pcskor;
        private System.Windows.Forms.Label lbl_kulskor;
    }
}

