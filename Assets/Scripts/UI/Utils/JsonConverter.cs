using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace UI.Utils
{
    public static class JsonConverter
    {
        public static void ObjectToJson<T>(T item, string fileName)
        {
            var json = JsonConvert.SerializeObject(item);
            File.WriteAllText(Path.Combine(Application.persistentDataPath, fileName), json);
        }

        public static string ObjectToJson<T>(T item)
        {
            return JsonConvert.SerializeObject(item);
        }

        public static T JsonToObject<T>(string fileName)
        {
            if (!File.Exists(Path.Combine(Application.persistentDataPath, fileName)))
            {
                return default(T);
            }

            var json = File.ReadAllText(Path.Combine(Application.persistentDataPath, fileName));
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static T JsonStringToObject<T>(string json)
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}