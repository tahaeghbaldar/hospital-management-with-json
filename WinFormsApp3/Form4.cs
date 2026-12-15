using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Forms;

namespace WinFormsApp3
{
    public partial class Form4 : Form
    {
        List<string> list = new List<string>();
        public Form4()
        {
            InitializeComponent();
            Load();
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
            //if (textBox1.Text == "") 
            //{
            //    string socol = File.ReadAllText(MyPablicVar.JsonFileName);
            //    var root = JsonObject.Parse(socol).AsObject();
            //    var Rooms = root["Rooms"].AsObject();
            //    foreach (var item in Rooms)
            //    {
            //        var level2 = Rooms[item.Key]!.AsObject();
            //        string name = level2["RoomName"]!.ToString();
            //        listBox1.Items.Add($"{name}");
            //    }
            //}

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            Load();
        }
        private void Load()
        {
            listBox1.Items.Clear();
            string socol = File.ReadAllText(MyPablicVar.JsonFileName);
            var root = JsonObject.Parse(socol).AsObject();
            var Rooms = root["Rooms"].AsObject();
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
                string name = level2["RoomName"]!.ToString();
                listBox1.Items.Add($"{name}");
                list.Add(name);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var root = JsonNode.Parse(File.ReadAllText("Taha.json"))!.AsObject();
            var Rooms = root["Rooms"]!.AsObject();
            foreach (var item in Rooms)
            {
                var level2 = Rooms[item.Key]!.AsObject();
                string name = level2["RoomName"]!.ToString();
                if (name == listBox1.Text)
                {
                    string Guid = level2["Guid"]!.ToString();
                    string capacity = level2["capacity"]!.ToString();
                    label3.Text = ($"{Guid}");
                    textBox2.Text = ($"{name}");
                    numericUpDown1.Value = (Convert.ToInt32(capacity));
                    list.Add(name);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            var root = JsonNode.Parse(File.ReadAllText(MyPablicVar.JsonFileName))!.AsObject();
            var Rooms = root["Rooms"]!.AsObject();

            Rooms[$"Room{label3.Text}"]["RoomName"] = textBox2.Text.ToString();
            Rooms[$"Room{label3.Text}"]["capacity"] = numericUpDown1.Value;
            string output = root.ToJsonString(new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(MyPablicVar.JsonFileName, output);
            Load();
        }
        private int GetInt()
        {
            string socol = File.ReadAllText(MyPablicVar.JsonFileName);
            var cool = JsonObject.Parse(socol).AsObject();
            return cool["Rooms"].AsObject().Count();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var root = JsonNode.Parse(File.ReadAllText(MyPablicVar.JsonFileName))!.AsObject();
            var Rooms = root["Rooms"]!.AsObject();
            //var Room=
            //var obj = Rooms[$"Room{label3.Text}"]!.AsObject();
            Rooms.Remove("Roomed6d9fcf-10fb-4e61-925f-2e435f9df3f6");
            Load();
        }

    }
}
