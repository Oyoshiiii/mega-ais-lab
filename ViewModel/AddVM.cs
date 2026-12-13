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
        //написать саммари

        public List<string> BodyParts { get; } = new List<string>();
        public List<string> Origins { get; } = new List<string>();

        private ILogic _logic;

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

        public ICommand AddProsthesisCommand { get; private set; }
        public event Action BackRequested;

        public AddVM(ILogic logic)
        {
            _logic = logic;

            Origins = _logic.GetOriginList();
            BodyParts = _logic.GetBodyPartsList();
        }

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
