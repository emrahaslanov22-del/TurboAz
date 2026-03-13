using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TurboAzApp.DataAcsess;
using TurboAzApp.Entities.Konkret;
using TurboAzApp.Helpers;
using TurboAzApp.Repository.Abstract;

namespace TurboAzApp.Repository.Konkret
{
    internal class ModelRepository : IModelRepository
    {
        private readonly TurboDbContext _context;

        public ModelRepository(TurboDbContext context)
        {
            _context = context;
        }
        public void AddModel()
        {
            var consoleHelper = new ConsoleInputAndShow(_context);
            var model = consoleHelper.CreateModelFromConsole();

            if (model != null)
            {
                _context.Models.Add(model);
                _context.SaveChanges();
            }
        }

        public ICollection<Model> GetModels()
        {
            var models = _context.Models.ToList();

            var helper = new ConsoleInputAndShow(_context);
            helper.ShowModel(models);
            return models;
        }
    }
}
