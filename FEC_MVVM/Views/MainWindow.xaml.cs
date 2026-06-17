using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using FEC_MVVM.ViewModels;
using FEC_MVVM.Models;

namespace FEC_MVVM
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //Window constructor
        public MainWindow()
        {
            //This load all the defined controls in MainWindow.xaml
            InitializeComponent();

            //Stablishes that the object will be used for the bindings
            DataContext = new MainViewModel();
        }

        //Runs when the user do doubleclick
        private void ListViewItem_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //Verifies that the control that trigger the event were a ListViewItem and its DataContext has an FileSystemItem object
            if (sender is ListViewItem { DataContext: FileSystemItem item })
            {
                //Obtains the ViewModel associated to the window.
                var vm = (MainViewModel)DataContext;
                //Runs the command OpenItemCommand sending as parameter the element where the user do the double click
                vm.OpenItemCommand.Execute(item);
            }
        }
    }

}