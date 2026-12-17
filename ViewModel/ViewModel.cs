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
        /// <summary>
        /// событие сообщающее что свойство было изменено
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// подготавливает ViewModel и сообщает о готовности
        /// </summary>
        /// <param name="callback">обратный вызов, принимающий ViewModel</param>
        public abstract void ReadyVM(Action<ViewModel> callback);

        /// <summary>
        /// вызов события сообщающее об изменении свойства
        /// </summary>
        /// <param name="propertyName">свойство которое было изменено</param>
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
