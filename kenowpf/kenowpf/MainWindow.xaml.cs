using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace KenoGUI
{
    public partial class MainWindow : Window
    {
        private Border[] cellak = new Border[80];
        private TextBlock[] cellaSzovegek = new TextBlock[80];

        private List<int> sorsoltSzamok = new List<int>();

        public MainWindow()
        {
            InitializeComponent();
            InitKenoGrid();
        }

        private void InitKenoGrid()
        {
            for (int i = 0; i < 80; i++)
            {
                int szam = i + 1;
                int sor = i / 8;
                int oszlop = i % 8;

                var border = new Border
                {
                    Background = Brushes.Transparent,
                    BorderBrush = new SolidColorBrush(Color.FromArgb(60, 0, 0, 0)),
                    BorderThickness = new Thickness(0.5),
                    Margin = new Thickness(1)
                };

                var tb = new TextBlock
                {
                    Text = szam.ToString(),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    FontSize = 13,
                    FontWeight = FontWeights.Normal,
                    Foreground = Brushes.Black
                };

                border.Child = tb;
                Grid.SetRow(border, sor);
                Grid.SetColumn(border, oszlop);
                gridKeno.Children.Add(border);

                cellak[i] = border;
                cellaSzovegek[i] = tb;
            }
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            string fajlNev = null;

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Szövegfájlok (*.txt)|*.txt|Minden fájl (*.*)|*.*";
            ofd.Title = "Szelvényfájl kiválasztása";

            if (ofd.ShowDialog() == true)
                fajlNev = ofd.FileName;
            else
                fajlNev = "szelvenyek.txt"; 

            if (File.Exists(fajlNev))
            {
                lbSzelvenyek.Items.Clear();
                foreach (string sor in File.ReadAllLines(fajlNev))
                {
                    if (!string.IsNullOrWhiteSpace(sor))
                        lbSzelvenyek.Items.Add(sor.Trim());
                }
            }
            else
            {
                MessageBox.Show("A fájl nem található: " + fajlNev);
            }
        }

        private void lbSzelvenyek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSzelvenyek.SelectedItem == null) return;

            string szelveny = lbSzelvenyek.SelectedItem.ToString();
            var (tippek, tet) = ParseSzelveny(szelveny);

            if (tippek == null) return;

            for (int i = 0; i < 80; i++)
            {
                cellak[i].Background = Brushes.Transparent;
                cellaSzovegek[i].FontWeight = FontWeights.Normal;
            }

            foreach (int t in tippek)
            {
                if (t >= 1 && t <= 80)
                {
                    cellak[t - 1].Background = Brushes.Yellow;
                    cellaSzovegek[t - 1].FontWeight = FontWeights.Bold;
                }
            }

            tbSzorzo.Text = tet.ToString();

            if (sorsoltSzamok.Count > 0)
            {
                int szorzoErtek = Szorzo(sorsoltSzamok, tippek);
                if (szorzoErtek > 0)
                {
                    int nyeremeny = szorzoErtek * tet * 200;
                    tbNyeremeny.Text = nyeremeny.ToString();
                }
                else
                {
                    tbNyeremeny.Text = "0";
                }
            }
            else
            {
                tbNyeremeny.Text = "";
            }
        }


        private void btnSorsolas_Click(object sender, RoutedEventArgs e)
        {
            lbSorsolt.Items.Clear();
            sorsoltSzamok.Clear();

            var random = new Random();
            var szamok = Enumerable.Range(1, 80).OrderBy(_ => random.Next()).Take(20).OrderBy(x => x).ToList();
            sorsoltSzamok = szamok;

            foreach (int sz in szamok)
                lbSorsolt.Items.Add(sz);


            if (lbSzelvenyek.SelectedItem != null)
                lbSzelvenyek_SelectionChanged(null, null);
        }

        private (List<int> tippek, int tet) ParseSzelveny(string szelveny)
        {
            try
            {

                string s = szelveny.Trim();
                if (!s.StartsWith("KN")) return (null, 0);
                s = s.Substring(2); 

                string[] felszakitas = s.Split('!');
                string[] fejreszek = felszakitas[0].Split(',');

                int tet = int.Parse(fejreszek[1]);

                List<int> tippek = felszakitas[1].Split(',')
                    .Select(t => int.Parse(t.Trim()))
                    .ToList();

                return (tippek, tet);
            }
            catch
            {
                return (null, 0);
            }
        }

        
        private int Szorzo(List<int> kenoSzamai, List<int> tippek)
        {
            Dictionary<string, int> nyeroParok = new Dictionary<string, int>()
            {
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };

            int jatekTipus = tippek.Count;
            int talalatokSzama = 0;
            foreach (int tipp in tippek)
            {
                if (kenoSzamai.Contains(tipp))
                    talalatokSzama++;
            }

            string kulcs = jatekTipus + "-" + talalatokSzama;
            return nyeroParok.ContainsKey(kulcs) ? nyeroParok[kulcs] : 0;
        }
    }
}
