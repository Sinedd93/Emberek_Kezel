using Emberek_Project.Data;
using Emberek_Project.Models;

namespace Emberek_Project.Service
{
    public class Services
    {
        #region Adattagok
        private readonly ABKezelo ab;
        #endregion

        #region Konstruktor
        public Services(ABKezelo ab)
        {
            this.ab = ab;
        }
        public List<Emberek> ABEmberek()
        {
            return ab.GetEmberek();
        }
        #endregion

        #region Alprogramok
        public string AddEmber(string nev,DateTime szulido,double sulykg,double magassagcm)
        {
            try
            {
                Emberek uj = new Emberek()
                {
                    
                    Nev = nev,
                    SzulIdo = szulido,
                    SulyKg = sulykg,
                    MagassagCm = magassagcm
                };

                ab.AddEmber(uj);

                

                return null;
            }
            catch(ArgumentException ex)
            {
                return ex.Message;
            }
        }
        public string UpdateEmber(int id, string nev, DateTime szulido, double sulykg, double magassagcm)
        {
            try
            {
                Emberek update = new Emberek()
                {
                    Id = id,
                    Nev = nev,
                    SzulIdo = szulido,
                    SulyKg = sulykg,
                    MagassagCm = magassagcm
                };

                ab.UpdateEmber(update);

                return null;
            }
            catch(ArgumentException ex)
            {
                return ex.Message;
            }
        }
        public string DeleteEmber(int id)
        {
            try
            {
                //if(ab.GetEmberek().FirstOrDefault(e => e.Id == id) == null)
                //{
                //    throw new ArgumentException("Nincs ilyen ID-val ember!");
                //}

                List<Emberek> list = ab.GetEmberek();

                if(list.Count == 0)
                {
                    return $"Nincs egy ember sem a listában!";
                }

                if(list.Count >= 1)
                {
                    if(list.FirstOrDefault(e => e.Id == id) == null)
                    {
                        return $"Nincs ilyen ID-val ember!";
                    }

                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i].Id == id)
                        {
                            ab.DeleteEmber(id);
                        }
                    }
                }

                return null;
            }
            catch(ArgumentException ex)
            {
                return ex.Message;
            }
        }
        #endregion


    }
}
