using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDD_Jeux_WPF.Services.Interfaces;

namespace BDD_Jeux_WPF.Services.Interfaces
{
    public interface IDialogService
    {
        void ShowMessage(string message, string title = "Information");

        void ShowError(string message, string title = "Erreur");

        void ShowWarning(string message, string title = "Avertissement");

        bool ShowConfirmation(string message, string title = "Confirmation");
    }
}
