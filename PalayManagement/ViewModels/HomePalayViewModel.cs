using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using PalayManagement.Commands;
using System.Collections.ObjectModel;

namespace PalayManagement.ViewModels
{
    public class HomePalayViewModel : BaseViewModel
    {
        private readonly IPalayService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Palay> Palays { get; set; }

        public Palay SelectedPalay { get; set; }

        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        public HomePalayViewModel(IPalayService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Palays = new ObservableCollection<Palay>(_service.GetPalays());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            OpenAddCommand = new RelayCommand(_ => _main.OpenAddCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchPalays(SearchText);

            Palays.Clear();
            foreach (var item in result)
                Palays.Add(item);
        }

        private void Delete()
        {
            if (SelectedPalay == null) return;

            _service.RemovePalay(SelectedPalay.PalayId);
            Palays.Remove(SelectedPalay);
        }
    }
}