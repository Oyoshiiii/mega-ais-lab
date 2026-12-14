using BusinessLogic;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;

namespace ViewWPF
{
    public class ViewManager
    {
        private ViewModelManager _vmManager;
        private Dictionary<ViewModel.ViewModel, View> v_vm_comparator; 

        public ViewManager(ILogic logic)
        {
            _vmManager = new ViewModelManager(logic);

            _vmManager.VMReady += OnVMReady;
            _vmManager.VMCloseRequested += OnVMCloseRequested;

            v_vm_comparator = new Dictionary<ViewModel.ViewModel, View>()
            {
                {new MainVM(logic), new MainWindow()},
                {new AddVM(logic), new AddWindow()},
                {new ChangeVM(logic), new ChangeWindow()},
                {new FindByOriginVM(logic), new FindByOriginWindow()},
                {new GroupedByBodyPartsVM(logic), new GroupedByBodyPartsWindow()},
                {new SearchByIdVM(logic), new SearchByIdWindow()}
            };
        }

        private void OnVMCloseRequested(ViewModel.ViewModel obj)
        {
            throw new NotImplementedException();
        }

        private void OnVMReady(ViewModel.ViewModel obj)
        {
            throw new NotImplementedException();
        }
    }
}
