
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
                /*new Nadador { Idade = 10 },
                new Nadador { Idade = 9 },
                new Nadador { Idade = 14}*/
            };

        }

        public void VMAddNadador(int idade)
        {
            Nadador obj = new Nadador(idade);
            Nadadores.Add(obj);
        }

        public String VMClassificaNadador(int idade)
        {
            Nadador obj = new Nadador(idade);
            return obj.ClassificaNadador(idade);
        }

        public int VMRetornaMaiorIdade(Array idades)
        {


            int maior = 0;
            foreach (var i in idades)
            {
                int item = Convert.ToInt16(i); // Convert item to int
                if (item > maior) // Ensure item is cast to int before comparison
                {
                    maior = item;
                }
            }

            return maior;
        }


    }
}
