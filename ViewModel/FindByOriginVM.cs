using BusinessLogic;
using Entities;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class FindByOriginVM : ViewModel
    {
        public List<string> Origins { get; } = new List<string>();
        public ObservableCollection<ProsthesisDTO> FoundProsthesesDTO { get; private set; } = new ObservableCollection<ProsthesisDTO>();

        /// <summary>
        /// Выбранная локация/место нахождения протеза
        /// возвращает выбранную локацию
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public string SelectedOrigin
        {
            get
            {
                return _selectedOrigin;
            }
            set
            {
                _selectedOrigin = value;
                OnPropertyChanged(nameof(SelectedOrigin));
            }
        }
        private string _selectedOrigin;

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

        private ILogic _logic;

        /// <summary>
        /// команда поиска
        /// </summary>
        public ICommand FindCommand { get; private set; }

        /// <summary>
        /// инициализирует ViewModel для поиска протезов по выбранной локации
        /// </summary>
        /// <param name="logic">бизнес логика</param>
        public FindByOriginVM(ILogic logic)
        {
            _logic = logic;
            Origins = _logic.GetOriginList();

            Message = "";
        }

        /// <summary>
        /// подготавливает ViewModel и сообщает о готовности
        /// </summary>
        /// <param name="callback">обратный вызов, принимающий ViewModel</param>
        public override void ReadyVM(Action<ViewModel> callback)
        {
            FindCommand = new RelayCommand(LoadFound);

            callback(this);
        }

        private void LoadFound()
        {
            FoundProsthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(_logic.GroupBySpecificOrigin(SelectedOrigin)))
            {
                FoundProsthesesDTO.Add(prosthesis);
            }

            if(FoundProsthesesDTO.Count == 0)
            {
                Message = "В этой области нет протезов";
            }
            else Message = "";
        }

        private List<ProsthesisDTO> ConvertToDTOProsthesesList(List<Prosthesis> prostheses)
        {
            List<ProsthesisDTO> prosthesesDTO = prostheses.Select(prosthesis => new ProsthesisDTO(
                prosthesis.Id,
                prosthesis.ModelName,
                prosthesis.BodyPart,
                prosthesis.PercentOfSanityLoss,
                prosthesis.BuffDescription,
                prosthesis.DebuffDescription,
                prosthesis.Origin
            )).ToList();

            return prosthesesDTO;
        }
    }
}
