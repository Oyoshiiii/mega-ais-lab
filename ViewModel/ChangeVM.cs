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
        //написать саммари
        public List<string> BodyParts { get; } = new List<string>();
        public List<string> Origins { get; } = new List<string>();

        private ILogic _logic;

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

        public ICommand ChangeProsthesisCommand { get; private set; }
        public event Action BackRequested;

        public ChangeVM(ILogic logic, ProsthesisDTO selected = null)
        {
            _logic = logic;

            Origins = _logic.GetOriginList();
            BodyParts = _logic.GetBodyPartsList();

            if(selected != null)
            {
                SelectedProsthesisDTO = new ProsthesisDTO(
                    SelectedProsthesisDTO.Id = selected.Id,
                    SelectedProsthesisDTO.ModelName = selected.ModelName,
                    SelectedProsthesisDTO.BodyPart = selected.BodyPart,
                    SelectedProsthesisDTO.PercentOfSanityLoss = selected.PercentOfSanityLoss,
                    SelectedProsthesisDTO.BuffDescription = selected.BuffDescription,
                    SelectedProsthesisDTO.DebuffDescription = selected.DebuffDescription,
                    SelectedProsthesisDTO.Origin = selected.Origin
                );
            }
        }

        public override void ReadyVM(Action<ViewModel> callback)
        {
            ChangeProsthesisCommand = new RelayCommand(Change);

            callback(this);
        }

        private void Change()
        {
            if(string.IsNullOrWhiteSpace(SelectedProsthesisDTO.ModelName) || string.IsNullOrWhiteSpace(SelectedProsthesisDTO.BuffDescription) || string.IsNullOrWhiteSpace(SelectedProsthesisDTO.DebuffDescription))
            {
                return;
            }

            if(SelectedProsthesisDTO != null)
            {
                _logic.ChangeProsthesis(SelectedProsthesisDTO.Id, SelectedProsthesisDTO.ModelName, SelectedProsthesisDTO.BodyPart, SelectedProsthesisDTO.PercentOfSanityLoss, SelectedProsthesisDTO.BuffDescription, SelectedProsthesisDTO.DebuffDescription, SelectedProsthesisDTO.Origin);
            }

            BackRequested?.Invoke();
        }
    }
}
