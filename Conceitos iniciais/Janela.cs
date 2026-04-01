using System;
using System.Collections.Generic;
using System.Text;

namespace Conceitos_iniciais
{
    internal class Janela
    {
        public string cor;
		public string material;
		public string tipoDeAbertura;
		public int largura;
		public int altura;

		public void mostrarInformacoes() //Para criar o metodo
		{
			Console.WriteLine($"A cor da janela é {cor}, feita de {material}, que possui o tipo de abertura {tipoDeAbertura}, " +
				$"suas dimenções são {largura} de largura por {altura} de altura");
		
		}

	}
}
