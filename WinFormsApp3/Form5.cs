using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        class Item
        {
            public string test { get; set; }
            public Guid value { get; set; }
        }
        private void Form5_Load(object sender, EventArgs e)
        {
            var items = new List<Item>();

            label2.Text=Guid.NewGuid().ToString();
            string root = File.ReadAllText(MyPablicVar.JsonFileName);
            var Level1 = JsonNode.Parse(root).AsObject();
            var Level2 = Level1["Rooms"].AsObject();
            foreach ( var r in Level2 ) {

                items.Add(new Item { test = r.Value["RoomName"].ToString() ,value= Guid.Parse(r.Value["Guid"].ToString()) });
                //comboBox1.Items.Add(r.Value!["RoomName"]!.GetValue<string>);
                //comboBox1.Items.Add(r);
                //comboBox1.Items.Add(r.Value["RoomName"].ToString());

            }
            comboBox1.DisplayMember = "test";
            comboBox1.ValueMember = "value";
            comboBox1.DataSource= items;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string Taste = File.ReadAllText(MyPablicVar.JsonFileName);
            var Root = JsonObject.Parse(Taste).AsObject();

            Root["patiences"][$"patience{label2.Text}"] = new JsonObject
            {
                ["Guid"] = label2.Text.ToString(),
                ["Name"] = textBox1.Text,
                ["cause"] = textBox2.Text,
                ["RoomId"]=comboBox1.SelectedValue.ToString()
            };
            string Fokol = Root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(MyPablicVar.JsonFileName, Fokol);
            label2.Text = Guid.NewGuid().ToString();

        }
    }
}
