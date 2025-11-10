using UnityEngine;
using ZYOnlineParam.Runtime;
using ZYOnlineParam.Samples.Scripts;

public class OnlineParamSample : MonoBehaviour
{
    void Start()
    {
        OnlineParam.StartLoad(25, 1010, "online_param", Params.OnGetOnlineParam);
    }
}
