namespace VideoGiochi
{
    public partial class Form1 : Form
    {
        // Lista dei giocatori che si sono registrati
        List<Giocatore> Partecipanti = new List<Giocatore>();
        // Lista dei videogiochi totali possibili da fare
        List<Videogiochi> Giochi = new List<Videogiochi>();
        // Lista dei giocatori che stanno attualmente giocando
        List<Giocatore> Ora = new List<Giocatore>();
        // Creazione e inizializzazione del gioco Tris
        Videogiochi Gioco1 = new Videogiochi("Tris", "Strategia", 2, 0, 0);
        // Creazione e inizializzazione del gioco MorraCinese
        Videogiochi Gioco2 = new Videogiochi("MorraCinese", "Giochi di mano", 2, 0, 0);
        // Creazione e inizializzazione del gioco Yandere Simulator
        Videogiochi Gioco3 = new Videogiochi("Yandere Simulator", "Violenza", 1, 0, 0);
        // Creazione e inizializzazione del gioco Fortnite
        Videogiochi Gioco4 = new Videogiochi("Fortnite", "Violenza", 10, 0, 0);
        // Creazione e inizializzazione del gioco Brawl Stars
        Videogiochi Gioco5 = new Videogiochi("Brawl Stars", "Combattimento", 10, 0, 0);
        // Creazione e inizializzazione del gioco Doki Doki Literature Club
        Videogiochi Gioco6 = new Videogiochi("Doki Doki Literature Club", "Dating Sim", 1, 0, 0);
        // Creazione e inizializzazione del gioco Tomodachi Life
        Videogiochi Gioco7 = new Videogiochi("Tomodachi Life", "Life Simulator", 1, 0, 0);
        // Creazione e inizializzazione del gioco Animal Crossing
        Videogiochi Gioco8 = new Videogiochi("Animal Crossing", "Life Simulator", 2, 0, 0);
        // Creazione e inizializzazione del gioco Life is Strange
        Videogiochi Gioco9 = new Videogiochi("Life is Strange", "Avventura", 1, 0, 0);
        // Creazione e inizializzazione del gioco The NOexistenceN of you AND me
        Videogiochi Gioco10 = new Videogiochi("The NOexistenceN of you AND me", "Psicologico", 1, 0, 0);
        // Giocatori inseriti
        int GN = 0;
        // riga della cella cliccata
        int riga;
        // colonna della cella cliccata
        int colonna;
        List<string> Listarisultati = new List<string>();

        struct Giocatore
        {
            public string nickname;
            public string nome;
            public string cognome;
        }

        struct Videogiochi
        {
            public string titolo;
            public string genere;
            public int GNecessari;
            public int vittorie;
            public int punteggio;
            public Videogiochi(string titolo, string genere, int GNecessari, int vittorie, int punteggio)
            {
                this.titolo = titolo;
                this.genere = genere;
                this.GNecessari = GNecessari;
                this.vittorie = vittorie;
                this.punteggio = punteggio;
            }
        }

        public Form1()
        {
            InitializeComponent();
            // Aggiunta del tris alla lista giochi
            Giochi.Add(Gioco1);
            // Aggiunta della MorraCinese alla lista giochi
            Giochi.Add(Gioco2);
            // Aggiunta di YandereSimulator alla lista giochi
            Giochi.Add(Gioco3);
            // Aggiunta di Fortnite alla lista giochi
            Giochi.Add(Gioco4);
            // Aggiunta di Brawl Stars alla lista giochi
            Giochi.Add(Gioco5);
            // Aggiunta di Doki Doki Literature Club alla lista giochi
            Giochi.Add(Gioco6);
            // Aggiunta di Tomodachi Life alla lista giochi
            Giochi.Add(Gioco7);
            // Aggiunta di Animal Crossing alla lista giochi
            Giochi.Add(Gioco8);
            // Aggiunta di Life is Strange alla lista giochi
            Giochi.Add(Gioco9);
            // Aggiunta di The NOexistenceN of you AND me alla lista giochi
            Giochi.Add(Gioco10);
            // Aggiunta delle scelte sulla combobox per mostrare le classifiche
            VisualizzaListaGiochi();
            // Aggiunta dei giochi tra le scelte
            InserisciGiochi();
        }

        void VisualizzaListaGiochi()
        {
            comboScelta.Items.Add("Giocatori");
            for (int i = 0; i < Giochi.Count; i++)
            {
                comboScelta.Items.Add(Giochi[i].titolo);
            }
        }

