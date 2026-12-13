using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class ProsthesisDTO : INotifyPropertyChanged
    {
        //добавить summary для ивента и свойств

        public event PropertyChangedEventHandler PropertyChanged;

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

        /// <summary>
        /// конструктор DTO протеза для передачи данных между слоями
        /// </summary>
        /// <param name="id">ID протеза</param>
        /// <param name="modelName">название модели</param>
        /// <param name="bodyPart">часть тела</param>
        /// <param name="percentOfSanityLoss">% потери рассудка</param>
        /// <param name="buffDescription">описание баффов</param>
        /// <param name="debuffDescription">описание дебаффов</param>
        /// <param name="origin">локация/место нахождения</param>
        public ProsthesisDTO(int id, string modelName, string bodyPart, int percentOfSanityLoss, string buffDescription, string debuffDescription, string origin)
        {
            Id = id;
            ModelName = modelName;
            BodyPart = bodyPart;
            PercentOfSanityLoss = percentOfSanityLoss;
            BuffDescription = buffDescription;
            DebuffDescription = debuffDescription;
            Origin = origin;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
