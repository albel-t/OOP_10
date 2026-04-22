using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using RealEstateAgency.Models;
using RealEstateAgency.Helpers;
using System.Windows.Input;

namespace RealEstateAgency.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Apartment> Apartments { get; set; }
        public ObservableCollection<Seller> Sellers { get; set; }
        public ObservableCollection<Buyer> Buyers { get; set; }
        public ObservableCollection<Agent> Agents { get; set; }
        public ObservableCollection<Deal> Deals { get; set; }
        public ObservableCollection<Apartment> MatchedApartments { get; set; }

        private Buyer _selectedBuyer;
        public Buyer SelectedBuyer
        {
            get => _selectedBuyer;
            set { _selectedBuyer = value; UpdateMatches(); OnPropertyChanged(); }
        }

        private Apartment _selectedApartment;
        public Apartment SelectedApartment
        {
            get => _selectedApartment;
            set { _selectedApartment = value; OnPropertyChanged(); }
        }

        private Agent _selectedAgent;
        public Agent SelectedAgent
        {
            get => _selectedAgent;
            set { _selectedAgent = value; OnPropertyChanged(); }
        }

        public RelayCommand CreateDealCommand { get; }
        public RelayCommand GenerateContractCommand { get; }

        public MainViewModel()
        {
            LoadMockData();
            CreateDealCommand = new RelayCommand(CreateDeal, CanCreateDeal);
            GenerateContractCommand = new RelayCommand(GenerateContract, () => SelectedApartment != null && SelectedBuyer != null && SelectedAgent != null);
            MatchedApartments = new ObservableCollection<Apartment>();
        }

        private void LoadMockData()
        {
            Sellers = new ObservableCollection<Seller>
            {
                new Seller { Id = 1, FullName = "Иван Петров", Phone = "123456", Email = "ivan@mail.com" },
                new Seller { Id = 2, FullName = "Мария Иванова", Phone = "789012", Email = "maria@mail.com" }
            };

            Apartments = new ObservableCollection<Apartment>
            {
                new Apartment { Id = 1, Address = "Пушкина 10", Rooms = 2, Area = 65, Price = 120000, Floor = 3, SellerId = 1 },
                new Apartment { Id = 2, Address = "Ленина 5", Rooms = 3, Area = 87, Price = 180000, Floor = 5, SellerId = 2 },
                new Apartment { Id = 3, Address = "Гагарина 22", Rooms = 1, Area = 40, Price = 70000, Floor = 2, SellerId = 1 }
            };

            Agents = new ObservableCollection<Agent>
            {
                new Agent { Id = 1, FullName = "Алексей Смирнов", Phone = "555111", CommissionRate = 0.03 },
                new Agent { Id = 2, FullName = "Ольга Козлова", Phone = "555222", CommissionRate = 0.04 }
            };

            Buyers = new ObservableCollection<Buyer>
            {
                new Buyer { Id = 1, FullName = "Петр Сидоров", Phone = "444111", Email = "petr@mail.com",
                            Requirement = new Requirement { MinRooms = 2, MaxRooms = 3, MaxPrice = 150000, MinArea = 60, MaxArea = 90 } },
                new Buyer { Id = 2, FullName = "Анна Федорова", Phone = "444222", Email = "anna@mail.com",
                            Requirement = new Requirement { MinRooms = 1, MaxRooms = 2, MaxPrice = 80000, MinArea = 35, MaxArea = 70 } }
            };

            Deals = new ObservableCollection<Deal>();
        }

        private void UpdateMatches()
        {
            MatchedApartments.Clear();
            if (SelectedBuyer?.Requirement == null) return;

            var matches = Apartments.Where(apt => SelectedBuyer.Requirement.Matches(apt)).ToList();
            foreach (var apt in matches)
                MatchedApartments.Add(apt);
        }

        private bool CanCreateDeal() => SelectedApartment != null && SelectedBuyer != null && SelectedAgent != null;

        private void CreateDeal()
        {
            var deal = new Deal
            {
                Id = Deals.Count + 1,
                ApartmentId = SelectedApartment.Id,
                BuyerId = SelectedBuyer.Id,
                AgentId = SelectedAgent.Id,
                DealDate = DateTime.Now,
                FinalPrice = SelectedApartment.Price,
                Apartment = SelectedApartment,
                Buyer = SelectedBuyer,
                Agent = SelectedAgent
            };
            Deals.Add(deal);
            MessageBox.Show("Сделка успешно завершена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void GenerateContract()
        {
            var contractText = ContractGenerator.GenerateContract(SelectedApartment, SelectedBuyer, SelectedAgent);
            MessageBox.Show(contractText, "Договор сделки", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : System.Windows.Input.ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }

        public void Execute(object parameter)
        {
            _execute();
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}