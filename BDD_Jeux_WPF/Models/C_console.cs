using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_console : INotifyPropertyChanged
    {
        private int _IDCONSOLE;
        private string _NOM;
        private string _CONSTRUCTEUR;
        private DateTime _DATESORTIE;

        #region Accesseurs
        public int IDCONSOLE
        {
            get => _IDCONSOLE;
            set
            {
                if (_IDCONSOLE == value) return;
                _IDCONSOLE = value;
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

        public string CONSTRUCTEUR
        {
            get => _CONSTRUCTEUR;
            set
            {
                if (_CONSTRUCTEUR == value) return;
                _CONSTRUCTEUR = value;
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
        #endregion

        #region Constructeurs

        public C_console()
        {
        }

        public C_console(int IDCONSOLE, string NOM, string CONSTRUCTEUR, DateTime DATESORTIE)
        {
            _IDCONSOLE = IDCONSOLE;
            _NOM = NOM;
            _CONSTRUCTEUR = CONSTRUCTEUR;
            _DATESORTIE = DATESORTIE;
        }

        public C_console(string NOM, string CONSTRUCTEUR, DateTime DATESORTIE)
        {
            _NOM = NOM;
            _CONSTRUCTEUR = CONSTRUCTEUR;
            _DATESORTIE = DATESORTIE;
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
            return $"{IDCONSOLE} - {NOM} ({CONSTRUCTEUR})";
        }
    }
}
