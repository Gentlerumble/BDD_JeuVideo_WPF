using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_Ventes : INotifyPropertyChanged
    {
        private int _IDVENTE;
        private string _JEUX;
        private int _IDACHETEUR;
        private decimal _PRIX;
        private DateTime _DATEVENTE;

        #region Accesseurs

        public int IDVENTE
        {
            get => _IDVENTE;
            set
            {
                if (_IDVENTE == value) return;
                _IDVENTE = value;
                OnPropertyChanged();
            }
        }

        public string JEUX
        {
            get => _JEUX;
            set
            {
                if (_JEUX == value) return;
                _JEUX = value;
                OnPropertyChanged();
            }
        }

        public int IDACHETEUR
        {
            get => _IDACHETEUR;
            set
            {
                if (_IDACHETEUR == value) return;
                _IDACHETEUR = value;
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

        public DateTime DATEVENTE
        {
            get => _DATEVENTE;
            set
            {
                if (_DATEVENTE == value) return;
                _DATEVENTE = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Constructeurs

        public C_Ventes() { }

        public C_Ventes(int IDVENTE, string JEUX, int IDACHETEUR, decimal PRIX, DateTime DATEVENTE)
        {
            _IDVENTE = IDVENTE;
            _JEUX = JEUX;
            _IDACHETEUR = IDACHETEUR;
            _PRIX = PRIX;
            _DATEVENTE = DATEVENTE;
        }

        public C_Ventes(string JEUX, int IDACHETEUR, decimal PRIX, DateTime DATEVENTE)
        {
            _JEUX = JEUX;
            _IDACHETEUR = IDACHETEUR;
            _PRIX = PRIX;
            _DATEVENTE = DATEVENTE;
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
            return $"{IDVENTE} - {JEUX} | Acheteur: {IDACHETEUR} | {PRIX}€ on {DATEVENTE:dd/MM/yyyy}";
        }
    }
}
