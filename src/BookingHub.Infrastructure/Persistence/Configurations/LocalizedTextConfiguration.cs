using System;
using System.Linq.Expressions;
using BookingHub.Domain.Localization;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookingHub.Infrastructure.Persistence.Configurations
{
    public static class LocalizedTextConfiguration
    {
        /// <summary>
        /// Maps the text to two columns: Name_Ru and Name_En
        /// </summary>
        /// <param name="builder">Builder of the entity</param>
        /// <param name="property">Localized property</param>
        /// <param name="maxLength">Maximal length of the text in every language</param>
        public static void HasLocalizedText<TEntity>(
            this EntityTypeBuilder<TEntity> builder,
            Expression<Func<TEntity, LocalizedText?>> property,
            int maxLength)
            where TEntity : class
        {
            builder.ComplexProperty(property, text =>
            {
                text.Property(value => value.Ru).HasMaxLength(maxLength);
                text.Property(value => value.En).HasMaxLength(maxLength);
            });
        }
    }
}
