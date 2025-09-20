using System.Collections.ObjectModel;
using VMNadadorMaui.Model;
using VMNadadorMaui.ViewModel;

namespace VMNadadorMaui
{
    public partial class MainPage : ContentPage
    {

        public ObservableCollection<Nadador> NadadoresPicker { get; set; }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new VMNadador();
        }

        private void OnClassificarClicked(object? sender, EventArgs e)
        {
            int idade = Convert.ToInt16(EIdade.Text);

            VMNadador obj = new VMNadador();

            var classificacao = obj.VMClassificaNadador(idade);

            /*lblresultado.Text = classificacao.ToString();*/

            DisplayAlert("O Nadaddor é", classificacao, "OK");
        }

        private void OnMaiorIdadeClicked(object? sender, EventArgs e)
        {
            VMNadador obj = new VMNadador();
            var picker = PickerNAD.GetItemsAsArray();
            var maior = obj.VMRetornaMaiorIdade(picker);


            //var maior = obj.VMRetornaMaiorIdade();
            /*lblresultado.Text = maior.ToString();*/
            DisplayAlert("O Nadador é ", Convert.ToString(maior), "OK");
        }

        private void OnAddListaClicked(object? sender, EventArgs e)
        {
            VMNadador obj = new VMNadador();
            obj.Nadadores.Clear();
            obj.Nadadores.Add(new Nadador { Idade = Convert.ToInt16(EIdade.Text) });

            var picker = PickerNAD.GetItemsAsArray();

            foreach (var item in picker)
            {
                obj.Nadadores.Add(new Nadador { Idade = Convert.ToInt16(item) });
            }

            var sorted = obj.Nadadores.OrderBy(x => x.Idade).ToList();

            //obj.Nadadores;

            var NadadoresPicker = sorted;

            PickerNAD.ItemsSource = NadadoresPicker;
        }





    }
}
