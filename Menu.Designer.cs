namespace FindingIIF
{
    partial class Menu
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.start_up = new System.Windows.Forms.Button();
            this.menu_panel = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.thickness_line_box = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.square_label_x = new System.Windows.Forms.Label();
            this.textBox_X = new System.Windows.Forms.TextBox();
            this.textBox_Y = new System.Windows.Forms.TextBox();
            this.button_color_line = new System.Windows.Forms.Button();
            this.button_scale_graph = new System.Windows.Forms.Button();
            this.button_thickness_line = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label_color_line_visual = new System.Windows.Forms.Label();
            this.start_up_panel = new System.Windows.Forms.Panel();
            this.info_panel = new System.Windows.Forms.Panel();
            this.info_label_menu = new System.Windows.Forms.Label();
            this.menu_panel.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.start_up_panel.SuspendLayout();
            this.info_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // start_up
            // 
            this.start_up.AutoSize = true;
            this.start_up.BackColor = System.Drawing.Color.SteelBlue;
            this.start_up.Dock = System.Windows.Forms.DockStyle.Fill;
            this.start_up.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.start_up.FlatAppearance.BorderSize = 0;
            this.start_up.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.start_up.Font = new System.Drawing.Font("Franklin Gothic Book", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.start_up.ForeColor = System.Drawing.Color.GhostWhite;
            this.start_up.Location = new System.Drawing.Point(0, 0);
            this.start_up.Name = "start_up";
            this.start_up.Size = new System.Drawing.Size(295, 54);
            this.start_up.TabIndex = 1;
            this.start_up.Text = "Выбрать";
            this.start_up.UseVisualStyleBackColor = false;
            this.start_up.Click += new System.EventHandler(this.start_up_Click);
            // 
            // menu_panel
            // 
            this.menu_panel.AutoSize = true;
            this.menu_panel.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.menu_panel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.menu_panel.Controls.Add(this.panel5);
            this.menu_panel.Controls.Add(this.label3);
            this.menu_panel.Controls.Add(this.label2);
            this.menu_panel.Controls.Add(this.panel2);
            this.menu_panel.Controls.Add(this.button_color_line);
            this.menu_panel.Controls.Add(this.button_scale_graph);
            this.menu_panel.Controls.Add(this.button_thickness_line);
            this.menu_panel.Controls.Add(this.panel1);
            this.menu_panel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.menu_panel.Location = new System.Drawing.Point(12, 12);
            this.menu_panel.Name = "menu_panel";
            this.menu_panel.Size = new System.Drawing.Size(337, 219);
            this.menu_panel.TabIndex = 8;
            // 
            // panel5
            // 
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel5.Controls.Add(this.thickness_line_box);
            this.panel5.Location = new System.Drawing.Point(170, 82);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(112, 26);
            this.panel5.TabIndex = 12;
            // 
            // thickness_line_box
            // 
            this.thickness_line_box.BackColor = System.Drawing.SystemColors.Info;
            this.thickness_line_box.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thickness_line_box.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.thickness_line_box.Location = new System.Drawing.Point(0, 0);
            this.thickness_line_box.Name = "thickness_line_box";
            this.thickness_line_box.Size = new System.Drawing.Size(108, 26);
            this.thickness_line_box.TabIndex = 3;
            this.thickness_line_box.Text = "3";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Franklin Gothic Book", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(19, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 16);
            this.label3.TabIndex = 12;
            this.label3.Text = "График:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Franklin Gothic Book", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(19, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 16);
            this.label2.TabIndex = 11;
            this.label2.Text = "График функции:";
            // 
            // panel2
            // 
            this.panel2.AutoSize = true;
            this.panel2.BackColor = System.Drawing.SystemColors.Info;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.square_label_x);
            this.panel2.Controls.Add(this.textBox_X);
            this.panel2.Controls.Add(this.textBox_Y);
            this.panel2.Location = new System.Drawing.Point(190, 136);
            this.panel2.Name = "panel2";
            this.panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel2.Size = new System.Drawing.Size(114, 57);
            this.panel2.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(19, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Y           X";
            // 
            // square_label_x
            // 
            this.square_label_x.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.square_label_x.AutoSize = true;
            this.square_label_x.BackColor = System.Drawing.Color.Transparent;
            this.square_label_x.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.square_label_x.Location = new System.Drawing.Point(48, 30);
            this.square_label_x.Name = "square_label_x";
            this.square_label_x.Size = new System.Drawing.Size(16, 20);
            this.square_label_x.TabIndex = 7;
            this.square_label_x.Text = "x";
            // 
            // textBox_X
            // 
            this.textBox_X.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_X.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_X.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_X.Location = new System.Drawing.Point(70, 23);
            this.textBox_X.Name = "textBox_X";
            this.textBox_X.Size = new System.Drawing.Size(25, 26);
            this.textBox_X.TabIndex = 6;
            this.textBox_X.Text = "11";
            // 
            // textBox_Y
            // 
            this.textBox_Y.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.textBox_Y.BackColor = System.Drawing.SystemColors.Info;
            this.textBox_Y.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.textBox_Y.Location = new System.Drawing.Point(17, 23);
            this.textBox_Y.Name = "textBox_Y";
            this.textBox_Y.Size = new System.Drawing.Size(25, 26);
            this.textBox_Y.TabIndex = 5;
            this.textBox_Y.Text = "11";
            // 
            // button_color_line
            // 
            this.button_color_line.AutoSize = true;
            this.button_color_line.BackColor = System.Drawing.Color.SteelBlue;
            this.button_color_line.FlatAppearance.BorderSize = 0;
            this.button_color_line.Font = new System.Drawing.Font("Franklin Gothic Book", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_color_line.ForeColor = System.Drawing.Color.GhostWhite;
            this.button_color_line.Location = new System.Drawing.Point(19, 27);
            this.button_color_line.Name = "button_color_line";
            this.button_color_line.Size = new System.Drawing.Size(116, 42);
            this.button_color_line.TabIndex = 0;
            this.button_color_line.Text = "Цвет";
            this.button_color_line.UseVisualStyleBackColor = false;
            this.button_color_line.Click += new System.EventHandler(this.button_color_line_Click);
            // 
            // button_scale_graph
            // 
            this.button_scale_graph.AutoSize = true;
            this.button_scale_graph.BackColor = System.Drawing.Color.SteelBlue;
            this.button_scale_graph.FlatAppearance.BorderSize = 0;
            this.button_scale_graph.Font = new System.Drawing.Font("Franklin Gothic Book", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_scale_graph.ForeColor = System.Drawing.Color.GhostWhite;
            this.button_scale_graph.Location = new System.Drawing.Point(19, 144);
            this.button_scale_graph.Name = "button_scale_graph";
            this.button_scale_graph.Size = new System.Drawing.Size(165, 49);
            this.button_scale_graph.TabIndex = 4;
            this.button_scale_graph.Text = "Масштабирование";
            this.button_scale_graph.UseVisualStyleBackColor = false;
            this.button_scale_graph.Click += new System.EventHandler(this.button_scale_graph_Click);
            // 
            // button_thickness_line
            // 
            this.button_thickness_line.AutoSize = true;
            this.button_thickness_line.BackColor = System.Drawing.Color.SteelBlue;
            this.button_thickness_line.FlatAppearance.BorderSize = 0;
            this.button_thickness_line.Font = new System.Drawing.Font("Franklin Gothic Book", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_thickness_line.ForeColor = System.Drawing.Color.GhostWhite;
            this.button_thickness_line.Location = new System.Drawing.Point(19, 75);
            this.button_thickness_line.Name = "button_thickness_line";
            this.button_thickness_line.Size = new System.Drawing.Size(145, 42);
            this.button_thickness_line.TabIndex = 2;
            this.button_thickness_line.Text = "Выбор толщины";
            this.button_thickness_line.UseVisualStyleBackColor = false;
            this.button_thickness_line.Click += new System.EventHandler(this.button_thickness_line_Click);
            // 
            // panel1
            // 
            this.panel1.AutoSize = true;
            this.panel1.BackColor = System.Drawing.SystemColors.Info;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label_color_line_visual);
            this.panel1.Location = new System.Drawing.Point(141, 27);
            this.panel1.Name = "panel1";
            this.panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel1.Size = new System.Drawing.Size(163, 42);
            this.panel1.TabIndex = 10;
            // 
            // label_color_line_visual
            // 
            this.label_color_line_visual.AutoSize = true;
            this.label_color_line_visual.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_color_line_visual.ForeColor = System.Drawing.Color.Black;
            this.label_color_line_visual.Location = new System.Drawing.Point(13, -4);
            this.label_color_line_visual.Name = "label_color_line_visual";
            this.label_color_line_visual.Size = new System.Drawing.Size(133, 42);
            this.label_color_line_visual.TabIndex = 1;
            this.label_color_line_visual.Text = "—————";
            this.label_color_line_visual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // start_up_panel
            // 
            this.start_up_panel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.start_up_panel.AutoSize = true;
            this.start_up_panel.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.start_up_panel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.start_up_panel.Controls.Add(this.start_up);
            this.start_up_panel.Location = new System.Drawing.Point(364, 173);
            this.start_up_panel.Name = "start_up_panel";
            this.start_up_panel.Size = new System.Drawing.Size(299, 58);
            this.start_up_panel.TabIndex = 9;
            // 
            // info_panel
            // 
            this.info_panel.AutoSize = true;
            this.info_panel.BackColor = System.Drawing.SystemColors.Info;
            this.info_panel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.info_panel.Controls.Add(this.info_label_menu);
            this.info_panel.Location = new System.Drawing.Point(364, 12);
            this.info_panel.Name = "info_panel";
            this.info_panel.Size = new System.Drawing.Size(299, 134);
            this.info_panel.TabIndex = 9;
            // 
            // info_label_menu
            // 
            this.info_label_menu.AutoSize = true;
            this.info_label_menu.BackColor = System.Drawing.Color.Transparent;
            this.info_label_menu.Font = new System.Drawing.Font("Franklin Gothic Book", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.info_label_menu.Location = new System.Drawing.Point(3, 2);
            this.info_label_menu.Name = "info_label_menu";
            this.info_label_menu.Size = new System.Drawing.Size(288, 128);
            this.info_label_menu.TabIndex = 0;
            this.info_label_menu.Text = resources.GetString("info_label_menu.Text");
            this.info_label_menu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Menu
            // 
            this.AccessibleDescription = "";
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(675, 245);
            this.Controls.Add(this.info_panel);
            this.Controls.Add(this.start_up_panel);
            this.Controls.Add(this.menu_panel);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Меню (FindingIIF)";
            this.menu_panel.ResumeLayout(false);
            this.menu_panel.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.start_up_panel.ResumeLayout(false);
            this.start_up_panel.PerformLayout();
            this.info_panel.ResumeLayout(false);
            this.info_panel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button start_up;
        private System.Windows.Forms.Panel menu_panel;
        private System.Windows.Forms.Panel start_up_panel;
        private System.Windows.Forms.Panel info_panel;
        private System.Windows.Forms.Label info_label_menu;
        private System.Windows.Forms.Button button_color_line;
        private System.Windows.Forms.Label label_color_line_visual;
        private System.Windows.Forms.TextBox thickness_line_box;
        private System.Windows.Forms.Button button_thickness_line;
        private System.Windows.Forms.TextBox textBox_X;
        private System.Windows.Forms.TextBox textBox_Y;
        private System.Windows.Forms.Button button_scale_graph;
        private System.Windows.Forms.Label square_label_x;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel5;
    }
}

