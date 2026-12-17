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
        private ILogic _logic;

        /// <summary>
        /// id протеза
        /// возвращает id
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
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

        /// <summary>
        /// Сообщение
        /// возвращает сообщение
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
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

        /// <summary>
        /// команда поиска
        /// </summary>
        public ICommand SearchCommand { get; private set; }

        /// <summary>
        /// инициализирует ViewModel для поиска протеза по id
        /// </summary>
        /// <param name="logic">бизнес логика</param>
        public SearchByIdVM(ILogic logic)
        {
            _logic = logic;
            Message = "";
        }

        /// <summary>
        /// подготавливает ViewModel и сообщает о готовности
        /// </summary>
        /// <param name="callback">обратный вызов, принимающий ViewModel</param>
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
