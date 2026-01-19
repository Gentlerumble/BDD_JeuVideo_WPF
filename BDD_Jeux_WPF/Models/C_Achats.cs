using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_Achats : INotifyPropertyChanged
    {
        private int _IDACHAT;
        private int _IDJEUX;
        private int _IDVENDEUR;
        private decimal _PRIX;
        private DateTime _DATEACHAT;

        #region Accesseurs

        public int IDACHAT
        {
            get => _IDACHAT;
            set
            {
                if (_IDACHAT == value) return;
                _IDACHAT = value;
                OnPropertyChanged(nameof(IDACHAT));
            }
        }

        public int IDJEUX
        {
            get => _IDJEUX;
            set
            {
                if (_IDJEUX == value) return;
                _IDJEUX = value;
                OnPropertyChanged(nameof(IDJEUX));
            }
        }

        public int IDVENDEUR
        {
            get => _IDVENDEUR;
            set
            {
                if (_IDVENDEUR == value) return;
                _IDVENDEUR = value;
                OnPropertyChanged(nameof(IDVENDEUR));
            }
        }

        public decimal PRIX
        {
            get => _PRIX;
            set
            {
                if (_PRIX == value) return;
                _PRIX = value;
                OnPropertyChanged(nameof(PRIX));
            }
        }

        public DateTime DATEACHAT
        {
            get => _DATEACHAT;
            set
            {
                if (_DATEACHAT == value) return;
                _DATEACHAT = value;
                OnPropertyChanged(nameof(DATEACHAT));
            }
        }

        #endregion

        #region Constructeurs

        public C_Achats() { }

        public C_Achats(int IDACHAT, int IDJEUX, int IDVENDEUR, decimal PRIX, DateTime DATEACHAT)
        {
            _IDACHAT = IDACHAT;
            _IDJEUX = IDJEUX;
            _IDVENDEUR = IDVENDEUR;
            _PRIX = PRIX;
            _DATEACHAT = DATEACHAT;
        }

        public C_Achats(int IDJEUX, int IDVENDEUR, decimal PRIX, DateTime DATEACHAT)
        {
            _IDJEUX = IDJEUX;
            _IDVENDEUR = IDVENDEUR;
            _PRIX = PRIX;
            _DATEACHAT = DATEACHAT;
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
            return $"IDACHAT: {IDACHAT} | IDJEUX: {IDJEUX} | IDVENDEUR: {IDVENDEUR} | PRIX: {PRIX} | DATEACHAT: {DATEACHAT:dd/MM/yyyy}";
        }
    }
}
