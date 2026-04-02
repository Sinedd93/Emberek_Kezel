namespace Emberek_Project.Models
{
    public class Emberek
    {
        #region Adattagok
        private int id;
        private string nev;
        private DateTime szulIdo;
        private double sulyKg;
        private double magassagCm;
        #endregion

        #region Konstruktor
        public Emberek()
        {

        }
        public Emberek(int id,string nev, DateTime szulIdo, double sulyKg, double magassagCm)
        {
            this.Id = id;
            this.Nev = nev;
            this.SzulIdo = szulIdo;
            this.SulyKg = sulyKg;
            this.MagassagCm = magassagCm;
        }
        #endregion

        #region Tulajdonságok
        public string Nev
        {
            get => nev;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("A név megadása kötelező!");
                }
                else
                {
                    nev = value;
                }
            }
        }
        public DateTime SzulIdo
        {
            get => szulIdo;
            set
            {
                if(value > DateTime.Now)
                {
                    throw new ArgumentException("A születési idő nem lehet a jövőben!");
                }
                else
                {
                    szulIdo = value;
                }
            }
        }
        public double SulyKg
        {
            get => sulyKg;
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentException("A súlynak pozitív számnak kell lennie!");
                }
                else
                {
                    sulyKg = value;
                }
            }
        }
        public double MagassagCm
        {
            get => magassagCm;
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentException("A magasságnak pozitív számnak kell lennie!");
                }
                else
                {
                    magassagCm = value;
                }
            }
        }

        public int Id { get => id; set => id = value; }
        #endregion
    }
}
