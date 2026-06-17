using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace WebApplication3.Models
{
	public class NRDbContext:DbContext
	{
        public NRDbContext() : base("NRDbdatabase")
        {

        }
        public DbSet<package> packages { get; set; }
        public DbSet<subscriber> subscribers { get; set; }

    }
}