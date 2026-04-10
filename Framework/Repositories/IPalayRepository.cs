using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface IPalayRepository
    {
        IEnumerable<Palay> GetAll();
        IEnumerable<Palay> Search(string keyword);
        void Add(Palay palay);
        void Update(Palay palay);
        void Delete(string id);
    }
}