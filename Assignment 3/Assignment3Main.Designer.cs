namespace Assignment_3
{
    partial class Assignment3Main
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnDeal = new Button();
            btnSave = new Button();
            btnLoad = new Button();
            chkKeep1 = new CheckBox();
            chkKeep2 = new CheckBox();
            chkKeep3 = new CheckBox();
            chkKeep4 = new CheckBox();
            chkKeep5 = new CheckBox();
            pic1 = new PictureBox();
            pic2 = new PictureBox();
            pic3 = new PictureBox();
            pic4 = new PictureBox();
            pic5 = new PictureBox();
            imlCard = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)pic1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pic5).BeginInit();
            SuspendLayout();
            // 
            // btnDeal
            // 
            btnDeal.Location = new Point(12, 40);
            btnDeal.Name = "btnDeal";
            btnDeal.Size = new Size(149, 60);
            btnDeal.TabIndex = 0;
            btnDeal.Text = "&Deal";
            btnDeal.UseVisualStyleBackColor = true;
            btnDeal.Click += btnDeal_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(499, 40);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(132, 60);
            btnSave.TabIndex = 1;
            btnSave.Text = "&Save Hand";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(653, 40);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(135, 60);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "&Load Hand";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // chkKeep1
            // 
            chkKeep1.Location = new Point(12, 186);
            chkKeep1.Name = "chkKeep1";
            chkKeep1.Size = new Size(104, 24);
            chkKeep1.TabIndex = 5;
            chkKeep1.Text = "Keep &1";
            // 
            // chkKeep2
            // 
            chkKeep2.Location = new Point(174, 186);
            chkKeep2.Name = "chkKeep2";
            chkKeep2.Size = new Size(104, 24);
            chkKeep2.TabIndex = 6;
            chkKeep2.Text = "Keep &2";
            // 
            // chkKeep3
            // 
            chkKeep3.Location = new Point(336, 186);
            chkKeep3.Name = "chkKeep3";
            chkKeep3.Size = new Size(104, 24);
            chkKeep3.TabIndex = 7;
            chkKeep3.Text = "Keep &3";
            // 
            // chkKeep4
            // 
            chkKeep4.Location = new Point(506, 186);
            chkKeep4.Name = "chkKeep4";
            chkKeep4.Size = new Size(104, 24);
            chkKeep4.TabIndex = 8;
            chkKeep4.Text = "Keep &4";
            // 
            // chkKeep5
            // 
            chkKeep5.Location = new Point(663, 186);
            chkKeep5.Name = "chkKeep5";
            chkKeep5.Size = new Size(104, 24);
            chkKeep5.TabIndex = 9;
            chkKeep5.Text = "Keep &5";
            // 
            // pic1
            // 
            pic1.Location = new Point(12, 216);
            pic1.Name = "pic1";
            pic1.Size = new Size(104, 203);
            pic1.TabIndex = 0;
            pic1.TabStop = false;
            // 
            // pic2
            // 
            pic2.Location = new Point(174, 216);
            pic2.Name = "pic2";
            pic2.Size = new Size(104, 203);
            pic2.TabIndex = 1;
            pic2.TabStop = false;
            // 
            // pic3
            // 
            pic3.Location = new Point(336, 216);
            pic3.Name = "pic3";
            pic3.Size = new Size(104, 203);
            pic3.TabIndex = 2;
            pic3.TabStop = false;
            // 
            // pic4
            // 
            pic4.Location = new Point(506, 216);
            pic4.Name = "pic4";
            pic4.Size = new Size(104, 203);
            pic4.TabIndex = 3;
            pic4.TabStop = false;
            // 
            // pic5
            // 
            pic5.Location = new Point(663, 216);
            pic5.Name = "pic5";
            pic5.Size = new Size(104, 203);
            pic5.TabIndex = 4;
            pic5.TabStop = false;
            // 
            // imlCard
            // 
            imlCard.ColorDepth = ColorDepth.Depth32Bit;
            imlCard.ImageSize = new Size(100, 200);
            imlCard.TransparentColor = Color.Transparent;
            // 
            // Assignment3Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pic1);
            Controls.Add(pic2);
            Controls.Add(pic3);
            Controls.Add(pic4);
            Controls.Add(pic5);
            Controls.Add(chkKeep1);
            Controls.Add(chkKeep2);
            Controls.Add(chkKeep3);
            Controls.Add(chkKeep4);
            Controls.Add(chkKeep5);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(btnDeal);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Assignment3Main";
            Text = "Assignment3Main";
            ((System.ComponentModel.ISupportInitialize)pic1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pic5).EndInit();
            ResumeLayout(false);
        }

        private Button btnDeal;
        private Button btnSave;
        private Button btnLoad;

        private CheckBox chkKeep1;
        private CheckBox chkKeep2;
        private CheckBox chkKeep3;
        private CheckBox chkKeep4;
        private CheckBox chkKeep5;

        private PictureBox pic1;
        private PictureBox pic2;
        private PictureBox pic3;
        private PictureBox pic4;
        private PictureBox pic5;

        private ImageList imlCard;
    }
}
