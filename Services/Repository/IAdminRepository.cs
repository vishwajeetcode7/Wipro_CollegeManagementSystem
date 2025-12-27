using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface IAdminRepository
    {
        IEnumerable<Admin> GetAdmins();
        Admin GetAdmin(int id);
        int InsertAdmin(Admin admin);
        int UpdateAdmin(Admin admin);
        int DeleteAdmin(int id);
    }
}
