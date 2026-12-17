using BusinessLogic;
using Entities;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    public class ChangeVM : ViewModel
    {
        public List<string> BodyParts { get; } = new List<string>();
        public List<string> Origins { get; } = new List<string>();

        private ILogic _logic;

        /// <summary>
        /// Выбранный протез
        /// возвращает выбранный протез
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
        public ProsthesisDTO SelectedProsthesisDTO
        {
            get
            {
                return _selectedProsthesisDTO;
            }
            set
            {
                _selectedProsthesisDTO = value;
                OnPropertyChanged(nameof(SelectedProsthesisDTO));
            }
        }
        private ProsthesisDTO _selectedProsthesisDTO;

        /// <summary>
        /// команда изменения протеза
        /// </summary>
        public ICommand ChangeProsthesisCommand { get; private set; }
        /// <summary>
        /// событие, запрашивающее закрытие текущего view
        /// </summary>
        public event Action BackRequested;

        /// <summary>
        /// инициализирует CHangeViewModel для изменения выбранного протеза
        /// </summary>
        /// <param name="logic">бизнес-логик</param>
        /// <param name="selected">выбранный протез</param>
        public ChangeVM(ILogic logic, ProsthesisDTO selected = null)
        {
            _logic = logic;

            Origins = _logic.GetOriginList();
            BodyParts = _logic.GetBodyPartsList();

            if (selected != null)
            {
                SelectedProsthesisDTO = new ProsthesisDTO(
                    selected.Id,
                    selected.ModelName,
                    selected.BodyPart,
                    selected.PercentOfSanityLoss,
                    selected.BuffDescription,
                    selected.DebuffDescription,
                    selected.Origin
                );
            }
        }

        /// <summary>
        /// подготавливает ViewModel и сообщает о готовности
        /// </summary>
        /// <param name="callback">обратный вызов, принимающий ViewModel</param>
        public override void ReadyVM(Action<ViewModel> callback)
        {
            if (SelectedProsthesisDTO == null) return;

            ChangeProsthesisCommand = new RelayCommand(Change);

            callback(this);
        }

        private void Change()
        {
            if (string.IsNullOrWhiteSpace(SelectedProsthesisDTO.ModelName) || string.IsNullOrWhiteSpace(SelectedProsthesisDTO.BuffDescription) || string.IsNullOrWhiteSpace(SelectedProsthesisDTO.DebuffDescription))
            {
                return;
            }

            if (SelectedProsthesisDTO != null)
            {
                _logic.ChangeProsthesis(SelectedProsthesisDTO.Id, SelectedProsthesisDTO.ModelName, SelectedProsthesisDTO.BodyPart, SelectedProsthesisDTO.PercentOfSanityLoss, SelectedProsthesisDTO.BuffDescription, SelectedProsthesisDTO.DebuffDescription, SelectedProsthesisDTO.Origin);
            }

            BackRequested?.Invoke();
        }
    }
}
