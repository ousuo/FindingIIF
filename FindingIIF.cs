using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using System.Globalization;

namespace FindingIIF
{
    public partial class FindingIIF : Form
    {
        private int colorNum = 0;
        private int thickness_lineNum = 0;
        private int scaleBy_Y = 0;
        private int scaleBy_X = 0;
        private int font_sizeNu = 0;
        public FindingIIF(int color, int thickness_line, int scaleByY, int scaleByX, int font_sizeNum) // Finding the intervals of increasing the function
        {
            InitializeComponent();
            panel_list_functions.Visible = false;

            colorNum = color; // номер цвета, которое получили при выборе в меню
            thickness_lineNum = thickness_line; // толщина линии, которую получили в меню
            scaleBy_Y = scaleByY * 2; // для правильной размерности
            scaleBy_X = scaleByX * 2;
            font_sizeNu = font_sizeNum;
        }

        private Pen PenForFinction = new Pen(Color.Black);
        private void ReturnColor()
        {
            switch (colorNum)
            {
                case 1:
                    PenForFinction.Color = Color.Brown;
                    break;
                case 2:
                    PenForFinction.Color = (Color.Red);
                    break;
                case 3:
                    PenForFinction.Color = (Color.Green);
                    break;
                default:
                    PenForFinction.Color = (Color.Black);
                    break;
            }
        }

        private void FindingIIF_Load(object sender, EventArgs e)
        {
            ToolTip HintsForButtons = new ToolTip(); // подсказки для элементов управления графиком
            HintsForButtons.SetToolTip(add_graph_button, "Выбор 1 функции из 3 для нахождения промежутков возрастания функции");
            HintsForButtons.SetToolTip(clear_graph_button, "Полностью очистить график");
        }

        private void clear_graph_button_Click(object sender, EventArgs e)
        {
            graph_panel.Invalidate();
        }

        private void graph_panel_Paint(object sender, PaintEventArgs e)
        {
            Pen PenForAxas = new Pen(Color.Black);
            using (Graphics flowGraphForAxes = graph_panel.CreateGraphics())
            {
                ReturnColor();
                PenForAxas.Width = 3; // устанавливаем толщину линий thickness_lineNum

                Brush brush = new SolidBrush(Color.Black);
                Font font = new Font("Franklin Gothic Book", font_sizeNu);

                flowGraphForAxes.DrawLine(PenForAxas, 0, graph_panel.Height / 2, graph_panel.Width, graph_panel.Height / 2); // ось X
                flowGraphForAxes.DrawLine(PenForAxas, graph_panel.Width / 2, 0, graph_panel.Width / 2, graph_panel.Height); // ось Y

                int centerX = graph_panel.Width / 2;
                int centerY = graph_panel.Height / 2;

                for (int i = -scaleBy_X; i <= scaleBy_X; i++)
                {
                    if (i == 0) { continue; }
                    int X = centerX + i * (graph_panel.Width / scaleBy_X + 2);
                    flowGraphForAxes.DrawLine(PenForAxas, X, centerY - 3, X, centerY + 3);
                    flowGraphForAxes.DrawString(i.ToString(), font, brush, X - (font_sizeNu - 1), centerY + (font_sizeNu - 1));
                }

                for (int i = -scaleBy_Y; i <= scaleBy_Y; i++)
                {
                    if (i == 0) { continue; }
                    int Y = centerY - i * (graph_panel.Height / scaleBy_Y + 2);
                    flowGraphForAxes.DrawLine(PenForAxas, centerX - 3, Y, centerX + 3, Y);
                    flowGraphForAxes.DrawString(i.ToString(), font, brush, centerX + (font_sizeNu - 1), Y - (font_sizeNu - 1));
                }
            }
        }

        private int count = 0;
        private void add_graph_button_Click(object sender, EventArgs e)
        {
            count = (count % 2) + 1;

            switch (count)
            {
                case 1:
                    panel_list_functions.Visible = true;
                    add_graph_button.Text = "Закрыть функции";
                    break;
                case 2:
                    panel_list_functions.Visible = false;
                    add_graph_button.Text = "Открыть функции";
                break;
            }
        }
           
        private void paint_function_to_textBox_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(function_textBox.Text))
            {
                MessageBox.Show("Введите функцию! Функция должна быть в постфиксной записи.", "График функции", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string functionString = function_textBox.Text;
            var RPNsym = functionString.Split(' ');

            using (Graphics flowGraphForFunction = graph_panel.CreateGraphics())
            {
                PenForFinction.Width = thickness_lineNum;
                Pen PenForVerticalLine = new Pen(Color.Yellow, thickness_lineNum);

                bool isFunctionIncreasing = false;
                int startX = 0;
                int endX = 0;
                double lastY = 0;

                for (double x = -scaleBy_X; x <= scaleBy_Y; x += 0.001)
                {
                    var stack = new Stack<double>();
                    foreach (var sym in RPNsym)
                    {
                        switch (sym)
                        {
                            case "+":
                                stack.Push(stack.Pop() + stack.Pop());
                                break;
                            case "-":
                                stack.Push(-stack.Pop() + stack.Pop());
                                break;
                            case "*":
                                stack.Push(stack.Pop() * stack.Pop());
                                break;
                            case "/":
                                var divisor = stack.Pop();
                                stack.Push(stack.Pop() / divisor);
                                break;
                            case "sin":
                                stack.Push(Math.Sin(stack.Pop()));
                                break;
                            case "cos":
                                stack.Push(Math.Cos(stack.Pop()));
                                break;
                            case "tan":
                                stack.Push(Math.Tan(stack.Pop()));
                                break;
                            case "e":
                                stack.Push(Math.E);
                                break;
                            case "x":
                                stack.Push(x);
                                break;
                            default:
                                stack.Push(double.Parse(sym));
                                break;
                        }
                    }
                    double y = stack.Pop();
                    int xCoord = (int)((graph_panel.Width / 2) + x * 20);
                    int yCoord = (int)((graph_panel.Height / 2) - y * 20);

                    flowGraphForFunction.DrawLine(PenForFinction, xCoord, yCoord, xCoord + 1, yCoord);

                    bool isDerivativeIncreasing = (y - lastY) > 0;

                    if (!isFunctionIncreasing && isDerivativeIncreasing)
                    {
                        startX = xCoord;
                        isFunctionIncreasing = true;
                    }
                    else if (isFunctionIncreasing && !isDerivativeIncreasing)
                    {
                        endX = xCoord;
                        isFunctionIncreasing = false;
                        flowGraphForFunction.DrawLine(PenForVerticalLine, startX, graph_panel.Height / 2, endX, graph_panel.Height / 2);
                    }

                    lastY = y;
                }
            }
        }

        private void list_functions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (list_functions.SelectedIndex == 0)
            {
                function_textBox.Text = "x sin 15 cos +";
            }

            if (list_functions.SelectedIndex == 1)
            {
                function_textBox.Text = "x sin x cos *";
            }

            if (list_functions.SelectedIndex == 2)
            {
                function_textBox.Text = "x sin 2 x cos x 3 * sin * + +";
            }
        }
    }
}
