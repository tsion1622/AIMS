using Newtonsoft.Json;
namespace Insya.Localization;
public class Localization
{
    public string GetData(string key)
    {
        string baseDirectory = AppContext.BaseDirectory;
        var wwwRootPath = Path.Combine(baseDirectory, "wwwroot");
        var fileName = "file.json";
        var filePath = Path.Combine(wwwRootPath, "Localization", fileName);
        var jsonContent = File.ReadAllText(filePath);
        var jsonObject = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonContent);
        if (jsonObject.TryGetValue(key, out var value))
        {
            return value;
        }
        return key;
    }
    public static string Get(string key)
    {
        return key; //string .Format("<span class='_local' data='{0}'>{1}</span>",key,key);
    }
}


