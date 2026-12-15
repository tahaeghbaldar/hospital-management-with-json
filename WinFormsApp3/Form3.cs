using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LblRoamGuid.Text = Guid.NewGuid().ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || numericUpDown1.Value == 0)
            {
                MessageBox.Show("I think your Capcity is wrong or your Roomname is wrong", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Taste = File.ReadAllText(MyPablicVar.JsonFileName);
            var Root = JsonObject.Parse(Taste).AsObject();

            Root["Rooms"][$"Room{LblRoamGuid.Text}"] = new JsonObject
            {
                ["Guid"] = LblRoamGuid.Text.ToString(),
                ["RoomName"] = textBox1.Text,
                ["capacity"] = numericUpDown1.Value

            };
            string Fokol = Root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(MyPablicVar.JsonFileName, Fokol);
            LblRoamGuid.Text = Guid.NewGuid().ToString();
        }

        private void form3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            this.Hide();
            form4.ShowDialog();
        }
        private int GetInt()
        {
            string socol = File.ReadAllText(MyPablicVar.JsonFileName);
            var cool = JsonObject.Parse(socol).AsObject();
            return cool["Rooms"].AsObject().Count();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
        }

        private void patientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            this.Hide();
            form6.ShowDialog();
        }

        private void formToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            this.Hide();
            form5.ShowDialog();
        }
    }
}
