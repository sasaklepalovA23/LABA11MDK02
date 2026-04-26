using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LABA11MDK02
{
    public partial class Form1 : Form
    {
        private TrainManager manager = new TrainManager();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtNumber.Text, out int number) &&
        DateTime.TryParse(txtTime.Text, out DateTime time))
            {
                Train train = new Train(txtDestination.Text, number, time);
                manager.AddTrain(train);
                ShowTrains(); // Обновляем список на экране
                ClearFields();
                MessageBox.Show("Поезд добавлен!");
            }
            else
            {
                MessageBox.Show("Проверьте корректность данных.");
            }
        }

        private void btnSortNum_Click(object sender, EventArgs e)
        {
            manager.SortByNumber();
            ShowTrains();
        }

        private void btnSortDest_Click(object sender, EventArgs e)
        {
            manager.SortByDestination();
            ShowTrains();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtFind.Text, out int number))
            {
                Train found = manager.FindByNumber(number);
                if (found != null)
                    MessageBox.Show(found.ToString());
                else
                    MessageBox.Show("Поезд не найден.");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Train Files|*.dat";

            if (saveDialog.ShowDialog() == DialogResult.OK)
                manager.SaveToFile(saveDialog.FileName);
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Train Files|*.dat";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                manager.LoadFromFile(openDialog.FileName);
                ShowTrains(); 
            }
        }
        private void ClearFields()
        {
            txtDestination.Clear();
            txtNumber.Clear();
            txtTime.Clear();
        }

        private void ShowTrains()
        {
            listBoxTrains.Items.Clear();
            foreach (var t in manager.GetAllTrains())
                listBoxTrains.Items.Add(t);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            manager = new TrainManager(); 
            ShowTrains();
            ClearFields();
            MessageBox.Show("Список очищен!");
        }
    }
}

