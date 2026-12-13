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
    public class MainVM : ViewModel
    {
        //написать саммари
        public ObservableCollection<ProsthesisDTO> prosthesesDTO { get; } = new ObservableCollection<ProsthesisDTO>();

        public ProsthesisDTO SelectedProsthesisDTO
        {
            get
            {
                return selectedProsthesisDTO;
            }
            set
            {
                selectedProsthesisDTO = value;
                OnPropertyChanged(nameof(SelectedProsthesisDTO));
            }
        }
        private ProsthesisDTO selectedProsthesisDTO;

        private ILogic _logic;

        public ICommand GetAllCommand { get; private set; }
        public ICommand GetByIdCommand { get; private set; }
        public event Action GetByIdRequested;
        public ICommand AddCommand { get; private set; }
        public event Action AddRequested;
        public ICommand ChangeCommand { get; private set; }
        public event Action<ProsthesisDTO> ChangeRequested;
        public ICommand RemoveCommand { get; private set; }

        public ICommand GroupedByBodyPartsCommand { get; private set; }
        public event Action GroupedByBodyPartsRequested;
        public ICommand FindByOriginCommand { get; private set; }
        public event Action FindByOriginRequested;

        public MainVM(ILogic logic)
        {
            _logic = logic;
        }

        public override void ReadyVM(Action<ViewModel> callback)
        {
            _logic.DataChanged += OnDataChanged;

            GetAllCommand = new RelayCommand(LoadAll);
            GetByIdCommand = new RelayCommand(() => GetByIdRequested?.Invoke());
            AddCommand = new RelayCommand(() => AddRequested?.Invoke());
            ChangeCommand = new RelayCommand(() => ChangeRequested?.Invoke(SelectedProsthesisDTO));
            RemoveCommand = new RelayCommand(Remove);

            GroupedByBodyPartsCommand = new RelayCommand(() => GroupedByBodyPartsRequested?.Invoke());
            FindByOriginCommand = new RelayCommand(() => FindByOriginRequested?.Invoke());

            LoadAll();

            callback(this);
        }

        private void OnDataChanged(IEnumerable<Prosthesis> prostheses)
        {
            prosthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(prostheses.ToList()))
            {
                prosthesesDTO.Add(prosthesis);
            }
        }

        private void LoadAll()
        {
            prosthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(_logic.GetAllProstheses()))
            {
                prosthesesDTO.Add(prosthesis);
            }
        }

        private void Remove()
        {
            if(selectedProsthesisDTO == null)
            {
                return;
            }

            _logic.DeleteProsthesis(selectedProsthesisDTO.Id);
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
