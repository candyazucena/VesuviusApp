using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;

namespace VesuviusApp.Server.Extensions
{
    /// <summary>
    /// Model builder extensions for Entity Framework Core
    /// <see href="https://gist.github.com/DiomedesDominguez/797711e093fd15eff4265ae9d5dc27b9#file-modelbuilderextensions-cs">Link</see>
    /// </summary>
    public static class ModelBuilderExtensions
    {
        public static void SetDefaultValues(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes()
                .Where(x => x.ClrType.GetProperties()
                .Any(p => p.CustomAttributes.Any(a => a.AttributeType == typeof(DatabaseGeneratedAttribute)))))
            {
                var entityClass = entity.ClrType;

                foreach (var property in entityClass.GetProperties()
                    .Where(p => (p.PropertyType == typeof(DateTime) || p.PropertyType == typeof(Guid))
                    && p.CustomAttributes.Any(a => a.AttributeType == typeof(DatabaseGeneratedAttribute)
                    && !p.CustomAttributes.Any(c => c.AttributeType == typeof(DefaultValueAttribute)))))
                {
                    var defaultValueSql = "GETDATE()";
                    if (property.PropertyType == typeof(Guid))
                    {
                        defaultValueSql = "NEWSEQUENTIALID()";
                    }
                    modelBuilder.Entity(entityClass).Property(property.Name).HasDefaultValueSql(defaultValueSql);
                }

                foreach (var property in entityClass.GetProperties()
                    .Where(p => p.CustomAttributes.Any(a => a.AttributeType == typeof(DefaultValueAttribute))))
                {
                    var pAttr = property.GetCustomAttribute(typeof(DefaultValueAttribute)) as DefaultValueAttribute;

                    modelBuilder.Entity(entityClass).Property(property.Name).HasDefaultValueSql(pAttr.Value.ToString());
                }
            }
        }

        public static void SetCustomTableNames(this ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes()
                .Where(x => x.ClrType.GetCustomAttribute(typeof(TableAttribute)) != null))
            {
                var entityClass = entity.ClrType;
                var tAttr = entityClass.GetCustomAttribute(typeof(TableAttribute)) as TableAttribute;

                modelBuilder.Entity(entityClass).ToTable(tAttr.Name);
            }
        }
    }
}