using BusinessLogic;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class ViewModelManager
    {
        private ILogic _logic;

        /// <summary>
        /// событие уведомляющее о готовности ViewModel
        /// </summary>
        public event Action<ViewModel> VMReady;
        /// <summary>
        /// событие запрашивающее закрытие ViewModel
        /// </summary>
        public event Action<ViewModel> VMCloseRequested;

        /// <summary>
        /// инициализирует менеджер ViewModel
        /// </summary>
        /// <param name="logic">бизнес логика</param>
        public ViewModelManager(ILogic logic)
        {
            _logic = logic;
        }

        /// <summary>
        /// запускает работу менеджера ViewModel
        /// создает ViewModel главного окна и подписывается на события, сообщает о готовности
        /// </summary>
        public void Start()
        {
            MainVM viewModel = new MainVM(_logic);

            viewModel.GetByIdRequested += OpenSearchByIdVM;
            viewModel.AddRequested += OpenAddVM;
            viewModel.ChangeRequested += OpenChangeVM;
            viewModel.FindByOriginRequested += OpenFindByOriginVM;
            viewModel.GroupedByBodyPartsRequested += OpenGroupedByBodyPartsVM;

            viewModel.ReadyVM(OnVMReady);
        }

        private void OpenAddVM()
        {
            AddVM addVM = new AddVM(_logic);

            addVM.BackRequested += () => OnVMCloseRequested(addVM);
            addVM.ReadyVM(OnVMReady);
        }

        private void OpenChangeVM(ProsthesisDTO prosthesisDTO)
        {
            ChangeVM changeVM = new ChangeVM(_logic, prosthesisDTO);

            changeVM.BackRequested += () => OnVMCloseRequested(changeVM);
            changeVM.ReadyVM(OnVMReady);
        }

        private void OpenFindByOriginVM()
        {
            FindByOriginVM findByOriginVM = new FindByOriginVM(_logic);

            findByOriginVM.ReadyVM(OnVMReady);
        }

        private void OpenGroupedByBodyPartsVM()
        {
            GroupedByBodyPartsVM groupedByBodyPartsVM = new GroupedByBodyPartsVM(_logic);

            groupedByBodyPartsVM.ReadyVM(OnVMReady);
        }

        private void OpenSearchByIdVM()
        {
            SearchByIdVM searchByIdVM = new SearchByIdVM(_logic);

            searchByIdVM.ReadyVM(OnVMReady);
        }

        private void OnVMReady(ViewModel viewModel)
        {
            VMReady?.Invoke(viewModel);
        }

        private void OnVMCloseRequested(ViewModel viewModel)
        {
            VMCloseRequested?.Invoke(viewModel);
        }
    }
}
