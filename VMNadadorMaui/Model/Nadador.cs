using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VMNadadorMaui.Model
{
    public class Nadador
    {
        public int Idade {  get; set; }

        public Nadador() { }

        public Nadador(int idade)
        {
            Idade = idade;
        }

        public String ClassificaNadador(int idade)
        {
            string classificacao = "";

            if (idade >= 5 && idade < 8)
                classificacao = "infantil A";
            else if (idade >= 8 && idade < 11)
                classificacao = "infantil B";
            else
                classificacao = "Juvenil";

            return classificacao;
        }

    }
}
