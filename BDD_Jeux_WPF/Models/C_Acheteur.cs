using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_Acheteur : INotifyPropertyChanged
    {
        private int _IDACHETEUR;
        private string _NOM;
        private string _PRENOM;
        private string _EMAIL;
        private string _TELEPHONE;
        private string _ADRESSE;
        private string _VILLE;
        private string _PAYS;
        private string _GENRE;

        #region Accesseurs

        public int IDACHETEUR
        {
            get => _IDACHETEUR;
            set
            {
                if (_IDACHETEUR == value) return;
                _IDACHETEUR = value;
                OnPropertyChanged(nameof(IDACHETEUR));
            }
        }

        public string NOM
        {
            get => _NOM;
            set
            {
                if (_NOM == value) return;
                _NOM = value;
                OnPropertyChanged(nameof(NOM));
            }
        }

        public string PRENOM
        {
            get => _PRENOM;
            set
            {
                if (_PRENOM == value) return;
                _PRENOM = value;
                OnPropertyChanged(nameof(PRENOM));
            }
        }

        public string EMAIL
        {
            get => _EMAIL;
            set
            {
                if (_EMAIL == value) return;
                _EMAIL = value;
                OnPropertyChanged(nameof(EMAIL));
            }
        }

        public string TELEPHONE
        {
            get => _TELEPHONE;
            set
            {
                if (_TELEPHONE == value) return;
                _TELEPHONE = value;
                OnPropertyChanged(nameof(TELEPHONE));
            }
        }

        public string ADRESSE
        {
            get => _ADRESSE;
            set
            {
                if (_ADRESSE == value) return;
                _ADRESSE = value;
                OnPropertyChanged(nameof(ADRESSE));
            }
        }

        public string VILLE
        {
            get => _VILLE;
            set
            {
                if (_VILLE == value) return;
                _VILLE = value;
                OnPropertyChanged(nameof(VILLE));
            }
        }

        public string PAYS
        {
            get => _PAYS;
            set
            {
                if (_PAYS == value) return;
                _PAYS = value;
                OnPropertyChanged(nameof(PAYS));
            }
        }

        public string GENRE
        {
            get => _GENRE;
            set
            {
                if (_GENRE == value) return;
                _GENRE = value;
                OnPropertyChanged(nameof(GENRE));
            }
        }

        #endregion

        #region Constructeurs

        public C_Acheteur()
        {
        }

        public C_Acheteur(string NOM, string PRENOM, string EMAIL, string TELEPHONE, string ADRESSE, string VILLE, string PAYS, string GENRE)
        {
            _NOM = NOM;
            _PRENOM = PRENOM;
            _EMAIL = EMAIL;
            _TELEPHONE = TELEPHONE;
            _ADRESSE = ADRESSE;
            _VILLE = VILLE;
            _PAYS = PAYS;
            _GENRE = GENRE;
        }

        public C_Acheteur(int IDACHETEUR, string NOM, string PRENOM, string EMAIL, string TELEPHONE, string ADRESSE, string VILLE, string PAYS, string GENRE)
        {
            _IDACHETEUR = IDACHETEUR;
            _NOM = NOM;
            _PRENOM = PRENOM;
            _EMAIL = EMAIL;
            _TELEPHONE = TELEPHONE;
            _ADRESSE = ADRESSE;
            _VILLE = VILLE;
            _PAYS = PAYS;
            _GENRE = GENRE;
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            var handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        public override string ToString()
        {
            return $"{IDACHETEUR} - {NOM} {PRENOM}";
        }
    }
}
