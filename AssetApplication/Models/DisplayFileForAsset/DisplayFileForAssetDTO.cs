

namespace AssetApplication

{
    public record DisplayFileForAssetDTO()
    {
        public Guid AssetID { get; set; }
        public string DisplayFileTitle { get; set; }
        public string DisplayFile { get; set; }
        public Guid FileTypeID { get; set; }
        public int IndexOfDisplay { get; set; }
    }

}
