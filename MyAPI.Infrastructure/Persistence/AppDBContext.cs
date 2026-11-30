using Microsoft.EntityFrameworkCore;
using MyAPI.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Infrastructure.Persistence
{
    public class AppDBContext(DbContextOptions<AppDBContext> options): DbContext(options)
    {
        public DbSet<Employee> Employees { get; set; }
    }
}
