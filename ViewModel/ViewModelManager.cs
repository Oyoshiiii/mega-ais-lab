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
        //написать саммари

        private ILogic _logic;

        public event Action<ViewModel> VMReady;
        public event Action<ViewModel> VMCloseRequested;

        public ViewModelManager(ILogic logic)
        {
            _logic = logic;
        }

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
