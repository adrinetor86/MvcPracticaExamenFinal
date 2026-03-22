using Newtonsoft.Json;

namespace McvCoreUtilidades.Extensions;

public static class SessionExtensions
{
    public static void SetObject(this ISession session, string key, object value)
    {
        string json= JsonConvert.SerializeObject(value);
        session.SetString(key,json);
    }

    public static T GetObject<T>(this ISession session, string key)
    {
        string data= session.GetString(key);
        if (data == null)
        {
            return default(T);
        }
        return JsonConvert.DeserializeObject<T>(data);
    }
}