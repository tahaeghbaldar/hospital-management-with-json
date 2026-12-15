using System.Text.Json.Nodes;

namespace WinFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                textBox2.Focus();
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                button1.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string op = File.ReadAllText(MyPablicVar.JsonFileName);
            var Result = JsonNode.Parse(op).AsObject();
            if (textBox1.Text == Result["Login"]["username"].ToString() && textBox2.Text == Result["Login"]["Password"].ToString())
            {
                Form2 form2 = new Form2();
                this.Hide();
                form2.ShowDialog();
            }
            else
            {
                return;
            }

        }

        private void button1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                string op = File.ReadAllText(MyPablicVar.JsonFileName);
                var Result = JsonNode.Parse(op).AsObject();
                if (textBox1.Text == Result["Login"]["username"].ToString() && textBox2.Text == Result["Login"]["Password"].ToString())
                {
                    Form2 form2 = new Form2();
                    this.Hide();
                    form2.ShowDialog();
                }
                else
                {
                    return;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}