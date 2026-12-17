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
        public ObservableCollection<ProsthesisDTO> ProsthesesDTO { get; } = new ObservableCollection<ProsthesisDTO>();

        /// <summary>
        /// Выбранный протез
        /// возвращает выбранный протез
        /// при заполнении вызывает метод сообщающий об обновлении свойства
        /// </summary>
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

        /// <summary>
        /// команла получения всех протезов
        /// </summary>
        public ICommand GetAllCommand { get; private set; }
        /// <summary>
        /// команда получения протеза по id
        /// </summary>
        public ICommand GetByIdCommand { get; private set; }
        /// <summary>
        /// событие запроса поиска по id
        /// </summary>
        public event Action GetByIdRequested;
        /// <summary>
        /// команда добавления протеза
        /// </summary>
        public ICommand AddCommand { get; private set; }
        /// <summary>
        /// событие запроса добавления протеза
        /// </summary>
        public event Action AddRequested;
        /// <summary>
        /// команда изменения протеза
        /// </summary>
        public ICommand ChangeCommand { get; private set; }
        /// <summary>
        /// событие запроса изменения протеза
        /// </summary>
        public event Action<ProsthesisDTO> ChangeRequested;
        /// <summary>
        /// команда удаления протеза
        /// </summary>
        public ICommand RemoveCommand { get; private set; }

        /// <summary>
        /// команда группировки протезов по частям тела
        /// </summary>
        public ICommand GroupedByBodyPartsCommand { get; private set; }
        /// <summary>
        /// событие запроса группировки протезов по частям тела
        /// </summary>
        public event Action GroupedByBodyPartsRequested;
        /// <summary>
        /// команда поиска протезов по выбранной локации
        /// </summary>
        public ICommand FindByOriginCommand { get; private set; }
        /// <summary>
        /// событие запроса поиска протезов по выбранной локации
        /// </summary>
        public event Action FindByOriginRequested;

        /// <summary>
        /// команда сортировки протезов по возрастанию % потери рассудка
        /// </summary>
        public ICommand SortAscCommand { get; private set; }
        /// <summary>
        /// команда сортировки протезов по убыванию % потери рассудка
        /// </summary>
        public ICommand SortDescCommand { get; private set; }

        /// <summary>
        /// инициализирует ViewModel главного окна
        /// </summary>
        /// <param name="logic">бизнес логика</param>
        public MainVM(ILogic logic)
        {
            _logic = logic;
        }

        /// <summary>
        /// подготавливает ViewModel и сообщает о готовности
        /// </summary>
        /// <param name="callback">обратный вызов, принимающий ViewModel</param>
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

            SortAscCommand = new RelayCommand(SortAsc);
            SortDescCommand = new RelayCommand(SortDesc);

            LoadAll();

            callback(this);
        }

        private void OnDataChanged(IEnumerable<Prosthesis> prostheses)
        {
            ProsthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(prostheses.ToList()))
            {
                ProsthesesDTO.Add(prosthesis);
            }
        }

        private void LoadAll()
        {
            ProsthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(_logic.GetAllProstheses()))
            {
                ProsthesesDTO.Add(prosthesis);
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

        private void SortAsc()
        {
            ProsthesesDTO.Clear();

            foreach(ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(_logic.SortByPercentOfSanityLoss()))
            {
                ProsthesesDTO.Add(prosthesis);
            }
        }

        private void SortDesc()
        {
            ProsthesesDTO.Clear();

            foreach (ProsthesisDTO prosthesis in ConvertToDTOProsthesesList(_logic.SortByPercentOfSanityLossDescending()))
            {
                ProsthesesDTO.Add(prosthesis);
            }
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
