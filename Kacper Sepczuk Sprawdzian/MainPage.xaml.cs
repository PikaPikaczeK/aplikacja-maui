using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace Kacper_Sepczuk_Sprawdzian
{
    public partial class MainPage : ContentPage
    {
        class Wydatek
        {
            public static double iSumaWydatkow = 0;
            public static int iLiczbaWydatkow = 0;

            public string nazwa;
            public double kwota;
            public string kategoria;

            public Wydatek(string nazwa, double kwota, string kategoria)
            {
                this.nazwa = nazwa;
                this.kwota = kwota;
                this.kategoria = kategoria;
            }
        }

        ObservableCollection<Wydatek> ZapisaneWydatki =
            new ObservableCollection<Wydatek>();

        Dictionary<Wydatek, HorizontalStackLayout> konteneryWydatkow =
            new Dictionary<Wydatek, HorizontalStackLayout>();

        public MainPage()
        {
            InitializeComponent();

            liczbaPozycji.Text = $"{Wydatek.iSumaWydatkow:F2} zł";
            liczbaWydatkow.Text = "Liczba wydatków: 0";

            ZapisaneWydatki.CollectionChanged +=
                ZapisaneWydatki_CollectionChanged;
        }

        private async void dodajWydatek(object sender, EventArgs e)
        {
            string sNazwaWydatku = nazwaWydatku.Text?.Trim() ?? "";

            string sKategoriaWydatku =
                kategoriaWydatku.SelectedItem?.ToString() ?? "";

            double iKwotaWydatku;

            if (string.IsNullOrWhiteSpace(sNazwaWydatku) ||
                string.IsNullOrWhiteSpace(sKategoriaWydatku) ||
                !double.TryParse(kwotaWydatku.Text, out iKwotaWydatku) ||
                iKwotaWydatku <= 0)
            {
                await DisplayAlertAsync(
                    "Błąd!",
                    "Niepoprawne dane formularza.",
                    "Ok"
                );

                return;
            }

            Wydatek nowyWydatek = new Wydatek(
                sNazwaWydatku,
                iKwotaWydatku,
                sKategoriaWydatku
            );

            ZapisaneWydatki.Add(nowyWydatek);
        }

        private void ZapisaneWydatki_CollectionChanged(
            object sender,
            NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                foreach (Wydatek wydatek in e.NewItems)
                {
                    DodajWydatekDoListy(wydatek);
                }
            }

            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (Wydatek wydatek in e.OldItems)
                {
                    UsunWydatekZListy(wydatek);
                }
            }

            else if (e.Action == NotifyCollectionChangedAction.Reset)
            {
                listaPozycji.Clear();
                konteneryWydatkow.Clear();

                Wydatek.iSumaWydatkow = 0;
                Wydatek.iLiczbaWydatkow = 0;

                liczbaPozycji.Text = "0,00 zł";
                liczbaWydatkow.Text = "Liczba wydatków: 0";
            }
        }

        private void DodajWydatekDoListy(Wydatek wydatek)
        {
            HorizontalStackLayout kontenerGlowny =
                new HorizontalStackLayout();

            VerticalStackLayout kontenerNazwaKategoria =
                new VerticalStackLayout();

            kontenerGlowny.HorizontalOptions = LayoutOptions.Fill;

            Label lNazwaWydatku = new Label
            {
                Text = wydatek.nazwa
            };

            Label lKategoriaWydatku = new Label
            {
                Text = wydatek.kategoria
            };

            kontenerNazwaKategoria.Add(lNazwaWydatku);
            kontenerNazwaKategoria.Add(lKategoriaWydatku);

            Label lCenaWydatku = new Label
            {
                Text = $"{wydatek.kwota:F2} zł"
            };

            kontenerGlowny.Add(kontenerNazwaKategoria);
            kontenerGlowny.Add(lCenaWydatku);

            Button usunWydatek = new Button
            {
                Text = "X",
                TextColor = Color.FromRgb(255, 0, 0)
            };

            usunWydatek.Clicked += (sender, e) =>
            {
                ZapisaneWydatki.Remove(wydatek);
            };

            kontenerGlowny.Add(usunWydatek);

            listaPozycji.Add(kontenerGlowny);

            konteneryWydatkow.Add(wydatek, kontenerGlowny);

            Wydatek.iSumaWydatkow += wydatek.kwota;
            Wydatek.iLiczbaWydatkow++;

            AktualizujStatystyki();
        }

        private void UsunWydatekZListy(Wydatek wydatek)
        {
            if (konteneryWydatkow.TryGetValue(
                wydatek,
                out HorizontalStackLayout kontener))
            {
                listaPozycji.Remove(kontener);
                konteneryWydatkow.Remove(wydatek);
            }

            Wydatek.iSumaWydatkow -= wydatek.kwota;
            Wydatek.iLiczbaWydatkow--;

            AktualizujStatystyki();
        }

        private void AktualizujStatystyki()
        {
            liczbaPozycji.Text =
                $"{Wydatek.iSumaWydatkow:F2} zł";

            liczbaWydatkow.Text =
                $"Liczba wydatków: {Wydatek.iLiczbaWydatkow}";
        }

        public void usunWszystko(object sender, EventArgs e)
        {
            ZapisaneWydatki.Clear();
        }
    }
}