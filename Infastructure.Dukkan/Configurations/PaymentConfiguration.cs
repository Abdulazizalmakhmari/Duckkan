using System;
using System.Collections.Generic;
using System.Text;
using Domain.Dukkan.Modeles.PaymentModeles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infastructure.Dukkan.Configurations;

public class PaymentConfiguration
    : IEntityTypeConfiguration<Payments>
{
    public void Configure(EntityTypeBuilder<Payments> builder)
    {
        builder.Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Property(p => p.Method)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}


