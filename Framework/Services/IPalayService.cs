using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IPalayService
    {
        IEnumerable<Palay> GetPalays();
        IEnumerable<Palay> SearchPalays(string keyword);
        void CreatePalay(Palay palay);
        void EditPalay(Palay palay);
        void RemovePalay(string id);
    }
}
