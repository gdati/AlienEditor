using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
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

namespace TextEditor
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void saveToFile()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            bool? isOpened = sfd.ShowDialog();

            if (isOpened != false)
            {
                /*try
                {*/
                using (Stream stream = File.Open(sfd.FileName, FileMode.OpenOrCreate))
                {
                    using (StreamWriter streamWriter = new StreamWriter(stream))
                    {
                        streamWriter.Write(textBox.Text);
                    }
                }
                //}
                /*catch(Exception e)
                {
                    MessageBox.Show($"Please, select file, filename can't be empty!");
                }*/
            }
            else
            {
                MessageBox.Show($"ფაილის დასახელება არ უნდა იყოს ცარიელი, გთხოვთ, შეიყვანოთ ფაილის სახელი!");
            }
        }

        private void timesNewRomanFont_Click(object sender, RoutedEventArgs e)
        {
            textBox.FontFamily = new FontFamily("Times New Roman");
            verdanaFont.IsChecked = false;
        }

        private void verdanaFont_Click(object sender, RoutedEventArgs e)
        {
            textBox.FontFamily = new FontFamily("Verdana");
            timesNewRomanFont.IsChecked = false;
        }

        private void exitProgram_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void saveFile_Click(object sender, RoutedEventArgs e)
        {
            saveToFile();
        }

        private void openNewFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            bool? isOpened = ofd.ShowDialog();

            if (isOpened != false)
            {
                Stream stream;
                if ((stream = ofd.OpenFile()) != null)
                {
                    string fileName = ofd.FileName;
                    string textData = File.ReadAllText(fileName);
                    textBox.Text = textData;
                }
            }
            else
            {
                MessageBox.Show($"ფაილის დასახელება არ უნდა იყოს ცარიელი, გთხოვთ, შეიყვანოთ ფაილის სახელი!");
            }

        }

        private void createNewFile_Click(object sender, RoutedEventArgs e)
        {
            if (textBox.Text != "")
            {
                saveToFile();
            }
        }

        private void selectFontiSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string fontSize =  selectFontiSize.SelectedItem.ToString();
            fontSize = fontSize.Substring(fontSize.Length - 2); //removes from start selected length
            switch (fontSize)
            {
                case "10":
                    textBox.FontSize = 10;
                    break;
                case "14":
                    textBox.FontSize = 14;
                    break;
                case "16":
                    textBox.FontSize = 16;
                    break;
                case "20":
                    textBox.FontSize = 20;
                    break;
                case "24":
                    textBox.FontSize = 24;
                    break;
                case "32":
                    textBox.FontSize = 32;
                    break;
                case "48":
                    textBox.FontSize = 48;
                    break;
                default:
                    Console.WriteLine("აირჩიეთ სიმბოლოების ზომა!");
                    break;
            }
        }

        private void changeTextBoxBackground_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int backgroundColor = changeTextBoxBackground.SelectedIndex;

            switch (backgroundColor)
            {
                case 0:
                    textBox.Background = Brushes.White;
                    break;
                case 1:
                    textBox.Background = Brushes.Orange;
                    break;
                case 2:
                    textBox.Background = Brushes.Red;
                    break;
                case 3:
                    textBox.Background = Brushes.Green;
                    break;
                case 4:
                    textBox.Background = Brushes.Blue;
                    break;
                case 5:
                    textBox.Background = Brushes.Aqua;
                    break;
                case 6:
                    textBox.Background = Brushes.Purple;
                    break;
                default:
                    Console.WriteLine("აირჩიეთ ფონის ფერი!");
                    break;
            }
        }

        private void selectFontiSize_ImageFailed(object sender, ExceptionRoutedEventArgs e)
        {

        }

        private void changeTextBoxColor_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int foregroundColor = changeTextBoxColor.SelectedIndex;

            switch (foregroundColor)
            {
                case 0:
                    textBox.Foreground = Brushes.White;
                    break;
                case 1:
                    textBox.Foreground = Brushes.Orange;
                    break;
                case 2:
                    textBox.Foreground = Brushes.Red;
                    break;
                case 3:
                    textBox.Foreground = Brushes.Green;
                    break;
                case 4:
                    textBox.Foreground = Brushes.Blue;
                    break;
                case 5:
                    textBox.Foreground = Brushes.Aqua;
                    break;
                case 6:
                    textBox.Foreground = Brushes.Purple;
                    break;
                default:
                    Console.WriteLine("აირჩიეთ ფონის ფერი!");
                    break;
            }
        }

        private void textBox_Scroll(object sender, System.Windows.Controls.Primitives.ScrollEventArgs e)
        {

        }
    }
}
