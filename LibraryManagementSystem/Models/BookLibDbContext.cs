using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Models;

public partial class BookLibDbContext : DbContext
{
    public BookLibDbContext()
    {
    }

    public BookLibDbContext(DbContextOptions<BookLibDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookIssue> BookIssues { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Books__3214EC07A975D2DC");

            entity.Property(e => e.Author).HasMaxLength(100);
            entity.Property(e => e.IsIssued).HasDefaultValue(false);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<BookIssue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__BookIssu__3214EC074A990291");

            entity.Property(e => e.IssuedDate).HasColumnType("datetime");
            entity.Property(e => e.ReturnedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Book).WithMany(p => p.BookIssues)
                .HasForeignKey(d => d.BookId)
                .HasConstraintName("FK__BookIssue__BookI__276EDEB3");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