        void InserisciGiochi()
        {
            for (int i = 0; i < Giochi.Count; i++)
            {
                comboGiochi.Items.Add(Giochi[i].titolo);
            }
        }

        void MostraClassifica()
        {
            if (btnMostra.Text == "Mostra")
            {
                listClassifica.Visible = true;
                string verifica = comboScelta.SelectedItem.ToString();
                string Gioco;
                switch (verifica)
                {
                    case "Giocatori":
                        StampaGiocatori();
                        break;
                    case "Tris":
                        Gioco = "Tris";
                        StampaListaGiochi(Gioco);
                        break;
                    case "MorraCinese":
                        Gioco = "MorraCinese";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Yandere Simulator":
                        Gioco = "Yandere Simulator";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Fortnite":
                        Gioco = "Fortnite";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Brawl Stars":
                        Gioco = "Brawl Stars";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Doki Doki Literature Club":
                        Gioco = "Doki Doki Literature";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Tomodachi Life":
                        Gioco = "Tomodachi Life";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Animal Crossing":
                        Gioco = "Animal Crossing";
                        StampaListaGiochi(Gioco);
                        break;
                    case "Life is Strange":
                        Gioco = "Life is Strange";
                        StampaListaGiochi(Gioco);
                        break;
                    case "The NOexistenceN of you AND me":
                        Gioco = "The NOexistenceN of you AND me";
                        StampaListaGiochi(Gioco);
                        break;
                }
                btnMostra.Text = "Nascondi";
            }
            else
            {
                btnMostra.Text = "Mostra";
                listClassifica.Visible = false;
            }
        }

        void StampaListaGiochi(string titolo)
        {
            string Giocatore;
            string[] Info;
            if (Listarisultati.Count == 0)
            {
                listClassifica.Items.Clear();
                listClassifica.Items.Add("Nessuno ha giocato a " + titolo);
            }
            else
            {
                listClassifica.Items.Clear();
                for (int i = 0; i < Listarisultati.Count; i++)
                {
                    Giocatore = Listarisultati[i];
                    if (Giocatore.Contains(titolo))
                    {
                        Info = Giocatore.Split(',');
                        listClassifica.Items.Add(titolo + " Giocatore: " + Info[0] + " Vittorie: " + Info[1]);
                    }
                }
            }
        }

        List<Giocatore> AggiungiGiocatori(Label lb)
        {
            lb.Text = "";
            Giocatore G = new Giocatore();
            if (textNickname.Text != string.Empty && textNome.Text != string.Empty && textCognome.Text != string.Empty)
            {
                G.nickname = textNickname.Text;
                G.nome = textNome.Text;
                G.cognome = textCognome.Text;
                for (int i = 0; i < Ora.Count; i++)
                {
                    if (Ora[i].nome == G.nome && Ora[i].nickname == G.nickname && Ora[i].cognome == G.cognome)
                    {
                        lb.Text = "Questo giocatore è gia stato inserito!";
                        return Ora;
                    }
                }
                GN++;
                string game = comboGiochi.SelectedItem.ToString();
                if (ControlloGiocatori(game) + 1 > GN)
                {
                    Ora.Add(G);
                    if (GN == ControlloGiocatori(game))
                    {
                        btnGioca.Enabled = true;
                    }
                }
                else
                {
                    lb.Text = "Hai aggiunto troppi giocatori!";
                    return Ora;
                }
            }
            else
            {
                lb.Text = "";
                lb.Text = "Completa tutto il quesito per la registrazione";
            }
            return Ora;
        }

        int ControlloGiocatori(string Gioco)
        {
            int persone = 0;
            switch (Gioco)
            {
                case "Tris":
                    persone = Gioco1.GNecessari;
                    break;
                case "MorraCinese":
                    persone = Gioco2.GNecessari;
                    break;
                case "Yandere Simulator":
                    persone = Gioco3.GNecessari;
                    break;
                case "Fortnite":
                    persone = Gioco4.GNecessari;
                    break;
                case "Brawl Stars":
                    persone = Gioco5.GNecessari;
                    break;
                case "Doki Doki Literature Club":
                    persone = Gioco6.GNecessari;
                    break;
                case "Tomodachi Life":
                    persone = Gioco7.GNecessari;
                    break;
                case "Animal Crossing":
                    persone = Gioco8.GNecessari;
                    break;
                case "Life is Strange":
                    persone = Gioco9.GNecessari;
                    break;
                case "The NOexistenceN of you AND me":
                    persone = Gioco10.GNecessari;
                    break;
            }
            return persone;
        }

