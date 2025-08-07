using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace User.Model.Models.MySocialDB;

public partial class MySocialAppDBContext : DbContext
{
    public MySocialAppDBContext(DbContextOptions<MySocialAppDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<UserTable> UserTables { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserTable>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserTabl__1788CC4CEA31DB2B");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
