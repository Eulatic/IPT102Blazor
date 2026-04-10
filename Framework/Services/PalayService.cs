using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System;
using System.Collections.Generic;

namespace Framework.Services
{
    public class PalayService : IPalayService
    {
        private readonly IPalayRepository _repository;

        public PalayService(IPalayRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Palay> GetPalays()
            => _repository.GetAll();

        public IEnumerable<Palay> SearchPalays(string keyword)
            => _repository.Search(keyword);

        public void CreatePalay(Palay palay)
        {
            if (string.IsNullOrWhiteSpace(palay.PalayTitle))
                throw new Exception("Palay title is required");

            palay.PalayId = Guid.NewGuid().ToString();

            _repository.Add(palay);
        }

        public void EditPalay(Palay palay)
            => _repository.Update(palay);

        public void RemovePalay(string id)
            => _repository.Delete(id);
    }
}