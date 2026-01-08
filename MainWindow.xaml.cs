using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace HangmanWPF
{
    public partial class MainWindow : Window
    {
        private string secretWord = "PROGRAMOWANIE";
        private char[] guessedWord;
        private int mistakes = 0;

        public MainWindow()
        {
            InitializeComponent();
            guessedWord = new string('_', secretWord.Length).ToCharArray();
            UpdateWordDisplay();
            DrawGallows();
        }

        private void UpdateWordDisplay()
        {
            WordText.Text = string.Join(" ", guessedWord);
        }

        private void CheckLetter_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LetterInput.Text))
                return;

            char letter = char.ToUpper(LetterInput.Text[0]);
            LetterInput.Clear();

            if (secretWord.Contains(letter))
            {
                for (int i = 0; i < secretWord.Length; i++)
                {
                    if (secretWord[i] == letter)
                        guessedWord[i] = letter;
                }

                UpdateWordDisplay();

                if (!guessedWord.Contains('_'))
                {
                    InfoText.Text = "🎉 Wygrałeś!";
                }
            }
            else
            {
                mistakes++;
                DrawHangmanPart(mistakes);

                if (mistakes == 6)
                {
                    InfoText.Text = $"💀 Przegrałeś! Hasło: {secretWord}";
                }
            }
        }

        private void DrawGallows()
        {
            HangmanCanvas.Children.Add(new Line { X1 = 20, Y1 = 350, X2 = 200, Y2 = 350, Stroke = Brushes.Black, StrokeThickness = 3 });
            HangmanCanvas.Children.Add(new Line { X1 = 110, Y1 = 350, X2 = 110, Y2 = 50, Stroke = Brushes.Black, StrokeThickness = 3 });
            HangmanCanvas.Children.Add(new Line { X1 = 110, Y1 = 50, X2 = 220, Y2 = 50, Stroke = Brushes.Black, StrokeThickness = 3 });
            HangmanCanvas.Children.Add(new Line { X1 = 220, Y1 = 50, X2 = 220, Y2 = 90, Stroke = Brushes.Black, StrokeThickness = 3 });
        }

        private void DrawHangmanPart(int step)
        {
            switch (step)
            {
                case 1: // głowa
                    HangmanCanvas.Children.Add(new Ellipse
                    {
                        Width = 40,
                        Height = 40,
                        Stroke = Brushes.Black,
                        StrokeThickness = 3
                    });
                    Canvas.SetLeft(HangmanCanvas.Children[^1], 200);
                    Canvas.SetTop(HangmanCanvas.Children[^1], 90);
                    break;

                case 2: // tułów
                    DrawLine(220, 130, 220, 210);
                    break;

                case 3: // lewa ręka
                    DrawLine(220, 150, 190, 180);
                    break;

                case 4: // prawa ręka
                    DrawLine(220, 150, 250, 180);
                    break;

                case 5: // lewa noga
                    DrawLine(220, 210, 190, 260);
                    break;

                case 6: // prawa noga
                    DrawLine(220, 210, 250, 260);
                    break;
            }
        }

        private void DrawLine(double x1, double y1, double x2, double y2)
        {
            HangmanCanvas.Children.Add(new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,
                Stroke = Brushes.Black,
                StrokeThickness = 3
            });
        }
    }
}
