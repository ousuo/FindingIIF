namespace FindingIIF
{
    partial class FindingIIF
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindingIIF));
            this.control_panel = new System.Windows.Forms.Panel();
            this.paint_function_to_textBox = new System.Windows.Forms.Button();
            this.clear_graph_button = new System.Windows.Forms.Button();
            this.add_graph_button = new System.Windows.Forms.Button();
            this.graph_panel = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.function_textBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_list_functions = new System.Windows.Forms.Panel();
            this.label_list_functions = new System.Windows.Forms.Label();
            this.list_functions = new System.Windows.Forms.ListBox();
            this.control_panel.SuspendLayout();
            this.graph_panel.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel_list_functions.SuspendLayout();
            this.SuspendLayout();
            // 
            // control_panel
            // 
            this.control_panel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.control_panel.AutoSize = true;
            this.control_panel.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.control_panel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.control_panel.Controls.Add(this.paint_function_to_textBox);
            this.control_panel.Controls.Add(this.clear_graph_button);
            this.control_panel.Controls.Add(this.add_graph_button);
            this.control_panel.Location = new System.Drawing.Point(12, 14);
            this.control_panel.Name = "control_panel";
            this.control_panel.Size = new System.Drawing.Size(1131, 132);
            this.control_panel.TabIndex = 6;
            // 
            // paint_function_to_textBox
            // 
            this.paint_function_to_textBox.AutoSize = true;
            this.paint_function_to_textBox.BackColor = System.Drawing.Color.SteelBlue;
            this.paint_function_to_textBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.paint_function_to_textBox.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.paint_function_to_textBox.FlatAppearance.BorderSize = 0;
            this.paint_function_to_textBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.paint_function_to_textBox.Font = new System.Drawing.Font("Franklin Gothic Book", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.paint_function_to_textBox.ForeColor = System.Drawing.Color.GhostWhite;
            this.paint_function_to_textBox.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.paint_function_to_textBox.Location = new System.Drawing.Point(0, 84);
            this.paint_function_to_textBox.Name = "paint_function_to_textBox";
            this.paint_function_to_textBox.Size = new System.Drawing.Size(1127, 44);
            this.paint_function_to_textBox.TabIndex = 2;
            this.paint_function_to_textBox.Text = "Нарисовать";
            this.paint_function_to_textBox.UseVisualStyleBackColor = false;
            this.paint_function_to_textBox.Click += new System.EventHandler(this.paint_function_to_textBox_Click);
            // 
            // clear_graph_button
            // 
            this.clear_graph_button.AutoSize = true;
            this.clear_graph_button.BackColor = System.Drawing.Color.SteelBlue;
            this.clear_graph_button.Dock = System.Windows.Forms.DockStyle.Top;
            this.clear_graph_button.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.clear_graph_button.FlatAppearance.BorderSize = 0;
            this.clear_graph_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear_graph_button.Font = new System.Drawing.Font("Franklin Gothic Book", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.clear_graph_button.ForeColor = System.Drawing.Color.GhostWhite;
            this.clear_graph_button.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.clear_graph_button.Location = new System.Drawing.Point(0, 40);
            this.clear_graph_button.Name = "clear_graph_button";
            this.clear_graph_button.Size = new System.Drawing.Size(1127, 44);
            this.clear_graph_button.TabIndex = 1;
            this.clear_graph_button.Text = "Очистить график";
            this.clear_graph_button.UseVisualStyleBackColor = false;
            this.clear_graph_button.Click += new System.EventHandler(this.clear_graph_button_Click);
            // 
            // add_graph_button
            // 
            this.add_graph_button.AutoSize = true;
            this.add_graph_button.BackColor = System.Drawing.Color.SteelBlue;
            this.add_graph_button.Dock = System.Windows.Forms.DockStyle.Top;
            this.add_graph_button.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.add_graph_button.FlatAppearance.BorderSize = 0;
            this.add_graph_button.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.add_graph_button.Font = new System.Drawing.Font("Franklin Gothic Book", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.add_graph_button.ForeColor = System.Drawing.Color.GhostWhite;
            this.add_graph_button.Location = new System.Drawing.Point(0, 0);
            this.add_graph_button.Name = "add_graph_button";
            this.add_graph_button.Size = new System.Drawing.Size(1127, 40);
            this.add_graph_button.TabIndex = 0;
            this.add_graph_button.Text = "Открыть функции";
            this.add_graph_button.UseVisualStyleBackColor = false;
            this.add_graph_button.Click += new System.EventHandler(this.add_graph_button_Click);
            // 
            // graph_panel
            // 
            this.graph_panel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.graph_panel.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.graph_panel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.graph_panel.Controls.Add(this.panel1);
            this.graph_panel.Controls.Add(this.panel_list_functions);
            this.graph_panel.Location = new System.Drawing.Point(12, 154);
            this.graph_panel.Name = "graph_panel";
            this.graph_panel.Size = new System.Drawing.Size(1131, 672);
            this.graph_panel.TabIndex = 7;
            this.graph_panel.Paint += new System.Windows.Forms.PaintEventHandler(this.graph_panel_Paint);
            // 
            // panel1
            // 
            this.panel1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel1.AutoSize = true;
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.function_textBox);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(8, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(288, 58);
            this.panel1.TabIndex = 4;
            // 
            // function_textBox
            // 
            this.function_textBox.BackColor = System.Drawing.SystemColors.Info;
            this.function_textBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.function_textBox.Font = new System.Drawing.Font("Franklin Gothic Book", 11.25F);
            this.function_textBox.Location = new System.Drawing.Point(0, 24);
            this.function_textBox.Multiline = true;
            this.function_textBox.Name = "function_textBox";
            this.function_textBox.Size = new System.Drawing.Size(284, 30);
            this.function_textBox.TabIndex = 4;
            this.function_textBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Book", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(3, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Введите свою функцию:";
            // 
            // panel_list_functions
            // 
            this.panel_list_functions.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel_list_functions.AutoSize = true;
            this.panel_list_functions.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel_list_functions.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel_list_functions.Controls.Add(this.label_list_functions);
            this.panel_list_functions.Controls.Add(this.list_functions);
            this.panel_list_functions.Location = new System.Drawing.Point(882, 5);
            this.panel_list_functions.Name = "panel_list_functions";
            this.panel_list_functions.Size = new System.Drawing.Size(237, 92);
            this.panel_list_functions.TabIndex = 0;
            // 
            // label_list_functions
            // 
            this.label_list_functions.AutoSize = true;
            this.label_list_functions.Font = new System.Drawing.Font("Franklin Gothic Book", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label_list_functions.Location = new System.Drawing.Point(3, 5);
            this.label_list_functions.Name = "label_list_functions";
            this.label_list_functions.Size = new System.Drawing.Size(181, 16);
            this.label_list_functions.TabIndex = 3;
            this.label_list_functions.Text = "Выбрите одну из готовых функций:";
            // 
            // list_functions
            // 
            this.list_functions.BackColor = System.Drawing.SystemColors.Info;
            this.list_functions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.list_functions.Font = new System.Drawing.Font("Franklin Gothic Book", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.list_functions.FormattingEnabled = true;
            this.list_functions.ItemHeight = 20;
            this.list_functions.Items.AddRange(new object[] {
            "sin(15) + cos(x)",
            "sin(x) * cos(x)",
            "sin(x) + cos(2x) + 0.5sin(3x)"});
            this.list_functions.Location = new System.Drawing.Point(0, 24);
            this.list_functions.Name = "list_functions";
            this.list_functions.Size = new System.Drawing.Size(233, 64);
            this.list_functions.TabIndex = 2;
            this.list_functions.Tag = "";
            this.list_functions.SelectedIndexChanged += new System.EventHandler(this.list_functions_SelectedIndexChanged);
            // 
            // FindingIIF
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1155, 838);
            this.Controls.Add(this.graph_panel);
            this.Controls.Add(this.control_panel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "FindingIIF";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Нахождение промежутков возрастания функции";
            this.Load += new System.EventHandler(this.FindingIIF_Load);
            this.control_panel.ResumeLayout(false);
            this.control_panel.PerformLayout();
            this.graph_panel.ResumeLayout(false);
            this.graph_panel.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel_list_functions.ResumeLayout(false);
            this.panel_list_functions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel graph_panel;
        private System.Windows.Forms.Panel control_panel;
        private System.Windows.Forms.Button clear_graph_button;
        private System.Windows.Forms.Button add_graph_button;
        private System.Windows.Forms.ListBox list_functions;
        private System.Windows.Forms.Panel panel_list_functions;
        private System.Windows.Forms.Label label_list_functions;
        private System.Windows.Forms.Button paint_function_to_textBox;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox function_textBox;
        private System.Windows.Forms.Label label1;
    }
}