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

            v_vm_comparator = new Dictionary<ViewModel.ViewModel, View>();
            //{
            //    {new MainVM(logic), new MainWindow()},
            //    {new AddVM(logic), new AddWindow()},
            //    {new ChangeVM(logic), new ChangeWindow()},
            //    {new FindByOriginVM(logic), new FindByOriginWindow()},
            //    {new GroupedByBodyPartsVM(logic), new GroupedByBodyPartsWindow()},
            //    {new SearchByIdVM(logic), new SearchByIdWindow()}
            //};
        }

        public void Start()
        {
            _vmManager.Start();
        }

        private void OnVMCloseRequested(ViewModel.ViewModel vm)
        {
            if(v_vm_comparator.TryGetValue(vm, out var view))
            {
                view.Close();
                v_vm_comparator.Remove(vm);
            }
        }

        private void OnVMReady(ViewModel.ViewModel vm)
        {
            if (!v_vm_comparator.TryGetValue(vm, out var view))
            {
                view = CreateView(vm);

                if (view == null) return;

                v_vm_comparator[vm] = view;
            }

            view.SetViewModel(vm);

            if (vm is MainVM) view.Show();
            else view.ShowDialog();
        }

        private View CreateView(ViewModel.ViewModel vm)
        {
            switch (vm)
            {
                case MainVM mainVM:
                    return new MainWindow();

                case AddVM addVM:
                    return new AddWindow();

                case ChangeVM changeVM:
                    return new ChangeWindow();

                case SearchByIdVM searchByIdVM:
                    return new SearchByIdWindow();

                case FindByOriginVM searchByOriginVM:
                    return new FindByOriginWindow();

                case GroupedByBodyPartsVM groupedByBodyPartsVM:
                    return new GroupedByBodyPartsWindow();

                default: return null;
            }
        }
    }
}
