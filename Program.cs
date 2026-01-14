namespace Progetto_Simulazione_Partita_Di_Calcio
{
    internal class Program
    {
        static Random random = new Random();//inizializzo funzione randomn

        // Genera la potenza dei giocatori
        static void GeneraGiocatori(int[] squadra)
        {
            for (int i = 0; i < squadra.Length; i++)
            {
                squadra[i] = random.Next(30, 101);
            }
        }

        // Calcola la potenza totale
        static int CalcolaPotenza(int[] titolari)
        {
            int totale = 0;

            for (int i = 0; i < titolari.Length; i++)
            {
                totale = totale + titolari[i];
            }

            return totale;
        }

        // Gestione gol
        static void Gol(int minuto, int[] titolariA, int[] titolariB, ref int golA, ref int golB, ref int ultimoGol)
        {
            int potA = CalcolaPotenza(titolariA);
            int potB = CalcolaPotenza(titolariB);
            int totalePotenza = potA + potB;

            int probabilita = random.Next(totalePotenza);

            if (probabilita < potA)
            {
                golA++;
                ultimoGol = minuto;

                for (int i = 0; i < titolariA.Length; i++)
                {
                    titolariA[i]++;
                }

                Console.WriteLine($"Minuto {minuto}: Gol Squadra A");
            }
            else
            {
                golB++;
                ultimoGol = minuto;

                for (int i = 0; i < titolariB.Length; i++)
                {
                    titolariB[i]++;
                }

                Console.WriteLine($"Minuto {minuto}: Gol Squadra B");
            }
        }

        // Cartellino giallo CON DOPPIO GIALLO
        static void CartellinoGiallo(int minuto, int[] titolari, int[] gialliGiocatori, string nome, ref int totGialli, ref int totRossi)
        {
            int indiceGiocatore = random.Next(titolari.Length);

            // se il giocatore è già espulso non succede nulla
            if (titolari[indiceGiocatore] == 0)
            {  return;

               titolari[indiceGiocatore] -= 5;
            }
            if (titolari[indiceGiocatore] < 0)
            {

                titolari[indiceGiocatore] = 0;
                gialliGiocatori[indiceGiocatore]++;
                totGialli++;
                Console.WriteLine($"Minuto {minuto}: Cartellino giallo {nome}, giocatore {indiceGiocatore}");
            }
           

            // secondo giallo = rosso automatico
            if (gialliGiocatori[indiceGiocatore] == 2)
            {
                titolari[indiceGiocatore] = 0;
                totRossi++;
                Console.WriteLine($"Minuto {minuto}: ESPULSIONE per doppio giallo {nome}, giocatore {indiceGiocatore}");
            }
        }

        // Cartellino rosso diretto
        static void CartellinoRosso(int minuto, int[] titolari, string nome, ref int totRossi)
        {
            int indiceGiocatore = random.Next(titolari.Length);
            titolari[indiceGiocatore] = 0;

            totRossi++;
            Console.WriteLine($"Minuto {minuto}: Espulsione {nome}, giocatore {indiceGiocatore}");
        }

        // Sostituzione
        static void Sostituzione(int minuto, int[] titolari, int[] panchina, string nome, ref int totSost)
        {
            if (totSost >= 5)
            {
                Console.WriteLine($"Minuto {minuto}: Nessuna sostituzione disponibile per {nome}");
                return;
            }

            int indiceTitolare = random.Next(titolari.Length);
            int indicePanchina = random.Next(panchina.Length);

            int temp = titolari[indiceTitolare];
            titolari[indiceTitolare] = panchina[indicePanchina];
            panchina[indicePanchina] = temp;

            totSost++;
            Console.WriteLine($"Minuto {minuto}: {nome} effettua una sostituzione");
        }

        // Infortunio
        static void Infortunio(int minuto, int[] titolari, string nome, ref int totInf)
        {
            int indiceGiocatore = random.Next(titolari.Length);
            titolari[indiceGiocatore] -= random.Next(15, 21);

            if (titolari[indiceGiocatore] < 0)
            {
                titolari[indiceGiocatore] = 0;
            }

            totInf++;
            Console.WriteLine($"Minuto {minuto}: Infortunio {nome}, giocatore {indiceGiocatore}");
        }

        // Stanchezza
        static void Stanchezza(int[] titolari)
        {
            for (int i = 0; i < titolari.Length; i++)
            {
                if (titolari[i] > 0)
                {
                    titolari[i] -= 2;
                }

                if (titolari[i] < 0)
                {
                    titolari[i] = 0;
                }
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("SIMULAZIONE PARTITA DI CALCIO");
            Console.WriteLine("Premi un tasto per incominciare...");
            Console.ReadLine();

            int[] titolariA = new int[11];
            int[] panchinaA = new int[5];
            int[] titolariB = new int[11];
            int[] panchinaB = new int[5];

            int[] gialliGiocatoriA = new int[11];
            int[] gialliGiocatoriB = new int[11];

            GeneraGiocatori(titolariA);
            GeneraGiocatori(titolariB);
            GeneraGiocatori(panchinaA);
            GeneraGiocatori(panchinaB);


            //stampa giocatori
            Console.WriteLine("------------------------------------------------------");
            for (int i=0;i< 11; i++)//stampo giocatori squadra a
            {
               Console.WriteLine($"Giocatore {i} Squadra A Potenza: {titolariA[i]}");
                Console.WriteLine();
               
            }
            Console.WriteLine("------------------------------------------------------");
            for (int i = 0; i < 11; i++)//stampo giocatori squadra b
            {
               
                Console.WriteLine($"Giocatore {i} Squadra B Potenza: {titolariB[i]}");
                Console.WriteLine();
            }
            Console.WriteLine("------------------------------------------------------");
            Console.WriteLine("Premi un tasto per incominciare...");
            Console.ReadLine();

            //inizializzo variabili
            int golA = 0, golB = 0;
            int gialliA = 0, gialliB = 0;
            int rossiA = 0, rossiB = 0;
            int sostA = 0, sostB = 0;
            int infortuniA = 0, infortuniB = 0;
            int ultimoGol = -1;

            int recupero = random.Next(1, 6);

            for (int minuto = 1; minuto <= 90 + recupero; minuto++)
            {
                int evento = random.Next(1, 11);//random eventi da 1 a 10

                if (evento == 1)
                {
                    Gol(minuto, titolariA, titolariB, ref golA, ref golB, ref ultimoGol);

                }
                else if (evento == 2)
                {
                    CartellinoGiallo(minuto, titolariA, gialliGiocatoriA, "Squadra A", ref gialliA, ref rossiA);

                }
                else if (evento == 3)
                {
                    CartellinoGiallo(minuto, titolariB, gialliGiocatoriB, "Squadra B", ref gialliB, ref rossiB);

                }
                else if (evento == 4)
                { 
                    CartellinoRosso(minuto, titolariA, "Squadra A", ref rossiA); 
                }

                else if (evento == 5)
                { 
                    CartellinoRosso(minuto, titolariB, "Squadra B", ref rossiB);
                }

                else if (evento == 6)
                { 
                    Sostituzione(minuto, titolariA, panchinaA, "Squadra A", ref sostA); 
                }

                else if (evento == 7)
                { 
                    Sostituzione(minuto, titolariB, panchinaB, "Squadra B", ref sostB); 
                }

                else if (evento == 8)
                { 
                    Infortunio(minuto, titolariA, "Squadra A", ref infortuniA); 
                }

                else if (evento == 9)
                {
                    Infortunio(minuto, titolariB, "Squadra B", ref infortuniB);
                }
                else
                { Console.WriteLine($"Minuto {minuto}: Nessun evento"); }

                    //stanchezza squadre in gioco sul campo 
                    if (minuto % 15 == 0)// modulo 
                    {
                        Stanchezza(titolariA);
                        Stanchezza(titolariB);
                    }
                    Console.WriteLine();
                }

                    Console.WriteLine();
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine("Statistiche finali");
                    Console.WriteLine();
                    Console.WriteLine($"Risultato: Squadra A {golA} - {golB} Squadra B");
                    Console.WriteLine();
                    Console.WriteLine($"Squadra A: Gialli {gialliA}, Rossi {rossiA}, Sost {sostA}, Infortuni {infortuniA}");
                    Console.WriteLine();
                    Console.WriteLine($"Squadra B: Gialli {gialliB}, Rossi {rossiB}, Sost {sostB}, Infortuni {infortuniB}");
                    Console.WriteLine();
                    Console.WriteLine($"Potenza finale A: {CalcolaPotenza(titolariA)}");
                    Console.WriteLine();
                    Console.WriteLine($"Potenza finale B: {CalcolaPotenza(titolariB)}");
                    Console.WriteLine();
                    Console.WriteLine($"Ultimo gol al minuto: {ultimoGol}");
                    Console.WriteLine("--------------------------------------------------");
                }
                }
                }
