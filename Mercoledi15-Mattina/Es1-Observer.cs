// using System;
// using System.Collections.Generic;
// using System.Runtime.CompilerServices;

// // 1. Observer: interfaccia che definisce il metodo di notifica

// public interface IObserver
// {
//     void Aggiorna(string messaggio);
// }
// // 2. Subject: interfaccia che permette di aggiungere/rimuovere observer e notificare

// public interface ISoggetto
// {
//     void Registra(IObserver osservatore);
//     void Rimuovi(IObserver osservatore);
//     void Notifica(string messaggio);
// }

// // 3. ConcreteSubject: implementa ISubject e mantiene lo stato osservato

// public class CentroMeteo : ISoggetto
// {
//     private readonly List<IObserver> osservatori;

//     // Proprietà dello stato; quando cambia, notifica gli observer

//     public CentroMeteo()
//     {
//         osservatori = new List<IObserver>();
//     }
//     public void Registra(IObserver osservatore)
//     {
//         osservatori.Add(osservatore);
//         Console.WriteLine($"Nuovo osservatore registrato");

//     }

//     public void Rimuovi(IObserver osservatore)
//     {
//         osservatori.Remove(osservatore);
//         Console.WriteLine($"Osservatore rimosso");

//     }

//     public void Notifica(string messaggio)
//     {
//         Console.WriteLine($"Notifiva inviata a {osservatori.Count} osservatori");
//         foreach (IObserver osservatore in osservatori)
//         {
//             osservatore.Aggiorna(messaggio);

//         }

//     }

//     // metodo per aggiornare i dati meteo

//     public void AggiornaMeteo(string dati)
//     {
//         Console.WriteLine($"Nuovo aggironamento");
//         Console.WriteLine($"Dati ricevuti: {dati}\n");

//         // notifica tutti gli osservatori

//         Notifica(dati);
//     }

// }

// // observer concreti

// class DisplayConsole : IObserver
// {
//     private string nome;

//     public DisplayConsole(string nome)
//     {
//         this.nome = nome;
//     }

//     public void Aggiorna(string messaggio)
//     {
//         Console.WriteLine($"{nome}");
//         Console.WriteLine($"Meteo aggiornato: {messaggio}");


//     }
// }

// class DisplayMobile : IObserver
// {
//     private string nome;

//     public DisplayMobile(string nome)
//     {
//         this.nome = nome;
//     }

//     public void Aggiorna(string messaggio)
//     {
//         Console.WriteLine($"{nome}");
//         Console.WriteLine($"Notifica:{messaggio}");


//     }
// }


// class Programma
// {
//     static void Main(string[]args)
//     {
//         Console.WriteLine($"===Sistema meteo==");

//         // centro meteo (soggetto)

//         CentroMeteo centroMeteo = new CentroMeteo();

//         // observer (display)

//         DisplayConsole displayDesktop = new DisplayConsole("Display Desktop");
//         DisplayMobile displayApp = new DisplayMobile("App Mobile");

//         // registro gli observer 
//         Console.WriteLine("Registrazione degli osservatori\n");
//         centroMeteo.Registra(displayDesktop);
//         centroMeteo.Registra(displayApp);

//         Console.WriteLine("Sistema pronto, inserisci i dati meteo");

//         bool continua = true;
        
//         while (continua)
//         {
//             Console.WriteLine("===MENU===");
//             Console.WriteLine("1.Inserisci nuovi dati meteo");
//             Console.WriteLine("2.Aggiungi un nuovo observer");
//             Console.WriteLine("3.Esci");
//             Console.Write("Scegli un'opzione: ");
            
//             string scelta = Console.ReadLine();
//             Console.WriteLine();
            
//             switch (scelta)
//             {
//                 case "1":
//                     Console.Write("Inserisci i dati meteo: ");
//                     string dati = Console.ReadLine();
                    
//                     if (!string.IsNullOrEmpty(dati))
//                     {
//                         Console.WriteLine();
//                         centroMeteo.AggiornaMeteo(dati);
//                     }
//                     else
//                     {
//                         Console.WriteLine("Dati non validi!");
//                     }
//                     break;
                    
//                 case "2":
//                     Console.WriteLine("Che tipo di display vuoi aggiungere?");
//                     Console.WriteLine("1 - Display Console");
//                     Console.WriteLine("2 - Display Mobile");
//                     Console.Write("Scelta: ");
//                     string tipoDisplay = Console.ReadLine();
                    
//                     Console.Write("Nome del display: ");
//                     string nomeDisplay = Console.ReadLine();
                    
//                     if (tipoDisplay == "1")
//                     {
//                         centroMeteo.Registra(new DisplayConsole(nomeDisplay));
//                     }
//                     else if (tipoDisplay == "2")
//                     {
//                         centroMeteo.Registra(new DisplayMobile(nomeDisplay));
//                     }
//                     break;
                    
//                 case "3":
//                     Console.WriteLine("Arrivederci");
//                     continua = false;
//                     break;
                    
//                 default:
//                     Console.WriteLine("Opzione non valida!");
//                     break;
//             }
            
//             if (continua)
//             {
//                 Console.WriteLine("\nPremi un tasto per continuare...");
//                 Console.ReadKey();
//             }
//         }
//     }
// }

