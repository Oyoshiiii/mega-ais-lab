using BusinessLogic;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class SearchByIdVM : ViewModel
    {
        //написать саммари

        private ILogic _logic;

        public int Id
        {
            get
            {
                return _id;
            }
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }
        private int _id;

        public string Message
        {
            get
            {
                return _message;
            }
            private set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }
        private string _message;

        public ICommand SearchCommand { get; private set; }

        public SearchByIdVM(ILogic logic)
        {
            _logic = logic;
            Message = "";
        }

        public override void ReadyVM(Action<ViewModel> callback)
        {
            SearchCommand = new RelayCommand(Search);

            callback(this);
        }

        private void Search()
        {
            var prosthesis = _logic.GetProsthesisById(Id);

            if (prosthesis == null)
            {
                Message = "Протез с таким Id не найден";
            }
            else
            {
                Message = $"Id: {prosthesis.Id}\n" +
                    $"Название модели: {prosthesis.ModelName}\n" +
                    $"Часть тела: {prosthesis.BodyPart}\n" +
                    $"% потери рассудка: {prosthesis.PercentOfSanityLoss}\n" +
                    $"Баффы: {prosthesis.BuffDescription}\n" +
                    $"Дебаффы: {prosthesis.DebuffDescription}\n" +
                    $"Место нахождения: {prosthesis.Origin}";
            }
        }
    }
}
