using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ViewWPF
{
    public class View : Window
    {
        //написать саммари

        public void SetViewModel(ViewModel.ViewModel viewModel)
        {
            this.DataContext = viewModel;
        }
    }
}
