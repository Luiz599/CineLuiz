using System.Data;

namespace Cinema.Models;

public class Sessao
{
    private Filme filme;
    private Sala sala;
    private DateTime horario;
    private double precoIngresso;
    private bool[,] poltronasOcupadas;

    public Sessao(Filme filme, Sala sala, DateTime horario, double precoIngresso)
    {
        this.filme = filme;
        this.sala = sala;
        this.horario = horario;
        this.precoIngresso = precoIngresso;
        poltronasOcupadas = new bool[sala.QtdeFileiras, sala.QtdePoltronasPorFileira];
    }

    public Filme Filme => filme;
    public Sala Sala => sala;
    public DateTime Horairo => horario;
    public double PrecoIngresso
    {
        get => precoIngresso;
        set => precoIngresso = value;
    }

    public bool OcuparPoltrona(char fileira, int poltrona, int idadeEspectador)
    {
        if (!sala.PoltronaExiste(fileira, poltrona))
        {
            Console.WriteLine("Poltrona Inválida!");
            return false;
        }

        if (!filme.PodeAssistir(idadeEspectador))
        {
            Console.WriteLine($"\nAcesso Negado! Classificação {filme.Classificacao} anos");
            return false;
        }
        int fileiraIndex = sala.GetIndiceFileira(fileira);
        if (poltronasOcupadas[fileiraIndex, poltrona])
        {
            Console.WriteLine($"Poltrona {fileira}{poltrona+1} já está ocupada nesta sessão");
            return false;
        }
        
        poltronasOcupadas[fileiraIndex, poltrona] = true;

        Console.WriteLine($"\n--- VENDA DE INGRESSO ---");
        Console.WriteLine($"Filme: {filme.Titulo}");
        Console.WriteLine($"Horário: {horario}");
        Console.WriteLine($"Poltrona: {fileira}{poltrona+1}");
        Console.WriteLine($"Valor: R$ {precoIngresso:F2}");
        return true;
    }

    public void ExibeirMapaOcupacao()
    {
        Console.WriteLine($"\n=== SESSÃO: {filme.Titulo} - {horario:dd/MM/yyyy HH:mm}");
    }
}