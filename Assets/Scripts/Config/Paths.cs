using UnityEngine;

static public class Paths 
{
   static public string FOLDER_GRUES = System.IO.Path.Combine(Application.dataPath, "Data/Grues");

    public static string[] GetXmlFiles(string folderPath)
    {
        if (!System.IO.Directory.Exists(folderPath))
        {
            Debug.LogError("Dossier introuvable : " + folderPath);
            return new string[0];
        }

        return System.IO.Directory.GetFiles(folderPath, "*.xml");
    }
}
