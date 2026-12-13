using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//Eigene Using
using VM = MeisterGeister.ViewModel.Inventar.InventarViewModel;

namespace MeisterGeister.Model.Service
{
    public class InventarService : ServiceBase
    {
        private List<Model.Ausrüstung> _waffenAusrüstungListe;

        #region //EIGENSCHAFTEN

        public List<Model.Ausrüstung> AusruestungListe
        {
            get { return Context.Ausrüstung.Where(s => s.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).ToList(); }
        }
        public List<Model.Ausrüstung> WaffenAusrüstungListe
        {
            get
            {
                if (_waffenAusrüstungListe == null)
                {
                    _waffenAusrüstungListe = Context.Ausrüstung
                        .Include("Waffe")
                        .Include("Fernkampfwaffe")
                        .Where(a => a.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv) &&
                            (a.Waffe != null || a.Fernkampfwaffe != null))
                        .OrderBy(a => a.Name)
                        .ToList();
                }
                return _waffenAusrüstungListe;
            }
        }
        public List<Model.Held_Ausrüstung> HeldZuAusruestungListe
        {
            get { return Liste<Held_Ausrüstung>(); }
        }

        public Model.Ausrüstung FindAusrüstungByGUID(Guid ausrüstungGUID)
        {
            return Context.Ausrüstung
                .Include("Waffe")
                .Include("Waffe.Talent")
                .Include("Fernkampfwaffe")
                .Include("Fernkampfwaffe.Talent")
                .FirstOrDefault(a => a.AusrüstungGUID == ausrüstungGUID);
        }

        public List<Model.Waffe> WaffeListe
        {
            get { return Context.Waffe.Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy((w)=>w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Schild> SchildListe
        {
            get
            {
                return Context.Schild.Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy((w) => w.Ausrüstung.Name).ToList();
            }
        }

        public List<Model.Fernkampfwaffe> FernkampfwaffeListe
        {
            get { return Context.Fernkampfwaffe.Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy((w) => w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Rüstung> RuestungListe
        {
            get { return Context.Rüstung.Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy((w) => w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Waffe> BasarWaffeListe
        {
            get { return Context.Waffe.Include("Ausrüstung").Include("Talent").Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy(w => w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Fernkampfwaffe> BasarFernkampfwaffeListe
        {
            get { return Context.Fernkampfwaffe.Include("Ausrüstung").Include("Talent").Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy(w => w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Schild> BasarSchildListe
        {
            get { return Context.Schild.Include("Ausrüstung").Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy(w => w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Rüstung> BasarRuestungListe
        {
            get { return Context.Rüstung.Include("Ausrüstung").Where(s => s.Ausrüstung.Ausrüstung_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy(w => w.Ausrüstung.Name).ToList(); }
        }

        public List<Model.Munition> MunitionListe
        {
            get { return Context.Munition.Where(s => s.Munition_Setting.Any(a_s => a_s.Setting.Aktiv)).OrderBy((w) => w.Name).ToList(); }
        }

        public List<Model.Trageort> TrageortListe
        {
            get { return Liste<Trageort>(); }
        }

        public List<Model.Held_Inventar> HeldZuInventarListe
        {
            get { return Liste<Held_Inventar>(); }
        }

        public List<Model.Ausrüstungsset> AusrüstungsSets
        {
            get { return Liste<Ausrüstungsset>(); }
        }

        #endregion

        #region //KONSTRUKTOR

        public InventarService()
        {
        }

        public override int Save()
        {
            int result = base.Save();
            _waffenAusrüstungListe = null;
            return result;
        }

        public override void DiscardChanges()
        {
            base.DiscardChanges();
            _waffenAusrüstungListe = null;
        }

        #endregion

        #region //DATENBANKABFRAGEN

        #region //--VM.ITEM_LOADBYHELD

        public List<Held_Ausrüstung> LoadAusruestungByHeld(Held aHeld)
        {
            return Context.Held_Ausrüstung.Where(hw => hw.HeldGUID == aHeld.HeldGUID).ToList();
        }

        #endregion

        #region //--INSERT

        public bool InsertHeldAusruestung(Held_Ausrüstung aHA)
        {
            try
            {
                return base.Insert<Held_Ausrüstung>(aHA);
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region //--REMOVE

        public bool RemoveAusruestungVonHeld(Model.Held_Ausrüstung aHA)
        {
            try
            {
                return base.Delete<Held_Ausrüstung>(aHA);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool RemoveInventarVonHeld(Model.Held_Inventar aHI)
        {
            try
            {
                return base.Delete<Held_Inventar>(aHI);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool RemoveEmptySets()
        {
            try
            {
                bool result = true;
                foreach (Ausrüstungsset emptySet in Context.Ausrüstungsset.Where((set) => set.Held_Ausrüstung.Count == 0))
                    result &= base.Delete<Ausrüstungsset>(emptySet);
                return result;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region //--UPDATE

        public bool UpdateHeldAusruestung(Model.Held_Ausrüstung aHA)
        {
            try
            {
                return base.Update<Held_Ausrüstung>(aHA);
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateHeldInventar(Model.Held_Inventar aHI)
        {
            try
            {
                return base.Update<Held_Inventar>(aHI);
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #endregion

    }
}
