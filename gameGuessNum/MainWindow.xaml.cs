using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace gameGuessNum
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int number;
        private int attemptsCount;
        private Random random = new Random();
        private bool isGameActive;

        public MainWindow()
        {
            InitializeComponent();
            StartGame();
        }

        private void StartGame()
        {
            number = random.Next(1, 101);
            InputTextBox.Text = "";
            HintTBl.Text = "";
            Attempt.Text = "Попытка № 0";
            attemptsCount = 0;
            isGameActive = true;
        }

        private void Check()
        {
            
            //если человечек ввел не число
            if (!int.TryParse(InputTextBox.Text, out int Guess)) //guess то, что вводит человечек перед экраном, типо догадка
            {
                MessageBox.Show("Пожалуйста, введите целое число!");
                return;
            }
            //диапазон
            if (Guess < 1 || Guess > 100)
            {
                MessageBox.Show("Пожалуйста, введите число от 1 до 100!");
                return;
            }

            // Увеличиваем счётчик попыток
            attemptsCount++;
            Attempts();

            // Сравниваем с загаданным числом
            if (Guess == number)
            {
                //победа
                HintTBl.Text = $"Угадал! Ты молодец!";
                HintTBl.Foreground = Brushes.HotPink;
                isGameActive = false;
            }
            else if (Guess < number)
            {
                // Подсказка "Больше" - красный
                HintTBl.Text = $"Число БОЛЬШЕ!";
                HintTBl.Foreground = Brushes.Red;
                InputTextBox.Text = "";
            }
            else 
            {
                // Подсказка "Меньше" - зелёный
                HintTBl.Text = $"Число МЕНЬШЕ!";
                HintTBl.Foreground = Brushes.Green;
                InputTextBox.Text = "";
            }
        }

        private void Attempts()
        {
            Attempt.Text = $"Попытка № {attemptsCount}";
        }
        private void ButtZanovo_Click(object sender, RoutedEventArgs e)
        {
            StartGame();
        }

        private void ButtProverka_Click(object sender, RoutedEventArgs e)
        {
            Check();
        }
    }
}
