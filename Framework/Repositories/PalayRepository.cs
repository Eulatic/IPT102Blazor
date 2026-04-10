using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class PalayRepository : IPalayRepository
    {
        private readonly AppDbContext _context;

        public PalayRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Palay> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Palay>(
                "GetAllPalay",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Palay> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Palay>(
                "SearchPalay",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Palay palay)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddPalay",
                palay,
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Palay palay)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdatePalay",
                palay,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(string id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeletePalay",
                new { PalayId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}
