internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("\n*************************************************** Atividade 01 ***************************************************\n");

        // Criando a lista de tarefas
        List<string> tarefas = new List<string>();

        // Adicionando tarefas à lista
        tarefas.Add("Regar as plantas");
        tarefas.Add("Lavar a louça");
        tarefas.Add("Tirar o Lixo");
        tarefas.Add("Aspirar a Casa");
        tarefas.Add("Estudar C#");

        // Exibindo todas as tarefas
        foreach (string tarefa in tarefas)
        {
            Console.WriteLine(tarefa);
        }

        // Inserindo tarefa no índice 2
        tarefas.Insert(2, "Lavar o fogão");

        // Modificando tarefa no índice 4
        tarefas[4] = "Limpar o banheiro";

        // Verificando se a tarefa "Lavar a louça" está na lista
        if (tarefas.Contains("Lavar a louça"))
        {
            Console.WriteLine("\n'Lavar a louça' está na lista de tarefas.\n"); // Exibindo mensagem se a tarefa estiver na lista
        }

        // Removendo a tarefa "Tirar o Lixo"
        tarefas.Remove("Tirar o Lixo");

        // Exibindo lista de tarefas atualizada
        Console.WriteLine("Lista de tarefas atualizada:");
        foreach (string tarefa in tarefas)
        {
            Console.WriteLine(tarefa);
        }

        Console.WriteLine("\n*************************************************** Atividade 02 ***************************************************\n");

        // Criando o dicionário de contatos
        Dictionary<string, string> agenda = new Dictionary<string, string>();

        // Adicionando contatos ao dicionário
        agenda.Add("Clara", "55+ (14) 9988-77666");
        agenda.Add("João", "55+ (14) 9912-34567");
        agenda.Add("Ana", "55+ (14) 9911-22334");
        agenda.Add("Marcos", "55+ (14) 9987-69420");
        agenda.Add("Hygor", "55+ (14) 9944-77711");

        // Exibindo todos os contatos da agenda
        foreach (var contato in agenda)
        {
            Console.WriteLine($"Nome: {contato.Key}, Telefone: {contato.Value}");
        }

        // Modificando Telefone do contato "João"
        agenda["João"] = "55+ (14) 9123-87654";

        // Pesquisando se o contato "Marcos" existe na agenda
        if (agenda.ContainsKey("Marcos"))
        {
            Console.WriteLine("\nContato 'Marcos' encontrado na agenda.\n"); // Exibindo mensagem se o contato for encontrado
        }
        else
        {
            Console.WriteLine("\nContato 'Marcos' não encontrado na agenda.\n");
        }

        // Removendo o contato Ana
        agenda.Remove("Ana");

        // Exibindo agenda após as modificações
        Console.WriteLine("Agenda atualizada:");
        foreach (var contato in agenda)
        {
            Console.WriteLine($"Nome: {contato.Key}, Telefone: {contato.Value}");
        }

        Console.WriteLine("\n*************************************************** Atividade 03 ***************************************************\n");

        // Criando a fila de atendimento
        Queue<string> fila = new Queue<string>();

        // Adicionando clientes à fila
        fila.Enqueue("José");
        fila.Enqueue("Carlos");
        fila.Enqueue("Gabriel");
        fila.Enqueue("Keila");
        fila.Enqueue("Rafael");

        // Exibindo todos os clientes na fila
        foreach (string cliente in fila)
        { Console.WriteLine(cliente); }

        // "Atendendo" o primeiro cliente da fila
        fila.Dequeue();

        // Pesquisando se "Keila" está na fila e exibindo sua posição
        if (fila.Contains("Keila"))
        {
            int posicao = fila.ToList().IndexOf("Keila") + 1; // +1 para ajustar a posição da cliente (começa em 1)
            Console.WriteLine($"\n'Keila' encontrado na fila de atendimento, estando na posição {posicao}.\n");
        }
        else { Console.WriteLine("\n'Keila' não encontrado na fila de atendimento.\n"); }

        // Removendo outro cliente da fila
        fila.Dequeue();

        // Exibindo fila após as modificações

        Console.WriteLine("Fila de atendimento atualizada:");
        foreach (string cliente in fila)
        { Console.WriteLine(cliente); }

        Console.WriteLine("\n*************************************************** Atividade 04 ***************************************************\n");

        // Criando o histórico de navegação
        Stack<string> historico = new Stack<string>();

        // Adicionando páginas ao histórico
        historico.Push("https://roblox.com");
        historico.Push("https://github.com");
        historico.Push("https://youtube.com");
        historico.Push("https://notion.so");
        historico.Push("https://chatgpt.com");

        // Exibindo todas as páginas no histórico
        foreach (string pagina in historico)
        { Console.WriteLine(pagina); }

        // "Voltando" para a última página visitada
        string paginaVisitada = historico.Pop();
        Console.WriteLine($"\nVoltando para a página: {paginaVisitada}\n");

        // Pesquisando se a página "https://youtube.com" está no histórico
        if (historico.Contains("https://youtube.com"))
        {
            Console.WriteLine("\nPágina 'https://youtube.com' encontrada no histórico.\n"); // Exibindo mensagem se a página estiver no histórico
        }
        else
        {
            Console.WriteLine("\nPágina 'https://youtube.com' não encontrada no histórico.\n");
        }

        // Removendo outra página do histórico
        historico.Pop();

        // Exibindo histórico após as modificações
        Console.WriteLine("Histórico de navegação atualizado:");
        foreach (string pagina in historico)
        {
            Console.WriteLine(pagina);
        }
    }
}