namespace AssetDomain
{
    public class DisplayFileForAsset
    {
        
        public Guid DisplayFileForAssetID { get; set; }
        public Guid AssetID { get; set; }
        public int IndexOfDisplay { get; set; }

    }
    public class DisplayFileForAssetTranslation
    {
        
        public Guid DisplayFileForAssetID { get; set; }
        public string DisplayFileTitle { get; set; }
        public string DisplayFile { get; set; }
        public Guid FileTypeID { get; set; }

    }









}
