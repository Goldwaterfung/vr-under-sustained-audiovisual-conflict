using UnityEngine;

public class SetRTPC : MonoBehaviour
{
    void Start()
    {
        AkSoundEngine.SetRTPCValue("DecodeMethod", 3f, gameObject);
    }
}
