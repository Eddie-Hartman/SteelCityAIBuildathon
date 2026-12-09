namespace SteelCityAIBuildathonData.Data;

public class SavedFile
{
    public int Id
    {
        get;
        set;
    }
    public string Name
    {
        get;
        set;
    } = "";
    public string FileType
    {
        get;
        set;
    } = "";
    public byte[] Base64
    {
        get;
        set;
    } = [];
}
