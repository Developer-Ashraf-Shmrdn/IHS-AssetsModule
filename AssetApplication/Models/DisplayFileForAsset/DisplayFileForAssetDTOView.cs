

namespace AssetApplication

{
    public record DisplayFileForAssetDTOView() : DisplayFileForAssetDTO
    {
        public Guid DisplayFileForAssetID { get; set; }
        public string  DisplayFile { get; set; }
        public int  FileCodeNumber { get; set; }
    }

}
