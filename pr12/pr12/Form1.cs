using System.Windows.Forms;

namespace pr12
{
    public partial class Form1 : Form
    {
        private Room[] rooms;

        public Form1()
        {
            InitializeComponent();
            InitializeRooms();
            SetupUI();
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void InitializeRooms()
        {
            rooms = new Room[10];
            Random rand = new Random();

            for (int i = 0; i < rooms.Length; i++)
            {
                double length = 3 + rand.NextDouble() * 4;
                double width = 2.5 + rand.NextDouble() * 3.5;
                double height = 2.5 + rand.NextDouble() * 1.5;
                int windows = rand.Next(1, 4);
                double windowHeight = 1.2 + rand.NextDouble() * 0.6;
                double windowWidth = 0.8 + rand.NextDouble() * 0.7;
                rooms[i] = new Room(length, width, height, windows, windowHeight, windowWidth);
            }

        }
        private void SetupUI()
        {
            listBox1.Items.Clear();
            for (int i = 0; i < rooms.Length; i++)
            {
                listBox1.Items.Add($"Комната {i + 1}: {rooms[i].Length:F1} x {rooms[i].Width:F1} x {rooms[i].Height:F1} м, окон: {rooms[i].WindowsCount}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1 == null)
            {
                MessageBox.Show("Ошибка: поле ввода не найдено", "Ошибка");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите номер комнаты", "Ошибка");
                return;
            }
            if (int.TryParse(textBox1.Text, out int index) && index >= 1 && index <= 10)
            {
                Room selectedRoom = rooms[index - 1];
                string result = selectedRoom.CalculateWallpaperRolls();
                MessageBox.Show(result, $"Расчет обоев для комнаты {index}");
            }
            else
            {
                MessageBox.Show("Введите корректный номер комнаты от 1 до 10", "Ошибка");
            }
        }
    }
}
