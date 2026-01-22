using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace pr_1
{
    public partial class Form1 : Form
    {
        public static object ByteArrayToObject(byte[] arrBytes)
        {
            using (var memStream = new MemoryStream(arrBytes)) // упрощаем инициализацию
            {
                memStream.Seek(0, SeekOrigin.Begin);
                var binForm = new BinaryFormatter(); // создаем экземпляр
                var obj = binForm.Deserialize(memStream);
                return obj;
            }
        }

        List<IForKurs> _elements;
        public Form1()
        {
            InitializeComponent();
            _elements = new List<IForKurs>();
        }

        private void buttonAdd1_Click(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    {
                        var tmpAdvertising = new Advertising();
                        _elements.Add(tmpAdvertising);
                        listBox1.Items.Add(tmpAdvertising.ToString()); 
                    }
                    break;
                case 1:
                    {
                        var tmpOpera = new Opera();
                        _elements.Add(tmpOpera);
                        listBox1.Items.Add(tmpOpera.ToString()); 
                    }
                    break;
                case 2:
                    {
                        var tmpOperetta = new Operetta();
                        _elements.Add(tmpOperetta);
                        listBox1.Items.Add(tmpOperetta.ToString());
                    }
                    break;
                case 3:
                    {
                        var tmpBallet = new Ballet();
                        _elements.Add(tmpBallet);
                        listBox1.Items.Add(tmpBallet.ToString());
                    }
                    break;
                case 4:
                    {
                        var tmpLottery = new Lottery();
                        _elements.Add(tmpLottery);
                        listBox1.Items.Add(tmpLottery.ToString()); 
                    }
                    break;
                case 5:
                    {
                        var tmpNews = new News();
                        _elements.Add(tmpNews);
                        listBox1.Items.Add(tmpNews.ToString()); 
                    }
                    break;
            }
        }
        private void buttonSave1_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog FileDialog = new SaveFileDialog())
            {
                FileDialog.Filter = "Результат (*.dat)|*.dat";
                if (FileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = FileDialog.FileName;
                    using (BinaryWriter sr = new BinaryWriter(File.Open(filePath, FileMode.Create)))
                    {
                        string Ident = "KURSDATA";
                        sr.Write(Ident);

                        foreach (var obj in _elements)
                        {
                            // Создаем BinaryFormatter для сериализации
                            BinaryFormatter bf = new BinaryFormatter();
                            using (var ms = new MemoryStream())
                            {
                                // Сериализуем объект в MemoryStream
                                bf.Serialize(ms, obj);
                                byte[] b = ms.ToArray();

                                // Записываем длину массива байт и сам массив
                                sr.Write(b.Length);
                                sr.Write(b);
                            }
                        }
                    }
                }
            }
        }
        private void buttonLoad1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog FileDialog = new OpenFileDialog())
            {
                FileDialog.Filter = "dat (*.dat)|*.dat";
                if (FileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = FileDialog.FileName;
                    using (BinaryReader sr = new BinaryReader(File.Open(filePath, FileMode.Open)))
                    {
                        var Ident = sr.ReadString();
                        if (Ident == "KURSDATA")
                        {
                            _elements.Clear();
                            listBox1.Items.Clear();
                            while (sr.BaseStream.Position != sr.BaseStream.Length)
                            {
                                var arsize = sr.ReadInt32();
                                var byteArray = sr.ReadBytes(arsize);
                                var res = ByteArrayToObject(byteArray);
                                _elements.Add(res as IForKurs);
                                listBox1.Items.Add(res.ToString());
                            }
                        }
                        else
                            textBoxConsole1.AppendText("Неверный формат файла" + Environment.NewLine);
                    }
                }
            }

        }
        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }



        private void buttonDelete1_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index != -1)
            {
                _elements.RemoveAt(index);
                listBox1.Items.RemoveAt(index);
            }
        }




        private void buttonExecuteMethod1_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index != -1)
            {
                var lst = _elements[index].GenerateDelegateList();
                Form2 form = new Form2(lst);
                form.ShowDialog();
                textBoxConsole1.AppendText(form.GetResult() + Environment.NewLine);
                listBox1.Items[index] = _elements[index].ToString();
            }
        }

        private void buttonWatchOnTV1_Click(object sender, EventArgs e)
        {
            int index = listBox1.SelectedIndex;
            if (index != -1)
            {
                if (_elements[index] is IShowOnTV)
                {
                    TVShowInit((IShowOnTV)_elements[index]);
                    listBox1.Items[index] = _elements[index].ToString();

                }
                else
                    textBoxConsole1.AppendText("Это не телевизионная программа");
            }
        }

        private void TVShowInit(IShowOnTV showOnTV)
        {
            textBoxConsole1.AppendText(showOnTV.WatchOnTv() + Environment.NewLine);
            showOnTV.isOnTV = true;
            showOnTV.isStarted = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }


        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
