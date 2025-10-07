using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace FindingIIF
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private int count = 0;
        private int color = 0;
        private int thickness_line = 3; // значения по умолч.
        private int scaleByX = 11; // значения по умолч.
        private int scaleByY = 11; // значения по умолч.
        private int font_sizeNum = 8;
        private void button_color_line_Click(object sender, EventArgs e)
        {
            count = (count % 4) + 1;

            switch (count)
            {
                case 1:
                    label_color_line_visual.ForeColor = Color.Brown;
                    color = 1;
                    break;
                case 2:
                    label_color_line_visual.ForeColor = Color.Red;
                    color = 2;
                    break;
                case 3:
                    label_color_line_visual.ForeColor = Color.Green;
                    color = 3;
                    break;
                case 4:
                    label_color_line_visual.ForeColor = Color.Black;
                    color = 4;
                    break;
                default:
                    break;
            }
        }
       
        private void button_thickness_line_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(thickness_line_box.Text, out thickness_line))
            {
                MessageBox.Show("Введите целочисленное значение.", "Толщина линии", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (thickness_line <= 0)
            {
                MessageBox.Show("Толщина линии не может быть меньше или равна нулю \n (0 < T).", "Толщина линии", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MessageBox.Show("Толщина линии не может быть меньше или равна нулю \n (0 < T).", "Толщина линии", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void button_scale_graph_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox_Y.Text, out scaleByY) || !int.TryParse(textBox_X.Text, out scaleByX))
            {
                MessageBox.Show("Введите целочисленное значение.", "Масштабирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            else if (scaleByY < 10 || scaleByX < 10) 
            { 
                MessageBox.Show("Оси не могут быть меньше значения (10).", "Масштабирование", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void start_up_Click(object sender, EventArgs e)
        {
            FindingIIF FindingIIF = new FindingIIF(color, thickness_line, scaleByY, scaleByX, font_sizeNum);
            FindingIIF.Show();
        }
    }
}