        void StampaGiocatori()
        {
            if (Partecipanti.Count == 0)
            {
                listClassifica.Items.Clear();
                listClassifica.Items.Add("Non ci sono giocatori");
            }
            else
            {
                listClassifica.Items.Clear();
                for (int i = 0; i < Partecipanti.Count; i++)
                {
                    listClassifica.Items.Add("Giocatore: " + Partecipanti[i].nickname);
                }
            }
        }

        void PresentaProfilo()
        {
            comboGiochi.Enabled = false;
            btnScegli.Enabled = false;
            NicknameLabel.Visible = true;
            NomeLabel.Visible = true;
            CognomeLabel.Visible = true;
            textNickname.Visible = true;
            textNome.Visible = true;
            textCognome.Visible = true;
            btnGioca.Visible = true;
            btnAggiungi.Visible = true;
        }
        List<string> Round(string titolo)
        {
            int n = ControlloGiocatori(titolo);
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            label6.Visible = true;
            label7.Visible = true;
            label8.Visible = true;
            label9.Visible = true;
            label10.Visible = true;
            btnEsci.Visible = true;
            btnRivincita.Visible = true;
            string titolo2 = comboGiochi.SelectedItem.ToString();
            switch (n)
            {
                case 1:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 2:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 3:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 4:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 5:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 6:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 7:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 8:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 9:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
                case 10:
                    CaricaPunteggi(label1, label2, label3, label4, label5, label6, label7, label8, label9, label10, n, titolo2);
                    break;
            }
            return Listarisultati;
        }

