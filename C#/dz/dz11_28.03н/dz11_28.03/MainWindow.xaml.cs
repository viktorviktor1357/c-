using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace EquationShapeSolver
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeProblemTypeComboBox();
        }

        private void InitializeProblemTypeComboBox()
        {
            ProblemTypeComboBox.SelectedIndex = 0;
            UpdateSpecificTypes();
        }

        private void ProblemTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSpecificTypes();
            ClearInputsAndResults();
        }

        private void UpdateSpecificTypes()
        {
            SpecificTypeComboBox.Items.Clear();

            if (ProblemTypeComboBox.SelectedItem.ToString().Contains("Уравнения"))
            {
                SpecificTypeComboBox.Items.Add("Линейное уравнение с одной неизвестной (ax = b)");
                SpecificTypeComboBox.Items.Add("Система линейных уравнений с двумя неизвестными (ax + by = c)");
                SpecificTypeComboBox.Items.Add("Квадратное уравнение (ax² + bx + c = 0)");
            }
            else
            {
                SpecificTypeComboBox.Items.Add("Треугольник");
                SpecificTypeComboBox.Items.Add("Прямоугольный треугольник");
                SpecificTypeComboBox.Items.Add("Квадрат");
                SpecificTypeComboBox.Items.Add("Прямоугольник");
                SpecificTypeComboBox.Items.Add("Круг");
                SpecificTypeComboBox.Items.Add("Трапеция");
                SpecificTypeComboBox.Items.Add("Параллелограмм");
            }

            SpecificTypeComboBox.SelectedIndex = 0;
        }

        private void ClearInputsAndResults()
        {
            InputPanel.Children.Clear();
            ShapeCanvas.Children.Clear();
            ResultTextBlock.Text = "";
        }

        private void SolveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ProblemTypeComboBox.SelectedItem.ToString().Contains("Уравнения"))
                {
                    SolveEquation();
                }
                else
                {
                    CalculateArea();
                }
            }
            catch (Exception ex)
            {
                ResultTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void SolveEquation()
        {
            switch (SpecificTypeComboBox.SelectedIndex)
            {
                case 0: // ax = b
                    double a = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double b = double.Parse(((TextBox)InputPanel.Children[3]).Text);

                    if (a == 0)
                    {
                        ResultTextBlock.Text = "Уравнение не имеет решений или имеет бесконечно много решений";
                    }
                    else
                    {
                        double x = b / a;
                        ResultTextBlock.Text = $"Решение: x = {x:F2}";
                    }
                    break;

                case 1: // ax + by = c
                    double a1 = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double b1 = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    double c1 = double.Parse(((TextBox)InputPanel.Children[5]).Text);
                    double a2 = double.Parse(((TextBox)InputPanel.Children[7]).Text);
                    double b2 = double.Parse(((TextBox)InputPanel.Children[9]).Text);
                    double c2 = double.Parse(((TextBox)InputPanel.Children[11]).Text);

                    double determinant = a1 * b2 - a2 * b1;

                    if (determinant == 0)
                    {
                        ResultTextBlock.Text = "Система не имеет решений или имеет бесконечно много решений";
                    }
                    else
                    {
                        double x = (c1 * b2 - c2 * b1) / determinant;
                        double y = (a1 * c2 - a2 * c1) / determinant;
                        ResultTextBlock.Text = $"Решение: x = {x:F2}, y = {y:F2}";
                    }
                    break;

                case 2: // ax² + bx + c = 0
                    double aQuad = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double bQuad = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    double cQuad = double.Parse(((TextBox)InputPanel.Children[5]).Text);

                    double discriminant = bQuad * bQuad - 4 * aQuad * cQuad;

                    if (discriminant < 0)
                    {
                        ResultTextBlock.Text = "Уравнение не имеет действительных корней";
                    }
                    else if (discriminant == 0)
                    {
                        double x = -bQuad / (2 * aQuad);
                        ResultTextBlock.Text = $"Уравнение имеет один корень: x = {x:F2}";
                    }
                    else
                    {
                        double x1 = (-bQuad + Math.Sqrt(discriminant)) / (2 * aQuad);
                        double x2 = (-bQuad - Math.Sqrt(discriminant)) / (2 * aQuad);
                        ResultTextBlock.Text = $"Уравнение имеет два корня: x₁ = {x1:F2}, x₂ = {x2:F2}";
                    }
                    break;
            }
        }

        private void CalculateArea()
        {
            double area = 0;

            switch (SpecificTypeComboBox.SelectedIndex)
            {
                case 0: // Треугольник
                    double baseTriangle = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double heightTriangle = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    area = 0.5 * baseTriangle * heightTriangle;
                    DrawTriangle(baseTriangle, heightTriangle, false);
                    break;

                case 1: // Прямоугольный треугольник
                    double leg1 = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double leg2 = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    area = 0.5 * leg1 * leg2;
                    DrawTriangle(leg1, leg2, true);
                    break;

                case 2: // Квадрат
                    double side = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    area = side * side;
                    DrawSquare(side);
                    break;

                case 3: // Прямоугольник
                    double length = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double width = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    area = length * width;
                    DrawRectangle(length, width);
                    break;

                case 4: // Круг
                    double radius = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    area = Math.PI * radius * radius;
                    DrawCircle(radius);
                    break;

                case 5: // Трапеция
                    double base1 = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double base2 = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    double heightTrapezoid = double.Parse(((TextBox)InputPanel.Children[5]).Text);
                    area = 0.5 * (base1 + base2) * heightTrapezoid;
                    DrawTrapezoid(base1, base2, heightTrapezoid);
                    break;

                case 6: // Параллелограмм
                    double basePara = double.Parse(((TextBox)InputPanel.Children[1]).Text);
                    double heightPara = double.Parse(((TextBox)InputPanel.Children[3]).Text);
                    area = basePara * heightPara;
                    DrawParallelogram(basePara, heightPara);
                    break;
            }

            ResultTextBlock.Text = $"Площадь: {area:F2}";
        }

        private void SpecificTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            InputPanel.Children.Clear();
            ShapeCanvas.Children.Clear();
            ResultTextBlock.Text = "";

            if (ProblemTypeComboBox.SelectedItem.ToString().Contains("Уравнения"))
            {
                switch (SpecificTypeComboBox.SelectedIndex)
                {
                    case 0: // ax = b
                        InputPanel.Children.Add(new Label { Content = "Коэффициент a:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент b:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 1: // ax + by = c
                        InputPanel.Children.Add(new Label { Content = "Первое уравнение:" });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент a₁:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент b₁:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент c₁:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });

                        InputPanel.Children.Add(new Label { Content = "Второе уравнение:" });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент a₂:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент b₂:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент c₂:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 2: // ax² + bx + c = 0
                        InputPanel.Children.Add(new Label { Content = "Коэффициент a:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент b:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Коэффициент c:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;
                }
            }
            else
            {
                switch (SpecificTypeComboBox.SelectedIndex)
                {
                    case 0: // Треугольник
                        InputPanel.Children.Add(new Label { Content = "Основание:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Высота:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 1: // Прямоугольный треугольник
                        InputPanel.Children.Add(new Label { Content = "Катет 1:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Катет 2:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 2: // Квадрат
                        InputPanel.Children.Add(new Label { Content = "Сторона:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 3: // Прямоугольник
                        InputPanel.Children.Add(new Label { Content = "Длина:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Ширина:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 4: // Круг
                        InputPanel.Children.Add(new Label { Content = "Радиус:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 5: // Трапеция
                        InputPanel.Children.Add(new Label { Content = "Основание 1:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Основание 2:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Высота:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;

                    case 6: // Параллелограмм
                        InputPanel.Children.Add(new Label { Content = "Основание:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 5) });
                        InputPanel.Children.Add(new Label { Content = "Высота:" });
                        InputPanel.Children.Add(new TextBox { Margin = new Thickness(0, 0, 0, 10) });
                        break;
                }
            }
        }

        // Методы для рисования фигур
        private void DrawTriangle(double baseLength, double height, bool isRight)
        {
            Polygon triangle = new Polygon
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.LightBlue
            };

            PointCollection points = new PointCollection();

            if (isRight)
            {
                points.Add(new Point(50, 50));
                points.Add(new Point(50, 50 + height));
                points.Add(new Point(50 + baseLength, 50 + height));
            }
            else
            {
                points.Add(new Point(50, 50 + height));
                points.Add(new Point(50 + baseLength, 50 + height));
                points.Add(new Point(50 + baseLength / 2, 50));
            }

            triangle.Points = points;
            ShapeCanvas.Children.Add(triangle);
        }

        private void DrawSquare(double side)
        {
            Rectangle square = new Rectangle
            {
                Width = side,
                Height = side,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.LightBlue
            };

            Canvas.SetLeft(square, 50);
            Canvas.SetTop(square, 50);
            ShapeCanvas.Children.Add(square);
        }

        private void DrawRectangle(double length, double width)
        {
            Rectangle rectangle = new Rectangle
            {
                Width = length,
                Height = width,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.LightBlue
            };

            Canvas.SetLeft(rectangle, 50);
            Canvas.SetTop(rectangle, 50);
            ShapeCanvas.Children.Add(rectangle);
        }

        private void DrawCircle(double radius)
        {
            Ellipse circle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.LightBlue
            };

            Canvas.SetLeft(circle, 50);
            Canvas.SetTop(circle, 50);
            ShapeCanvas.Children.Add(circle);
        }

        private void DrawTrapezoid(double base1, double base2, double height)
        {
            Polygon trapezoid = new Polygon
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.LightBlue
            };

            double offset = (base1 - base2) / 2;

            PointCollection points = new PointCollection
            {
                new Point(50, 50 + height),
                new Point(50 + base1, 50 + height),
                new Point(50 + base1 - offset, 50),
                new Point(50 + offset, 50)
            };

            trapezoid.Points = points;
            ShapeCanvas.Children.Add(trapezoid);
        }

        private void DrawParallelogram(double baseLength, double height)
        {
            Polygon parallelogram = new Polygon
            {
                Stroke = Brushes.Black,
                StrokeThickness = 2,
                Fill = Brushes.LightBlue
            };

            PointCollection points = new PointCollection
            {
                new Point(50, 50 + height),
                new Point(50 + baseLength, 50 + height),
                new Point(50 + baseLength - 20, 50),
                new Point(50 - 20, 50)
            };

            parallelogram.Points = points;
            ShapeCanvas.Children.Add(parallelogram);
        }
    }
}