using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.InterfaceMoq
{
    public interface IProductRepository
    {
        Product GetProductById(int id);
    }
}
