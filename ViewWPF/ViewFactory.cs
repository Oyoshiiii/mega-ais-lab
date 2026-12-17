using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel;

namespace ViewWPF
{
    public static class ViewFactory<ViewModel>
    {
        /// <summary>
        /// создание представлений для конкретных ViewModel
        /// </summary>
        /// <param name="vm">конкретный ViewModel</param>
        /// <returns>View под текущий ViewModel</returns>
        public static View CreateView(ViewModel vm)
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
