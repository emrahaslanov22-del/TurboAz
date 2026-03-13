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
    internal class TransmissionRepostiroy : ITransmissionRepository
    {
        private readonly TurboDbContext _context;

        public TransmissionRepostiroy(TurboDbContext context)
        {
            _context = context;
        }
        public void AddTransmission()
        {
            ConsoleInputAndShow trmInput = new ConsoleInputAndShow(_context);
            Transmission transmission = trmInput.CreateTransmissionFromConsole();
            _context.Transmissions.Add(transmission);
            _context.SaveChanges();
        }

        public ICollection<Transmission> GetTransmissions()
        {
            var tms = _context.Transmissions.ToList();

            var helper = new ConsoleInputAndShow(_context);
            helper.ShowTransmission(tms);
            return tms;
        }
    }
}
