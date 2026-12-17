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
        /// <summary>
        /// устанавливает ViewModel в качестве контекста данных View
        /// </summary>
        /// <param name="viewModel">ViewModel контекста данных View</param>
        public void SetViewModel(ViewModel.ViewModel viewModel)
        {
            this.DataContext = viewModel;
        }
    }
}
