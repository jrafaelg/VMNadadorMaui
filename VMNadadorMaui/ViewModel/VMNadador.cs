
using System.Collections.ObjectModel;
using VMNadadorMaui.Model;

namespace VMNadadorMaui.ViewModel
{
    public class VMNadador
    {

        public ObservableCollection<Nadador> Nadadores { get; set; } 

        public VMNadador() {

            Nadadores = new ObservableCollection<Nadador>
            {
                new Nadador { Idade = 10 },
                new Nadador { Idade = 9 },
                new Nadador { Idade = 14}
            };

        }

        public String VMClassificaNadador(int idade)
        {
            Nadador obj = new Nadador(idade);
            return obj.ClassificaNadador(idade);
        }

        public int VMRetornaMaiorIdade()
        {
            Nadador obj = new Nadador();
            int maior = Nadadores[0].Idade;
            foreach (var item in Nadadores)
            {
                if (item.Idade > maior)
                    maior = item.Idade;
            }
            return maior;

        }


    }
}
