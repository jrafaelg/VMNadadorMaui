using System.Collections.ObjectModel;
using VMNadadorMaui.Model;
using VMNadadorMaui.ViewModel;

namespace VMNadadorMaui
{
    public partial class MainPage : ContentPage
    {

        public ObservableCollection<Nadador> NadadoresPicker { get; set; }

        public VMNadador ViewModel { get; set; }

        public MainPage()
        {
            InitializeComponent();
            BindingContext = new VMNadador();
            ViewModel = new VMNadador();
            PickerNAD.ItemsSource = ViewModel.Nadadores;
        }

        private void OnClassificarClicked(object? sender, EventArgs e)
        {
            int idade = Convert.ToInt16(EIdade.Text);

            VMNadador obj = new VMNadador();

            var classificacao = obj.VMClassificaNadador(idade);

            /*lblresultado.Text = classificacao.ToString();*/

            DisplayAlert("O Nadaddor é", classificacao, "OK");
        }

        public void OnPickerSelectedIndexChanged(object? sender, EventArgs e)
        {
            /**if (!String.IsNullOrEmpty(PickerNAD.SelectedItem.Text))
            {
                CarregarDropDownListCidade(int.Parse(ddlEstado.SelectedValue));
            }*/

            if (PickerNAD.SelectedIndex != -1)
            {
                var item = PickerNAD.Items[PickerNAD.SelectedIndex];
                int result = Convert.ToInt16(item);
                DisplayAlert("Item selecionado", result.ToString(), "OK");
            }
                return;

            var picker = (Picker)sender;
            int selectedIndex = picker.SelectedIndex;
            var selectedItem = picker.SelectedItem;
            if (selectedIndex != -1)
            {
                DisplayAlert("Item selecionado", selectedIndex.ToString(), "OK");
                var item = picker.ItemsSource[selectedIndex];
                DisplayAlert("Item selecionado", item.ToString(), "OK");
            }
        }

        private void OnMaiorIdadeClicked(object? sender, EventArgs e)
        {
           // VMNadador obj = new VMNadador();
            var picker = PickerNAD.GetItemsAsArray();
            var maior = ViewModel.VMRetornaMaiorIdade(picker);


            //var maior = obj.VMRetornaMaiorIdade();
            /*lblresultado.Text = maior.ToString();*/
            DisplayAlert("O Nadador é ", Convert.ToString(maior), "OK");
        }



        private void OnAddListaClicked(object? sender, EventArgs e)
        {
            //VMNadador obj = new VMNadador();
            ViewModel.Nadadores.Clear();
            ViewModel.Nadadores.Add(new Nadador { Idade = Convert.ToInt16(EIdade.Text) });

            var picker = PickerNAD.GetItemsAsArray();

            foreach (var item in picker)
            {
                ViewModel.Nadadores.Add(new Nadador { Idade = Convert.ToInt16(item) });
            }

            var sorted = ViewModel.Nadadores.OrderBy(x => x.Idade).ToList();

            //obj.Nadadores;

            var NadadoresPicker = sorted;

            PickerNAD.ItemsSource = NadadoresPicker;
        }





    }
}
