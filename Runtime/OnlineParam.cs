using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json.Linq;

namespace ZYOnlineParam.Runtime
{
    public static class OnlineParam
    {
        private static string baseUrl = "https://zongyi-xiaoruixue.oss-cn-qingdao.aliyuncs.com/apps/";
        
        public static async void StartLoad(int platformId, int appId, string fileName, Action<string, string> callback)
        {
            string path = $"{baseUrl}{appId}/{platformId}/{fileName}.json";

            using (UnityWebRequest request = UnityWebRequest.Get(path))
            {
                await request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError(request.error);
                    return;
                }
                
                JObject jsonData = JObject.Parse(request.downloadHandler.text);
                foreach (var item in jsonData)
                {
                    callback(item.Key, item.Value.ToString());
                }
            }
        }
    }
}