        List<string> CaricaPunteggi(Label lb, Label lc, Label lv, Label lp, Label lx, Label ly, Label lk, Label lo, Label lr, Label ls, int n, string titolo)
        {
            Random r = new Random();
            string InfoGiocatore;
            int vittorie;
            int punteggio;
            if (n == 1)
            {
                vittorie = r.Next(0, 100);
                punteggio = r.Next(0, 100000);
                lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                InfoGiocatore = Ora[0].nickname + "," + vittorie + "," + punteggio;
                Listarisultati.Add(InfoGiocatore);
            }
            else if (n == 2)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 3)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 4)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 5)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 5)
                    {
                        lx.Text = "Gioco: " + titolo + " Giocatore: " + Ora[4].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[4].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 6)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 5)
                    {
                        lx.Text = "Gioco: " + titolo + " Giocatore: " + Ora[4].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[4].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 6)
                    {
                        ly.Text = "Gioco: " + titolo + " Giocatore: " + Ora[5].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[5].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 7)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 5)
                    {
                        lx.Text = "Gioco: " + titolo + " Giocatore: " + Ora[4].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[4].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 6)
                    {
                        ly.Text = "Gioco: " + titolo + " Giocatore: " + Ora[5].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[5].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 7)
                    {
                        lk.Text = "Gioco: " + titolo + " Giocatore: " + Ora[6].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[6].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 8)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 5)
                    {
                        lx.Text = "Gioco: " + titolo + " Giocatore: " + Ora[4].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[4].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 6)
                    {
                        ly.Text = "Gioco: " + titolo + " Giocatore: " + Ora[5].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[5].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 7)
                    {
                        lk.Text = "Gioco: " + titolo + " Giocatore: " + Ora[6].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[6].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 8)
                    {
                        lo.Text = "Gioco: " + titolo + " Giocatore: " + Ora[7].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[7].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else if (n == 9)
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 5)
                    {
                        lx.Text = "Gioco: " + titolo + " Giocatore: " + Ora[4].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[4].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 6)
                    {
                        ly.Text = "Gioco: " + titolo + " Giocatore: " + Ora[5].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[5].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 7)
                    {
                        lk.Text = "Gioco: " + titolo + " Giocatore: " + Ora[6].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[6].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 8)
                    {
                        lo.Text = "Gioco: " + titolo + " Giocatore: " + Ora[7].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[7].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 9)
                    {
                        ls.Text = "Gioco: " + titolo + " Giocatore: " + Ora[8].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[8].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            else
            {
                for (int i = 1; i < n + 1; i++)
                {
                    vittorie = r.Next(0, 100);
                    punteggio = r.Next(0, 100000);
                    if (i == 1)
                    {
                        lb.Text = "Gioco: " + titolo + " Giocatore: " + Ora[0].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[0].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 2)
                    {
                        lc.Text = "Gioco: " + titolo + " Giocatore: " + Ora[1].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[1].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 3)
                    {
                        lv.Text = "Gioco: " + titolo + " Giocatore: " + Ora[2].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[2].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 4)
                    {
                        lp.Text = "Gioco: " + titolo + " Giocatore: " + Ora[3].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[3].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 5)
                    {
                        lx.Text = "Gioco: " + titolo + " Giocatore: " + Ora[4].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[4].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 6)
                    {
                        ly.Text = "Gioco: " + titolo + " Giocatore: " + Ora[5].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[5].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 7)
                    {
                        lk.Text = "Gioco: " + titolo + " Giocatore: " + Ora[6].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[6].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 8)
                    {
                        lo.Text = "Gioco: " + titolo + " Giocatore: " + Ora[7].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[7].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 9)
                    {
                        lr.Text = "Gioco: " + titolo + " Giocatore: " + Ora[8].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[8].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                    if (i == 10)
                    {
                        ls.Text = "Gioco: " + titolo + " Giocatore: " + Ora[9].nickname + " Vittorie: " + vittorie + " Punteggio: " + punteggio;
                        InfoGiocatore = titolo + "," + Ora[9].nickname + "," + vittorie + "," + punteggio;
                        Listarisultati.Add(InfoGiocatore);
                    }
                }
            }
            return Listarisultati;
        }

        void PulisciSchermata()
        {
            comboScelta.Visible = false;
            btnMostra.Visible = false;
            if (listClassifica.Visible != false)
            {
                listClassifica.Enabled = false;
            }
            VideoGiochiLabel.Visible = false;
            comboGiochi.Visible = false;
            btnScegli.Visible = false;
            NicknameLabel.Visible = false;
            NomeLabel.Visible = false;
            CognomeLabel.Visible = false;
            textCognome.Visible = false;
            textNome.Visible = false;
            textNickname.Visible = false;
            btnAggiungi.Visible = false;
            btnGioca.Visible = false;
            Attenzione.Visible = false;
            Attenzione.Text = "";
        }

        void Rimetti()
        {
            comboScelta.Visible = true;
            btnMostra.Visible = true;
            VideoGiochiLabel.Visible = true;
            comboGiochi.Visible = true;
            comboGiochi.Enabled = true;
            btnScegli.Enabled = true;
            btnScegli.Visible = true;
            NicknameLabel.Visible = true;
            NomeLabel.Visible = true;
            CognomeLabel.Visible = true;
            textCognome.Visible = true;
            textCognome.Text = "";
            textNome.Visible = true;
            textNome.Text = "";
            textNickname.Visible = true;
            textNickname.Text = "";
            comboGiochi.Text = "";
            comboScelta.Text = "";
            btnAggiungi.Visible = true;
            btnGioca.Visible = true;
            btnGioca.Enabled = false;
            Attenzione.Visible = true;
        }

        void TogliSchermata()
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
            label8.Visible = false;
            label9.Visible = false;
            label10.Visible = false;
            btnEsci.Visible = false;
            btnRivincita.Visible = false;
        }

        private void btnMostra_Click(object sender, EventArgs e)
        {
            MostraClassifica();
        }

        private void btnAggiungi_Click(object sender, EventArgs e)
        {
            AggiungiGiocatori(Attenzione);
        }

        private void btnGioca_Click(object sender, EventArgs e)
        {
            PulisciSchermata();
            string game = comboGiochi.SelectedItem.ToString();
            Round(game);
        }

        private void btnScegli_Click(object sender, EventArgs e)
        {
            PresentaProfilo();
        }

        private void btnRivincita_Click(object sender, EventArgs e)
        {
            string game = comboGiochi.SelectedItem.ToString();
            Round(game);
        }

        private void btnEsci_Click(object sender, EventArgs e)
        {
            GN = 0;
            Partecipanti = Ora.ToList();
            Ora.Clear();
            Rimetti();
            TogliSchermata();
            btnSalva.Enabled = true;
        }

        void EsportaDati(string percorsofile, Label lb)
        {
            using (StreamWriter sw = new StreamWriter(percorsofile, false))
            {
                for (int i = 0; i < Listarisultati.Count; i++)
                {
                    string NC = Listarisultati[i];
                    sw.WriteLine(NC);
                }
            }
            lb.Text = "Dati salvati con successo.";
            Listarisultati.Clear();
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            string percorsofile = "GiochiSvolti.txt";
            EsportaDati(percorsofile, label11);
            btnSalva.Enabled = false;

        }

        private void btnVai_Click(object sender, EventArgs e)
        {

        }
    }
}
