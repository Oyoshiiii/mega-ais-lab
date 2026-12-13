using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public abstract class ViewModel : INotifyPropertyChanged
    {
        //написать summary
        public event PropertyChangedEventHandler PropertyChanged;
        public abstract void ReadyVM(Action<ViewModel> callback);
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
