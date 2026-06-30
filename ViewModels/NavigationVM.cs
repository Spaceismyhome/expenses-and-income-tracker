using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using expenses_and_income_tracker.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace expenses_and_income_tracker.ViewModels
{
    public partial class NavigationVM : ObservableObject
{
        [ObservableProperty]
        private object currentview;     
        public NavigationVM()
        {
            Currentview = new DashboardVM();
        }

        [RelayCommand]
        private void ShowDashboard()
        {
            Currentview = new DashboardVM();
        }
        [RelayCommand]
        private void ShowCategory()
        {
            Currentview = new CategoryVM();
        } 
        [RelayCommand]
        private void ShowIncome()
        {
            Currentview = new IncomeVM();
        }
        [RelayCommand]
        private void ShowExpense()
        {
            Currentview = new ExoensesVM();
        }
    }
}
