using RetailPro.WPF.Commands;
using System.ComponentModel;
using System.Windows.Input;

namespace RetailPro.WPF.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _welcomeMessage;
        public ICommand ShowProductsCommand { get; set; }
        public ICommand ShowDashboardCommand { get; set; }
        public ICommand ShowCustomersCommand { get; set; }
        public ICommand ShowSalesCommand { get; set; }
        public ICommand ShowInventoryCommand { get; set; }
        public string WelcomeMessage
        {
            get { return _welcomeMessage; }
            set
            {
                _welcomeMessage = value;
                OnPropertyChanged(nameof(WelcomeMessage));
            }
        }

        private string _currentPage;

        public string CurrentPage
        {
            get { return _currentPage; }
            set
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
            }
        }

        private object _currentViewModel;

        public object CurrentViewModel
        {
            get { return _currentViewModel; }
            set
            {
                _currentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged(string propertyName)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        public MainViewModel()
        {
            WelcomeMessage = "Welcome to RetailPro";

            CurrentViewModel = new DashboardViewModel();

            ShowDashboardCommand = new RelayCommand(
                parameter => CurrentViewModel = new DashboardViewModel());

            ShowProductsCommand = new RelayCommand(
                parameter => CurrentViewModel = new ProductsViewModel());

            ShowCustomersCommand = new RelayCommand(
                parameter => CurrentViewModel = new CustomersViewModel());

            ShowSalesCommand = new RelayCommand(
                parameter => CurrentViewModel = new SalesViewModel());

            ShowInventoryCommand = new RelayCommand(
                parameter => CurrentViewModel = new InventoryViewModel());
        }
    }
}