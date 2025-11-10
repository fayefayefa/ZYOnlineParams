using UnityEngine;

namespace ZYOnlineParam.Samples.Scripts
{
    public static class Params
    {
        public static string Version = "";
        
        public static void OnGetOnlineParam(string key, string value)
        {
            if (key == "Version")
            {
                Version = value;
                Debug.Log(Version);
            }
        }
    }
}