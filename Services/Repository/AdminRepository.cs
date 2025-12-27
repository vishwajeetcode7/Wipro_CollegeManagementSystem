using DAL.EntityFramework;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public class AdminRepository: IAdminRepository
    {
        private readonly ApplicationDbContext _context;
        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public int DeleteAdmin(int id)
        {
            var admin= _context.Admins.Where(t=>t.AdminId==id).FirstOrDefault();
            _context.Admins.Remove(admin);
            return _context.SaveChanges();
        }

        public Admin GetAdmin(int id)
        {
            return _context.Admins.SingleOrDefault(t=>t.AdminId==id);
        }

        public IEnumerable<Admin> GetAdmins()
        {
            return _context.Admins.ToList();
        }

        public int InsertAdmin(Admin admin)
        {
            _context.Add(admin);
            return _context.SaveChanges();
        }

        public int UpdateAdmin(Admin admin)
        {
            var existingAdmin = _context.Admins.SingleOrDefault(t => t.AdminId == admin.AdminId);
            if (existingAdmin != null)
            {
                _context.Entry(existingAdmin).State = EntityState.Detached;
            }
            _context.Admins.Update(admin);

            return _context.SaveChanges();
        }
    }
}
