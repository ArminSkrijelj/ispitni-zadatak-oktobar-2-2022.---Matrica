using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Narandza___matrica
{
    public partial class MainWindow : Window
    {
        public DB Db { get; set; }
        public Narandza N { get; set; }
        public Lista L { get; set; }

        private readonly HealthyToBrushConverter _healthyToBrush = new HealthyToBrushConverter();

        public MainWindow()
        {
            InitializeComponent();

            Db = new DB();

            int rows = Convert.ToInt32(tbRows.Text = "5");
            int cols = Convert.ToInt32(tbCols.Text = "5");

            L = new Lista(rows, cols);
            L.NarandzaSePokvarila += n => n.Healthy = false;
            NapuniListu(rows, cols);
            NapraviPodlogu(rows, cols);
        }

        private void NapuniListu(int rows, int cols)
        {
            Random rnd = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    bool randomHealthy = rnd.Next(0, 2) == 0;

                    L.narandza[i, j] = new Narandza
                    {
                        Healthy = randomHealthy,
                        Badge = "R" + i + "C" + j
                    };
                }
            }
        }

        private void BtnNapravi_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbRows.Text, out int rows) || rows <= 0 ||
                !int.TryParse(tbCols.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Unesi validne brojeve za rows i cols (pozitivni cijeli brojevi).");
                return;
            }

            if (rows > 20 || cols > 20)
            {
                MessageBox.Show("Prevelika matrica. Probaj do 20x20.");
                return;
            }

            L = new Lista(rows, cols);
            L.NarandzaSePokvarila += n => n.Healthy = false;
            NapuniListu(rows, cols);
            NapraviPodlogu(rows, cols);
        }

        private void NapraviPodlogu(int rows, int cols)
        {
            podloga.RowDefinitions.Clear();
            podloga.ColumnDefinitions.Clear();
            podloga.Children.Clear();

            for (int i = 0; i < rows; i++)
                podloga.RowDefinitions.Add(new RowDefinition());

            for (int j = 0; j < cols; j++)
                podloga.ColumnDefinitions.Add(new ColumnDefinition());

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Narandza narandza = L.narandza[i, j];

                    Ellipse polje = new Ellipse
                    {
                        Width = 30,
                        Height = 20,
                        Stroke = Brushes.Black,
                        StrokeThickness = 0.5,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        DataContext = narandza
                    };

                    polje.SetBinding(Shape.FillProperty, new Binding(nameof(Narandza.Healthy))
                    {
                        Converter = _healthyToBrush
                    });

                    Grid.SetRow(polje, i);
                    Grid.SetColumn(polje, j);
                    podloga.Children.Add(polje);
                }
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int rows = L.narandza.GetLength(0);
            int cols = L.narandza.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    var narandza = L.narandza[i, j];
                    Db.SnimanjePodataka(narandza);
                }
            }

            MessageBox.Show("Uspesan upis podataka u bazu");
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int rows = L.narandza.GetLength(0);
            int cols = L.narandza.GetLength(1);
            Lista L_copy = new Lista(rows, cols);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    var o = L.narandza[i, j];
                    L_copy.narandza[i, j] = new Narandza
                    {
                        Healthy = o.Healthy,
                        Badge = o.Badge
                    };
                }
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    var narandza = L.narandza[i, j];

                   if(!narandza.Healthy)
                    {
                      
                            if (j > 0 && L.narandza[i, j - 1].Healthy == true )
                            {
                                L_copy.narandza[i, j - 1].Healthy = false;
                               //L_copy.narandza[i, j - 1]. = false;
                        }

                            if (j < cols - 1 && L.narandza[i, j + 1].Healthy == true)
                            {
                                L_copy.narandza[i, j + 1].Healthy = false;
                            }

                            if (i > 0 && L.narandza[i-1, j].Healthy == true )
                            {
                                L_copy.narandza[i-1, j].Healthy = false;
                            }

                            if (i < rows - 1 && L.narandza[i+1, j].Healthy == true)
                            {
                                L_copy.narandza[i+1, j].Healthy = false;
                            }
                        
                    }
                }
                }



                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                     {
                    try
                    {

                        bool oldHealthy = L.narandza[i, j].Healthy;
                        bool newHealthy = L_copy.narandza[i, j].Healthy;
                        //L.narandza[i, j].Healthy = L_copy.narandza[i, j].Healthy;
                        if(oldHealthy && !newHealthy)
                    {
                        L.Obavestenje_Pokvarena_Narandza(L.narandza[i, j]);
                    }
                    } catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    }
                }
        }
    }
}
