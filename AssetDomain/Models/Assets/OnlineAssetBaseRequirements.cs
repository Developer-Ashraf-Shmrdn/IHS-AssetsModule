using System.ComponentModel.DataAnnotations;

namespace AssetDomain
{
    public class OnlineAssetBaseRequirements
    {
        public Guid AssetID { get; set; }

        
        public int MinAge { get; set; }

        public int MaxAge { get; set; }
        public int? GenderIndex { get; set; }

    }









}
