namespace MiniCAD.Viewer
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
            button_FitAll = new Button();
            viewerPanel = new Panel();
            textBox_Zoom = new TextBox();
            groupBox1 = new GroupBox();
            button_Reset = new Button();
            button_Apply = new Button();
            button_ZoomOut = new Button();
            button_ZoomIn = new Button();
            label3 = new Label();
            textBox_OffsetY = new TextBox();
            label2 = new Label();
            textBox_OffsetX = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            label7 = new Label();
            textBox_dxfPath = new TextBox();
            button_dxfBrower = new Button();
            button_OpenDxf = new Button();
            label4 = new Label();
            label5 = new Label();
            groupBox3 = new GroupBox();
            label24 = new Label();
            label23 = new Label();
            label22 = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            Num_Circle = new Label();
            Num_Line = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label6 = new Label();
            openFileDialog1 = new OpenFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // button_FitAll
            // 
            button_FitAll.Location = new Point(92, 105);
            button_FitAll.Name = "button_FitAll";
            button_FitAll.Size = new Size(60, 23);
            button_FitAll.TabIndex = 0;
            button_FitAll.Text = "Fit All";
            button_FitAll.UseVisualStyleBackColor = true;
            button_FitAll.Click += button_FitAll_Click;
            // 
            // viewerPanel
            // 
            viewerPanel.BackColor = Color.Silver;
            viewerPanel.BorderStyle = BorderStyle.FixedSingle;
            viewerPanel.Location = new Point(12, 142);
            viewerPanel.Name = "viewerPanel";
            viewerPanel.Size = new Size(800, 500);
            viewerPanel.TabIndex = 1;
            // 
            // textBox_Zoom
            // 
            textBox_Zoom.Location = new Point(71, 18);
            textBox_Zoom.Name = "textBox_Zoom";
            textBox_Zoom.Size = new Size(60, 23);
            textBox_Zoom.TabIndex = 2;
            textBox_Zoom.Text = "1.0";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button_Reset);
            groupBox1.Controls.Add(button_Apply);
            groupBox1.Controls.Add(button_ZoomOut);
            groupBox1.Controls.Add(button_ZoomIn);
            groupBox1.Controls.Add(button_FitAll);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textBox_OffsetY);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox_OffsetX);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox_Zoom);
            groupBox1.Location = new Point(355, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(231, 134);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Camera";
            // 
            // button_Reset
            // 
            button_Reset.Location = new Point(26, 105);
            button_Reset.Name = "button_Reset";
            button_Reset.Size = new Size(60, 23);
            button_Reset.TabIndex = 10;
            button_Reset.Text = "Reset";
            button_Reset.UseVisualStyleBackColor = true;
            button_Reset.Click += button_Reset_Click;
            // 
            // button_Apply
            // 
            button_Apply.Location = new Point(157, 105);
            button_Apply.Name = "button_Apply";
            button_Apply.Size = new Size(60, 23);
            button_Apply.TabIndex = 9;
            button_Apply.Text = "Apply";
            button_Apply.UseVisualStyleBackColor = true;
            button_Apply.Click += button_Apply_Click;
            // 
            // button_ZoomOut
            // 
            button_ZoomOut.Location = new Point(177, 17);
            button_ZoomOut.Name = "button_ZoomOut";
            button_ZoomOut.Size = new Size(40, 23);
            button_ZoomOut.TabIndex = 8;
            button_ZoomOut.Text = "Out";
            button_ZoomOut.UseVisualStyleBackColor = true;
            button_ZoomOut.Click += button_ZoomOut_Click;
            // 
            // button_ZoomIn
            // 
            button_ZoomIn.Location = new Point(137, 17);
            button_ZoomIn.Name = "button_ZoomIn";
            button_ZoomIn.Size = new Size(40, 23);
            button_ZoomIn.TabIndex = 4;
            button_ZoomIn.Text = "In";
            button_ZoomIn.UseVisualStyleBackColor = true;
            button_ZoomIn.Click += button_ZoomIn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 76);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 7;
            label3.Text = "Offset Y";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // textBox_OffsetY
            // 
            textBox_OffsetY.Location = new Point(71, 73);
            textBox_OffsetY.Name = "textBox_OffsetY";
            textBox_OffsetY.Size = new Size(60, 23);
            textBox_OffsetY.TabIndex = 6;
            textBox_OffsetY.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 49);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 5;
            label2.Text = "Offset X";
            label2.TextAlign = ContentAlignment.TopRight;
            // 
            // textBox_OffsetX
            // 
            textBox_OffsetX.Location = new Point(71, 46);
            textBox_OffsetX.Name = "textBox_OffsetX";
            textBox_OffsetX.Size = new Size(60, 23);
            textBox_OffsetX.TabIndex = 4;
            textBox_OffsetX.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 21);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 3;
            label1.Text = "Zoom";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(textBox_dxfPath);
            groupBox2.Controls.Add(button_dxfBrower);
            groupBox2.Controls.Add(button_OpenDxf);
            groupBox2.Location = new Point(12, 2);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(337, 134);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Load";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 23);
            label7.Name = "label7";
            label7.Size = new Size(100, 15);
            label7.TabIndex = 0;
            label7.Text = "Select .dxf to load";
            // 
            // textBox_dxfPath
            // 
            textBox_dxfPath.Location = new Point(10, 41);
            textBox_dxfPath.Name = "textBox_dxfPath";
            textBox_dxfPath.Size = new Size(290, 23);
            textBox_dxfPath.TabIndex = 0;
            // 
            // button_dxfBrower
            // 
            button_dxfBrower.Location = new Point(302, 41);
            button_dxfBrower.Name = "button_dxfBrower";
            button_dxfBrower.Size = new Size(25, 23);
            button_dxfBrower.TabIndex = 11;
            button_dxfBrower.Text = "...";
            button_dxfBrower.UseVisualStyleBackColor = true;
            button_dxfBrower.Click += button_dxfBrower_Click;
            // 
            // button_OpenDxf
            // 
            button_OpenDxf.Location = new Point(10, 72);
            button_OpenDxf.Name = "button_OpenDxf";
            button_OpenDxf.Size = new Size(317, 23);
            button_OpenDxf.TabIndex = 9;
            button_OpenDxf.Text = "Open .dxf";
            button_OpenDxf.UseVisualStyleBackColor = true;
            button_OpenDxf.Click += button_OpenDxf_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 19);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 5;
            label4.Text = "Lines";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 35);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 10;
            label5.Text = "Circles";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label24);
            groupBox3.Controls.Add(label23);
            groupBox3.Controls.Add(label22);
            groupBox3.Controls.Add(label21);
            groupBox3.Controls.Add(label20);
            groupBox3.Controls.Add(label19);
            groupBox3.Controls.Add(label18);
            groupBox3.Controls.Add(label17);
            groupBox3.Controls.Add(label16);
            groupBox3.Controls.Add(Num_Circle);
            groupBox3.Controls.Add(Num_Line);
            groupBox3.Controls.Add(label15);
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(label5);
            groupBox3.Location = new Point(592, 2);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(220, 134);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Entities";
            // 
            // label24
            // 
            label24.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label24.Location = new Point(122, 80);
            label24.Name = "label24";
            label24.Size = new Size(20, 15);
            label24.TabIndex = 30;
            label24.Text = "0";
            // 
            // label23
            // 
            label23.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label23.Location = new Point(122, 66);
            label23.Name = "label23";
            label23.Size = new Size(20, 15);
            label23.TabIndex = 29;
            label23.Text = "0";
            // 
            // label22
            // 
            label22.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label22.Location = new Point(122, 51);
            label22.Name = "label22";
            label22.Size = new Size(20, 15);
            label22.TabIndex = 28;
            label22.Text = "0";
            // 
            // label21
            // 
            label21.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label21.Location = new Point(122, 35);
            label21.Name = "label21";
            label21.Size = new Size(20, 15);
            label21.TabIndex = 27;
            label21.Text = "0";
            // 
            // label20
            // 
            label20.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label20.Location = new Point(122, 20);
            label20.Name = "label20";
            label20.Size = new Size(20, 15);
            label20.TabIndex = 26;
            label20.Text = "0";
            // 
            // label19
            // 
            label19.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label19.Location = new Point(12, 96);
            label19.Name = "label19";
            label19.Size = new Size(20, 15);
            label19.TabIndex = 25;
            label19.Text = "0";
            // 
            // label18
            // 
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.Location = new Point(12, 81);
            label18.Name = "label18";
            label18.Size = new Size(20, 15);
            label18.TabIndex = 24;
            label18.Text = "0";
            // 
            // label17
            // 
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.Location = new Point(12, 66);
            label17.Name = "label17";
            label17.Size = new Size(20, 15);
            label17.TabIndex = 23;
            label17.Text = "0";
            // 
            // label16
            // 
            label16.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.Location = new Point(12, 51);
            label16.Name = "label16";
            label16.Size = new Size(20, 15);
            label16.TabIndex = 22;
            label16.Text = "0";
            // 
            // Num_Circle
            // 
            Num_Circle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Num_Circle.Location = new Point(12, 35);
            Num_Circle.Name = "Num_Circle";
            Num_Circle.Size = new Size(20, 15);
            Num_Circle.TabIndex = 21;
            Num_Circle.Text = "0";
            // 
            // Num_Line
            // 
            Num_Line.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Num_Line.Location = new Point(12, 19);
            Num_Line.Name = "Num_Line";
            Num_Line.Size = new Size(20, 15);
            Num_Line.TabIndex = 20;
            Num_Line.Text = "0";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(148, 81);
            label15.Name = "label15";
            label15.Size = new Size(36, 15);
            label15.TabIndex = 19;
            label15.Text = "Faces";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(148, 66);
            label14.Name = "label14";
            label14.Size = new Size(47, 15);
            label14.TabIndex = 18;
            label14.Text = "Meshes";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(148, 51);
            label13.Name = "label13";
            label13.Size = new Size(49, 15);
            label13.TabIndex = 17;
            label13.Text = "Vertexes";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(148, 35);
            label12.Name = "label12";
            label12.Size = new Size(45, 15);
            label12.TabIndex = 16;
            label12.Text = "Ellipses";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(148, 19);
            label11.Name = "label11";
            label11.Size = new Size(44, 15);
            label11.TabIndex = 15;
            label11.Text = "Splines";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(33, 96);
            label10.Name = "label10";
            label10.Size = new Size(56, 15);
            label10.TabIndex = 14;
            label10.Text = "Polygons";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(33, 81);
            label9.Name = "label9";
            label9.Size = new Size(54, 15);
            label9.TabIndex = 13;
            label9.Text = "Polylines";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(33, 66);
            label8.Name = "label8";
            label8.Size = new Size(40, 15);
            label8.TabIndex = 12;
            label8.Text = "Points";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 51);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 11;
            label6.Text = "Triangles";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(824, 651);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(viewerPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "Form1";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "MiniCAD";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button_FitAll;
        private Panel viewerPanel;
        private TextBox textBox_Zoom;
        private GroupBox groupBox1;
        private Label label1;
        private Label label3;
        private TextBox textBox_OffsetY;
        private Label label2;
        private TextBox textBox_OffsetX;
        private Button button_ZoomOut;
        private Button button_ZoomIn;
        private GroupBox groupBox2;
        private Button button_OpenDxf;
        private Label label5;
        private Label label4;
        private TextBox textBox_dxfPath;
        private Button button_dxfBrower;
        private GroupBox groupBox3;
        private Label label6;
        private OpenFileDialog openFileDialog1;
        private Button button_Apply;
        private Label label7;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label Num_Line;
        private Label label24;
        private Label label23;
        private Label label22;
        private Label label21;
        private Label label20;
        private Label label19;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label Num_Circle;
        private Button button_Reset;
    }
}
