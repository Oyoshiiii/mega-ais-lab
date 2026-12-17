using BusinessLogic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class AddVM : ViewModel
    {

        public List<string> BodyParts { get; } = new List<string>();
        public List<string> Origins { get; } = new List<string>();

        private ILogic _logic;

        /// <summary>
        /// Название модели протеза
        /// возвращает название модели
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public string ModelName
        {
            get
            {
                return _modelName;
            }
            set
            {
                _modelName = value;
                OnPropertyChanged(nameof(ModelName));
            }
        }
        private string _modelName;

        /// <summary>
        /// Часть тела протеза
        /// возвращает часть тела
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public string BodyPart
        {
            get
            {
                return _bodyPart;
            }
            set
            {
                _bodyPart = value;
                OnPropertyChanged(nameof(BodyPart));
            }
        }
        private string _bodyPart;

        /// <summary>
        /// % потери рассудка
        /// возвращает % потери рассудка
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public int PercentOfSanityLoss
        {
            get
            {
                return _percentOfSanityLoss;
            }
            set
            {
                _percentOfSanityLoss = value;
                OnPropertyChanged(nameof(PercentOfSanityLoss));
            }
        }
        private int _percentOfSanityLoss;

        /// <summary>
        /// Описание баффов
        /// возвращает описание баффов
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public string BuffDescription
        {
            get
            {
                return _buffDescription;
            }
            set
            {
                _buffDescription = value;
                OnPropertyChanged(nameof(BuffDescription));
            }
        }
        private string _buffDescription;

        /// <summary>
        /// Описание дебаффов
        /// возвращает описание дебаффов
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public string DebuffDescription
        {
            get
            {
                return _debuffDescription;
            }
            set
            {
                _debuffDescription = value;
                OnPropertyChanged(nameof(DebuffDescription));
            }
        }
        private string _debuffDescription;

        /// <summary>
        /// Локация/место нахождения протеза
        /// возвращает локацию/место нахождения
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public string Origin
        {
            get
            {
                return _origin;
            }
            set
            {
                _origin = value;
                OnPropertyChanged(nameof(Origin));
            }
        }
        private string _origin;

        /// <summary>
        /// команда добавления протеза
        /// </summary>
        public ICommand AddProsthesisCommand { get; private set; }
        /// <summary>
        /// событие, запрашивающее закрытие текущего view
        /// </summary>
        public event Action BackRequested;

        /// <summary>
        /// инициализирует AddViewModel для добавления протеза
        /// </summary>
        /// <param name="logic">бизнес-логика</param>
        public AddVM(ILogic logic)
        {
            _logic = logic;

            Origins = _logic.GetOriginList();
            BodyParts = _logic.GetBodyPartsList();
        }

        /// <summary>
        /// подготавливает ViewModel и сообщает о готовности
        /// </summary>
        /// <param name="callback">обратный вызов, принимающий ViewModel</param>
        public override void ReadyVM(Action<ViewModel> callback)
        {
            AddProsthesisCommand = new RelayCommand(Add);

            callback(this);
        }

        private void Add()
        {
            if(string.IsNullOrWhiteSpace(ModelName) || string.IsNullOrWhiteSpace(BuffDescription) || string.IsNullOrWhiteSpace(DebuffDescription))
            {
                return;
            }

            _logic.AddProsthesis(ModelName, BodyPart, PercentOfSanityLoss, BuffDescription, DebuffDescription, Origin);
            BackRequested?.Invoke();
        }
    }
}
