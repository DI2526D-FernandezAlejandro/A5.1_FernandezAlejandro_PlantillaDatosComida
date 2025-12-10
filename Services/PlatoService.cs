using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using A5_1.Models;

namespace A5_1.Services
{
    public class PlatoService
    {
        public ObservableCollection<Plato> GetAll()
        {
            return DataService.GetSamples();
        }
    }
}
