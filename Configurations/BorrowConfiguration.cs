using LibraryApp.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryApp.Configurations;

public class BorrowConfiguration : IEntityTypeConfiguration<Borrow>
{
    public void Configure(EntityTypeBuilder<Borrow> builder)
    {
        builder.ToTable("Borrows");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.UserId)
            .IsRequired();
        builder.Property(b => b.BookId)
            .IsRequired();
        builder.Property(b => b.BorrowDate)
            .IsRequired();
        builder.Property(b => b.ReturnDate);
        builder.HasOne(b => b.User)
            .WithMany(u => u.Borrows)
            .HasForeignKey(b => b.UserId);
        builder.HasOne(b => b.Book)
            .WithMany(bk => bk.Borrows)
            .HasForeignKey(b => b.BookId);
    }
}
