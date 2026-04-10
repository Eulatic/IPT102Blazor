using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using PalayManagement.Commands;

namespace PalayManagement.ViewModels
{
    public class AddPalayViewModel : BaseViewModel
    {
        private readonly IPalayService _service;
        private readonly MainViewModel _main;

        public string PalayCode { get; set; }
        public string PalayTitle { get; set; }
        public double PalayCredit { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddPalayViewModel(IPalayService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var palay = new Palay
            {
                PalayCode = PalayCode,
                PalayTitle = PalayTitle,
                PalayCredit = PalayCredit
            };

            _service.CreatePalay(palay);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}