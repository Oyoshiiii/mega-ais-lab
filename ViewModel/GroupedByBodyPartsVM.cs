using BusinessLogic;
using Entities;
using Shared;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GroupedByBodyPartsVM : ViewModel
    {
        public List<ProsthesisDTO> GroupedProsthesesDTO { get; private set; } = new List<ProsthesisDTO>();
        private ILogic _logic;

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
        /// инициализирует ViewModel для группировки протезов по частям тела
        /// </summary>
        /// <param name="logic">бизнес логика</param>
        public GroupedByBodyPartsVM(ILogic logic)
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
            LoadGrouped();

            callback(this);
        }

        private void LoadGrouped()
        {
            GroupedProsthesesDTO.Clear();
            GroupedProsthesesDTO = ConvertToDTOProsthesesList(_logic.GroupByAllBodyParts());

            if(GroupedProsthesesDTO == null)
            {
                Message = "Протезов нет";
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
