using Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CatalogProjection.DatabaseContext
{
    public class DbReadContext : DbContext
    {

        public DbReadContext(DbContextOptions<DbReadContext> options) : base(options)
        {
        }
        public DbSet<Book> Books { get; set; }
    }
}
