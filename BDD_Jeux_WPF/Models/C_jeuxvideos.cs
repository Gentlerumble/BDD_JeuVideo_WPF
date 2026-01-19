using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_jeuxvideos : INotifyPropertyChanged
    {
        private int _IDJEUX;
        private string _TITRE;
        private int _CONSOLEID;
        private int _GENREID;
        private DateTime _DATESORTIE;
        private decimal _PRIX;
        private int _NOTE;
        private string _PAYS;

        #region Accesseurs
        public int IDJEUX
        {
            get => _IDJEUX;
            set
            {
                if (_IDJEUX == value) return;
                _IDJEUX = value;
                OnPropertyChanged();
            }
        }

        public string TITRE
        {
            get => _TITRE;
            set
            {
                if (_TITRE == value) return;
                _TITRE = value;
                OnPropertyChanged();
            }
        }

        public int CONSOLEID
        {
            get => _CONSOLEID;
            set
            {
                if (_CONSOLEID == value) return;
                _CONSOLEID = value;
                OnPropertyChanged();
            }
        }

        public int GENREID
        {
            get => _GENREID;
            set
            {
                if (_GENREID == value) return;
                _GENREID = value;
                OnPropertyChanged();
            }
        }

        public DateTime DATESORTIE
        {
            get => _DATESORTIE;
            set
            {
                if (_DATESORTIE == value) return;
                _DATESORTIE = value;
                OnPropertyChanged();
            }
        }

        public decimal PRIX
        {
            get => _PRIX;
            set
            {
                if (_PRIX == value) return;
                _PRIX = value;
                OnPropertyChanged();
            }
        }

        public int NOTE
        {
            get => _NOTE;
            set
            {
                if (_NOTE == value) return;
                _NOTE = value;
                OnPropertyChanged();
            }
        }

        public string PAYS
        {
            get => _PAYS;
            set
            {
                if (_PAYS == value) return;
                _PAYS = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructeurs

        public C_jeuxvideos()
        {
        }

        public C_jeuxvideos(string TITRE, int CONSOLEID, int GENREID, DateTime DATESORTIE, decimal PRIX, int NOTE, string PAYS)
        {
            _TITRE = TITRE;
            _CONSOLEID = CONSOLEID;
            _GENREID = GENREID;
            _DATESORTIE = DATESORTIE;
            _PRIX = PRIX;
            _NOTE = NOTE;
            _PAYS = PAYS;
        }

        public C_jeuxvideos(int IDJEUX, string TITRE, int CONSOLEID, int GENREID, DateTime DATESORTIE, decimal PRIX, int NOTE, string PAYS)
        {
            _IDJEUX = IDJEUX;
            _TITRE = TITRE;
            _CONSOLEID = CONSOLEID;
            _GENREID = GENREID;
            _DATESORTIE = DATESORTIE;
            _PRIX = PRIX;
            _NOTE = NOTE;
            _PAYS = PAYS;
        }

        #endregion

        #region INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public override string ToString()
        {
            return $"{IDJEUX} - {TITRE} ({PAYS})";
        }
    }
}
