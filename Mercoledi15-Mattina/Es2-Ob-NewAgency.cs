using System;
using System.Collections.Generic;


interface INewsSubscriber
{
    void Aggiorna(string news);
}

// subject + sing

class NewsAgency
{
    private static NewsAgency istanza = null;
    private List<INewsSubscriber> subscribers;
    private string news;
    
    // costruttore
    private NewsAgency()
    {
        subscribers = new List<INewsSubscriber>();
        news = "";
        Console.WriteLine("NewsAgency: Istanza Singleton creata!");
    }
    
    public static NewsAgency Instance
    {
        get
        {
            if (istanza == null)
            {
                istanza = new NewsAgency();
            }
            return istanza;
        }
    }
    
    // news notifica automatica
    public string News
    {
        get { return news; }
        set
        {
            news = value;
            Console.WriteLine($"\nNews aggiornata");
            Console.WriteLine($"Contenuto: \"{news}\"\n");
            Notifica();
        }
    }
    
    public void Registra(INewsSubscriber subscriber)
    {
        subscribers.Add(subscriber);
        Console.WriteLine("Nuovo subscriber registrato!");
    }
    
    public void Rimuovi(INewsSubscriber subscriber)
    {
        subscribers.Remove(subscriber);
        Console.WriteLine("Subscriber rimosso!");
    }
    
    private void Notifica()
    {
        Console.WriteLine($"Notifica inviata a {subscribers.Count} subscriber(s)...\n");
        
        foreach (INewsSubscriber subscriber in subscribers)
        {
            subscriber.Aggiorna(news);
        }
    }
    
    public int ContaSubscribers()
    {
        return subscribers.Count;
    }
}

//concreti

class MobileApp : INewsSubscriber
{
    private string nome;

    public MobileApp(string nome)
    {
        this.nome = nome;
    }

    public void Aggiorna(string news)
    {

        Console.WriteLine($"{nome}");
        Console.WriteLine($"Notifica: {news}");

    }
}

class EmailClient : INewsSubscriber
{
    private string nome;
    
    public EmailClient(string nome)
    {
        this.nome = nome;
    }
    
    public void Aggiorna(string news)
    {
        Console.WriteLine($"{nome}");
        Console.WriteLine($"Email: {news}");
    }
}



class Programma
{
    static void Main(string[] args)
    {
        Console.WriteLine("==NEWS AGENCY==");
        
        // Ottengo l'istanza Singleton della NewsAgency
        NewsAgency agency = NewsAgency.Instance;
        
        
        // Creo i subscriber
        MobileApp mobileApp = new MobileApp("App Notizie Mobile");
        EmailClient emailClient = new EmailClient("Email Newsletter");
        
        // Registro i subscriber
        agency.Registra(mobileApp);
        agency.Registra(emailClient);

        Console.WriteLine($"\nTotale subscriber registrati: {agency.ContaSubscribers()}");
        

        agency.News = "Breaking News: Lancio del nuovo iPhone 16 prosuper max";
        
        Console.WriteLine("\nPremi un tasto per pubblicare la seconda news");
        Console.ReadKey();
        

        agency.News = "Meteo: Sole previsto per tutto il weekend";
        
        Console.WriteLine("\nPremi un tasto per pubblicare la terza news...");
        Console.ReadKey();
        

        agency.News = "Sport: La Juventus vince 3-1";
        


        Console.WriteLine($"Ultima news: \"{agency.News}\"");
        Console.WriteLine($"Tutti i subscriber sono stati notificati automaticamente!");
        Console.WriteLine("\nPremi un tasto per uscire...");
        Console.ReadKey();
    }
}