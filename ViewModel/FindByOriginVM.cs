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
        //написать саммари

        public List<string> origins { get; } = new List<string>();
        public ObservableCollection<ProsthesisDTO> foundProsthesesDTO { get; private set; } = new ObservableCollection<ProsthesisDTO>();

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

        public ICommand FindCommand { get; private set; }

        public FindByOriginVM(ILogic logic)
        {
            _logic = logic;
            origins = _logic.GetOriginList();

            Message = "";
        }

        public override void ReadyVM(Action<ViewModel> callback)
        {
            FindCommand = new RelayCommand(LoadFound);

            callback(this);
        }

        private void LoadFound()
        {
            foundProsthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(_logic.GroupBySpecificOrigin(SelectedOrigin)))
            {
                foundProsthesesDTO.Add(prosthesis);
            }

            if(foundProsthesesDTO.Count == 0)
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
