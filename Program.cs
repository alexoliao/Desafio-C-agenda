using system;

public class program
{
    public static void Main(string[] args)
    {
            Agenda mminhaAgenda = new Agenda();
            Console.WriteLine("Agenda criada");

        minhaAgenda.AdicionarCompromisso(new Compromisso(new DateTime (2025, 9, 15, 10, 30, 0), "Reunião de equipe"));
        minhaAgenda.AdicionarCompromisso(new compromisso(new DateTime(2025, 9, 14, 14, 0, 0), "consulta medica"));
        minhaAgenda.AdicionarCompromisso(new compromisso (new DataTime(2025, 9, 15, 8, 0, 0), "Organizar treino"));

        Console.WriteLine ("\n--- Compromissos Adicionados");

        List<Compromisso> compromissosOrdenados = minhaAgenda.ListarCompromissosPorData();

        Console.WirteLine("\n--- Seus Compromissos (ordenados por data) ---");
        foreach (Compromisso com in compromissosOrdenados)
        {
            //O "dd/MM/yyy HH:mm"
            Console.WriteLine ($"- Data: {comp.DataHora: dd/MM/yyy HH:MM} | Descricao: {comp/Descricao}");

        }
    }
}