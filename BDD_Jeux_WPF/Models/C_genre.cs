using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BDD_Jeux_WPF.Models
{
    public class C_genre : INotifyPropertyChanged
    {
        private int _IDGENRE;
        private string _NOM;

        #region Accesseurs

        public int IDGENRE
        {
            get => _IDGENRE;
            set
            {
                if (_IDGENRE == value) return;
                _IDGENRE = value;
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
        #endregion

        #region Constructeurs

        public C_genre()
        {
        }

        public C_genre(int IDGENRE, string NOM)
        {
            _IDGENRE = IDGENRE;
            _NOM = NOM;
        }

        public C_genre(string NOM)
        {
            _NOM = NOM;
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
            return $"{IDGENRE} - {NOM}";
        }
    }
}
