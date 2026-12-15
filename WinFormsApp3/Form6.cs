using System;
using System.Collections;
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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        List<string> list = new List<string>();
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var root = JsonNode.Parse(File.ReadAllText(MyPablicVar.JsonFileName))!.AsObject();
            var Rooms = root["patiences"]!.AsObject();
            foreach (var item in Rooms)
            {
                var level2 = Rooms[item.Key]!.AsObject();
                string name = level2["Name"]!.ToString();
                if (name == listBox1.Text)
                {
                    string Guid = level2["Guid"]!.ToString();
                    string Cause = level2["cause"]!.ToString();
                    string RoomId = level2["RoomId"]!.ToString();
                    label2.Text = $"{Guid}";
                    textBox2.Text = $"{name}";
                    textBox3.Text = $"{Cause}";
                    comboBox1.Text=RoomId;
                    list.Add(name);

                }
            }
        }
        private void MyLoad()
        {
            listBox1.Items.Clear();
            string socol = File.ReadAllText(MyPablicVar.JsonFileName);
            var root = JsonObject.Parse(socol).AsObject();
            var Rooms = root["patiences"].AsObject();
            //foreach (var item in Rooms)
            //{
            //    var level2 = root["Rooms"][item.Key.ToString()].AsObject();
            //    //var parent = item.Value!.AsObject()![0];
            //    var child = level2[0];
            //    listBox1.Items.Add(child);
            //}
            foreach (var item in Rooms)
            {
                var level2 = Rooms[item.Key]!.AsObject();
                string name = level2["Name"]!.ToString();
                listBox1.Items.Add($"{name}");
                list.Add(name);
            }
        }


        private void Form6_Load(object sender, EventArgs e)
        {
 MyLoad();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var root = JsonNode.Parse(File.ReadAllText(MyPablicVar.JsonFileName))!.AsObject();
            var Rooms = root["patiences"]!.AsObject();

            Rooms[$"patience{label2.Text}"]["Guid"] = label2.Text;
            Rooms[$"patience{label2.Text}"]["Name"] = textBox2.Text;
            Rooms[$"patience{label2.Text}"]["cause"] = textBox3.Text;
            Rooms[$"patience{label2.Text}"]["RoomId"] = label2.Text;
            string output = root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(MyPablicVar.JsonFileName, output);
            MyLoad();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].ToString().ToLower().StartsWith(textBox1.Text.ToLower()))
                {
                    listBox1.Items.Add(list[i]);
                }
            }
            if (textBox1.Text == "")
            {
                listBox1.Items.Clear();

                for (int i = 0; i < list.Count; i++)
                {
                    listBox1.Items.Add(list[i]);
                }
            }
        }

        private void addRRoomToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
