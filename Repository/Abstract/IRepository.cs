using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TurboAzApp.Repository.Abstract
{
    internal interface IRepository<T>
    {
        void Add(T data);

        IEnumerable<T> GetAll();


    }
}
