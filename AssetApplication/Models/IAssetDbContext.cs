
using AssetDomain;
using AssetDomain.Models;
using Microsoft.EntityFrameworkCore;


namespace AssetApplication
{
    public interface IDefinitionsDbContext
    {
        public DbSet<Assets> Assets { get; set; }
        public DbSet<RealEstateAssets> RealEstateAssets { get; set; }
        public DbSet<AssetPricePlan> AssetPricePlan { get; set; }
        public DbSet<AssetPricePlanTranslation> AssetPricePlanTranslation { get; set; }
        public DbSet<AssetPricePlanInstallments> AssetPricePlanInstallments { get; set; }
       


    }
}
