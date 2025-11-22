
using AssetDomain;
using Rebus.Sagas;
using SharedApplication;

namespace AssetApplication
{
   
    public record AddingDisplayFileForAssetRoot : ISagaData
    {
        public Guid Id { get; set; }
        public Guid AddingID { get; set; }
        public Guid ClientID { get; set; }
        public int Revision { get; set; }
        public ICollection<LanguageDTO> Languages { get; set; }
        public DisplayFileForAssetTranslation Entity { get; set; }

    }
    public class StartAddingDisplayFileForAsset
    //<TEntity> 
    // where TEntity : class
    {
        public Guid AddingID { get; set; }
        public Guid ClientID { get; set; }
        public DisplayFileForAssetTranslation Entity { get; set; }
        public ICollection<LanguageDTO> Languages { get; set; }
    }
    public class AddingDisplayFileForAsset
    //<TEntity> 
    // where TEntity : class
    {

        public Guid AddingID { get; set; }
        public LanguageDTO Language { get; set; }
    }
    
}