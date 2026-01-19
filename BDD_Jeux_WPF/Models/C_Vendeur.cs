using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_Vendeur : INotifyPropertyChanged
    {
        private int _IDVENDEUR;
        private string _NOM;
        private string _PRENOM;
        private string _EMAIL;
        private string _TELEPHONE;
        private string _ADRESSE;
        private string _VILLE;
        private string _PAYS;
        private string _GENRE;

        #region Accesseurs
        public int IDVENDEUR
        {
            get => _IDVENDEUR;
            set
            {
                if (_IDVENDEUR == value) return;
                _IDVENDEUR = value;
                OnPropertyChanged();
            }
        }

        public string NOM
        {
            get => _NOM;
            set
            {
                if (_NOM == value) return;
                _NOM = value;
                OnPropertyChanged();
            }
        }

        public string PRENOM
        {
            get => _PRENOM;
            set
            {
                if (_PRENOM == value) return;
                _PRENOM = value;
                OnPropertyChanged();
            }
        }

        public string EMAIL
        {
            get => _EMAIL;
            set
            {
                if (_EMAIL == value) return;
                _EMAIL = value;
                OnPropertyChanged();
            }
        }

        public string TELEPHONE
        {
            get => _TELEPHONE;
            set
            {
                if (_TELEPHONE == value) return;
                _TELEPHONE = value;
                OnPropertyChanged();
            }
        }

        public string ADRESSE
        {
            get => _ADRESSE;
            set
            {
                if (_ADRESSE == value) return;
                _ADRESSE = value;
                OnPropertyChanged();
            }
        }

        public string VILLE
        {
            get => _VILLE;
            set
            {
                if (_VILLE == value) return;
                _VILLE = value;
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

        public string GENRE
        {
            get => _GENRE;
            set
            {
                if (_GENRE == value) return;
                _GENRE = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Constructeurs

        public C_Vendeur()
        {
        }

        public C_Vendeur(string NOM, string PRENOM, string EMAIL, string TELEPHONE, string ADRESSE, string VILLE, string PAYS, string GENRE)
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

        public C_Vendeur(int IDVENDEUR, string NOM, string PRENOM, string EMAIL, string TELEPHONE, string ADRESSE, string VILLE, string PAYS, string GENRE)
        {
            _IDVENDEUR = IDVENDEUR;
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
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion

        public override string ToString()
        {
            return $"{IDVENDEUR} - {NOM} {PRENOM}";
        }
    }
}
