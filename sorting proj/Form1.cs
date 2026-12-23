using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace sorting_proj
{
    public partial class Form1 : Form
    {
        // خطوة واحدة من خطوات الترتيب
        private class Step
        {
            public int[] Data;
            public int? I, J;
            public string Text;
        }

        private readonly List<Step> steps = new List<Step>();
        private int current = 0;
        private int[] a;

        private readonly PictureBox view = new PictureBox();
        private readonly ListBox log = new ListBox();
        private readonly NumericUpDown count = new NumericUpDown();

        public Form1()
        {
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Sorting Visualizer";
            ClientSize = new Size(900, 600);

            Controls.Add(new System.Windows.Forms.Label { Text = "Array (e.g. 5 3 8 1):", AutoSize = true, Location = new Point(20, 18) });
            textBox1.SetBounds(20, 40, 320, 25);
            comboBox1.SetBounds(20, 80, 200, 25);
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Bubble Sort", "Selection Sort", "Insertion Sort", "Merge Sort", "Quick Sort" });
            comboBox1.SelectedIndex = 0;

            // اختيار عدد العناصر
            Controls.Add(new System.Windows.Forms.Label { Text = "Number of elements:", AutoSize = true, Location = new Point(240, 62) });
            count.SetBounds(240, 80, 100, 25);
            count.Minimum = 2;
            count.Maximum = 15;
            count.Value = 5;
            count.ValueChanged += (s, e) => Clear();
            Controls.Add(count);
            count.BringToFront();

            button1.Text = "Run";
            button2.Text = "Next Step";
            button3.Text = "Reset";
            button1.SetBounds(20, 120, 100, 32);
            button2.SetBounds(130, 120, 100, 32);
            button3.SetBounds(240, 120, 100, 32);

            label1.AutoSize = true;
            label1.Location = new Point(420, 30);
            label1.Font = new Font("Segoe UI", 11);

            view.SetBounds(20, 170, 860, 150);
            view.BackColor = Color.White;
            view.BorderStyle = BorderStyle.FixedSingle;
            view.Paint += DrawArray;
            Controls.Add(view);
            view.BringToFront();

            log.SetBounds(20, 335, 860, 250);
            log.Font = new Font("Consolas", 10);
            log.HorizontalScrollbar = true;
            Controls.Add(log);
            log.BringToFront();

            timer1.Interval = 900;

            // الـ -= قبل += حتى ما يتنفذ الحدث مرتين لو كان مربوط من المصمم
            button1.Click -= button1_Click; button1.Click += button1_Click;
            button2.Click -= button2_Click; button2.Click += button2_Click;
            button3.Click -= button3_Click; button3.Click += button3_Click;
            timer1.Tick -= timer1_Tick; timer1.Tick += timer1_Tick;
            textBox1.TextChanged -= textBox1_TextChanged; textBox1.TextChanged += textBox1_TextChanged;
            comboBox1.SelectedIndexChanged -= comboBox1_SelectedIndexChanged;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            BackColor = Color.AliceBlue;              // خلفية الشاشة
            Font = new Font("Segoe UI", 10);          // الخط

            foreach (Button b in new[] { button1, button2, button3 })
            {
                b.BackColor = Color.PaleGoldenrod;        // لون الأزرار
                b.ForeColor = Color.White;            // لون الكتابة
                b.FlatStyle = FlatStyle.Flat;
            }

            view.BackColor = Color.White;             // خلفية الرسم
            log.BackColor = Color.Yellow;         // خلفية قائمة الخطوات
        }

        // ---------- الأزرار ----------
        private void button1_Click(object sender, EventArgs e)
        {
            if (Prepare()) timer1.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            if (steps.Count == 0 && !Prepare()) return;
            ShowNext();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            Clear();
        }

        private void timer1_Tick(object sender, EventArgs e) { ShowNext(); }
        private void textBox1_TextChanged(object sender, EventArgs e) { Clear(); }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { Clear(); }

        // أحداث فاضية لو كنت ضاغط دبل كليك على عنصر بالمصمم
        private void Form1_Load(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }

        private void Clear()
        {
            timer1.Stop();
            steps.Clear();
            current = 0;
            log.Items.Clear();
            label1.Text = "";
            view.Invalidate();
        }

        private bool Prepare()
        {
            Clear();
            string[] parts = textBox1.Text.Split(new[] { ' ', ',', '،' }, StringSplitOptions.RemoveEmptyEntries);
            var numbers = new List<int>();
            foreach (string p in parts)
            {
                int x;
                if (!int.TryParse(p, out x))
                {
                    MessageBox.Show("Not a valid integer: " + p);
                    return false;
                }
                numbers.Add(x);
            }
            if (numbers.Count != (int)count.Value)
            {
                MessageBox.Show("Enter exactly " + count.Value + " numbers. You entered " + numbers.Count + ".");
                return false;
            }

            a = numbers.ToArray();
            Add(null, null, "Start");

            switch (comboBox1.SelectedIndex)
            {
                case 0: Bubble(); Info("O(n)", "O(n²)", "O(n²)", "O(1)"); break;
                case 1: Selection(); Info("O(n²)", "O(n²)", "O(n²)", "O(1)"); break;
                case 2: Insertion(); Info("O(n)", "O(n²)", "O(n²)", "O(1)"); break;
                case 3: MergeSort(0, a.Length - 1); Info("O(n log n)", "O(n log n)", "O(n log n)", "O(n)"); break;
                default: QuickSort(0, a.Length - 1); Info("O(n log n)", "O(n log n)", "O(n²)", "O(log n) average, O(n) worst"); break;
            }

            Add(null, null, "Sorted!");
            ShowNext();
            return true;
        }

        private void Info(string best, string avg, string worst, string space)
        {
            label1.Text = "Time Complexity\n  Best: " + best + "\n  Average: " + avg +
                          "\n  Worst: " + worst + "\nSpace Complexity: " + space;
        }

        private void Add(int? i, int? j, string text)
        {
            steps.Add(new Step { Data = (int[])a.Clone(), I = i, J = j, Text = text });
        }

        private void ShowNext()
        {
            if (current >= steps.Count) { timer1.Stop(); return; }
            Step s = steps[current];
            string i = s.I.HasValue ? s.I.ToString() : "-";
            string j = s.J.HasValue ? s.J.ToString() : "-";
            log.Items.Add(string.Format("{0,3}) i={1,-3} j={2,-3} [{3}]  {4}",
                current, i, j, string.Join(" ", s.Data), s.Text));
            log.TopIndex = log.Items.Count - 1;
            current++;
            view.Invalidate();
        }

        // ---------- الرسم ----------
        private void DrawArray(object sender, PaintEventArgs e)
        {
            if (current == 0) return;
            Step s = steps[current - 1];
            int w = Math.Min(60, view.Width / (s.Data.Length + 2));
            var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            var bold = new Font("Segoe UI", 12, FontStyle.Bold);

            for (int k = 0; k < s.Data.Length; k++)
            {
                var box = new Rectangle((k + 1) * w, 40, w - 4, 45);
                Brush fill = k == s.I ? Brushes.Gold : k == s.J ? Brushes.LightSkyBlue : Brushes.WhiteSmoke;
                e.Graphics.FillRectangle(fill, box);
                e.Graphics.DrawRectangle(Pens.Black, box);
                e.Graphics.DrawString(s.Data[k].ToString(), bold, Brushes.Black, box, center);
                e.Graphics.DrawString(k.ToString(), Font, Brushes.Gray, new Rectangle(box.X, 15, box.Width, 20), center);
            }

            // الخانة الأولى فاضية حتى يظهر i لما يكون -1
            if (s.I.HasValue)
                e.Graphics.DrawString("↑i", bold, Brushes.DarkOrange, new Rectangle((s.I.Value + 1) * w, 90, w - 4, 25), center);
            if (s.J.HasValue)
                e.Graphics.DrawString("↑j", bold, Brushes.RoyalBlue, new Rectangle((s.J.Value + 1) * w, 115, w - 4, 25), center);
        }

        // ---------- الخوارزميات ----------
        private void Swap(int x, int y)
        {
            int t = a[x]; a[x] = a[y]; a[y] = t;
        }

        private void Bubble()
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < a.Length - 1 - i; j++)
                {
                    Add(i, j, "Compare " + a[j] + " and " + a[j + 1]);
                    if (a[j] > a[j + 1])
                    {
                        Swap(j, j + 1);
                        swapped = true;
                        Add(i, j, "Swap");
                    }
                }
                if (!swapped) break;
            }
        }

        private void Selection()
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < a.Length; j++)
                {
                    Add(i, j, "Current min = " + a[min] + ", check " + a[j]);
                    if (a[j] < a[min]) min = j;
                }
                if (min != i)
                {
                    Swap(i, min);
                    Add(i, min, "Swap min into position i");
                }
            }
        }

        private void Insertion()
        {
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int j = i - 1;
                Add(i, j, "key = " + key);
                while (j >= 0 && a[j] > key)
                {
                    a[j + 1] = a[j];
                    Add(i, j, "Shift " + a[j] + " right (key = " + key + ")");
                    j--;
                }
                a[j + 1] = key;
                Add(i, j, "Insert key at index " + (j + 1));
            }
        }

        private void MergeSort(int left, int right)
        {
            if (left >= right) return;
            int mid = (left + right) / 2;
            Add(null, null, "Divide [" + left + ".." + mid + "] and [" + (mid + 1) + ".." + right + "]");
            MergeSort(left, mid);
            MergeSort(mid + 1, right);

            var temp = new List<int>();
            int i = left, j = mid + 1;
            while (i <= mid && j <= right)
            {
                string text = "Compare " + a[i] + " and " + a[j];
                int ci = i, cj = j;
                temp.Add(a[i] <= a[j] ? a[i++] : a[j++]);
                Add(ci, cj, text + " -> temp = " + string.Join(" ", temp));
            }
            while (i <= mid) temp.Add(a[i++]);
            while (j <= right) temp.Add(a[j++]);
            for (int k = 0; k < temp.Count; k++) a[left + k] = temp[k];
            Add(null, null, "Merged [" + left + ".." + right + "]");
        }

        private void QuickSort(int low, int high)
        {
            if (low >= high) return;
            int pivot = a[high];
            int i = low - 1;
            for (int j = low; j < high; j++)
            {
                Add(i, j, "pivot = " + pivot + ", check " + a[j]);
                if (a[j] <= pivot)
                {
                    i++;
                    Swap(i, j);
                    Add(i, j, "i++ then swap");
                }
            }
            Swap(i + 1, high);
            Add(i + 1, high, "Place pivot " + pivot + " at index " + (i + 1));
            QuickSort(low, i);
            QuickSort(i + 2, high);
        }
    }
}
