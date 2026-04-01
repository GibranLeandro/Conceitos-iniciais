using Conceitos_iniciais;

internal class Program
{
    private static void Main(string[] args)
    {
        Janela janelaDaSala;            // criando os Identificadores
        Janela janelaDaCozinha;

        janelaDaSala = new Janela();    // Intanciando a janela da sala, ou seja, criando de fato o objeto.
        janelaDaCozinha = new Janela(); // Instancianod a janela da cozinha

        janelaDaSala.cor = "Branca";
        janelaDaSala.material = "metal";
        janelaDaSala.tipoDeAbertura = "Lateral";
        janelaDaSala.largura = 2;
        janelaDaSala.altura = 1;

		janelaDaCozinha.cor = "Preta";
		janelaDaCozinha.material = "Madeira";
		janelaDaCozinha.tipoDeAbertura = "Lateral";
		janelaDaCozinha.largura = 2;
		janelaDaCozinha.altura =   1;

        janelaDaCozinha.mostrarInformacoes(); //Chama o método usando usando as informações atribuidas aos objetos.
        janelaDaSala.mostrarInformacoes();
	}
}
