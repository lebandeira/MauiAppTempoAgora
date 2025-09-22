using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;

namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
                   
        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t !=null)
                    {
                        double? velocidadeKmH = t.speed * 3.6;
                        double? visibilidadeKm = t.visibility / 1000.0;

                        string dados_previsao = "";


                        dados_previsao = 
                            $"Latitude: {t.lat} \n" + 
                            $"Longitude: {t.lon} \n" +
                            $"Descrição: {t.description} \n" +
                            $"Velocidade do vento: {t.speed} m/s ({velocidadeKmH:F1} km/h) \n" +
                            $"Visibilidade: {t.visibility}m ({visibilidadeKm:F1} km) \n"+
                            $"Nascer do Sol: {t.sunrise} \n" +
                            $"Por do Sol: {t.sunset} \n" +
                            $"Temp Máx: {t.temp_max} ºC \n" +
                            $"Temp Min: {t.temp_min} ºC \n";

                        lbl_res.Text = dados_previsao;
                    }
                    else
                    {
                        lbl_res.Text = "Sem dados de Previsão";
                    }

                } else
                {
                    lbl_res.Text = "Preencha a cidade.";
                }
            }
            catch (Exception ex) 
            {
                await DisplayAlert("Ops", ex.Message, "OK");
            }

        }
    }

}
