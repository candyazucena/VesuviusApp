using Microsoft.OData.ModelBuilder;

namespace VesuviusApp.Server.Extensions
{
    /// <summary>
    /// OData model builder extensions
    /// <see href="https://docs.microsoft.com/en-us/odata/webapiauth/getting-started">Reference</see>
    /// </summary>
    public static class ODataModelBuilderExtensions
    {
        public static void SetCrudRestrictions<T>(this EntitySetConfiguration<T> entitySetConfiguration) where T : class
        {
            entitySetConfiguration.HasReadRestrictions()
                .HasPermissions(p => p.HasSchemeName("Scheme").HasScopes(s => s.HasScope($"{typeof(T)}.Read")))
                .HasReadByKeyRestrictions(r => r
                .HasPermissions(p => p.HasSchemeName("Scheme").HasScopes(s => s.HasScope($"{typeof(T)}.ReadByKey"))));

            entitySetConfiguration.HasInsertRestrictions()
                .HasPermissions(p => p.HasSchemeName("Scheme").HasScopes(s => s.HasScope($"{typeof(T)}.Create")));

            entitySetConfiguration.HasUpdateRestrictions()
                .HasPermissions(p => p.HasSchemeName("Scheme").HasScopes(s => s.HasScope($"{typeof(T)}.Update")));

            entitySetConfiguration.HasDeleteRestrictions()
                .HasPermissions(p => p.HasSchemeName("Scheme").HasScopes(s => s.HasScope($"{typeof(T)}.Delete")));
        }
    }
}
