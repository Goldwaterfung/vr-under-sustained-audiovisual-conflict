using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnableDecode : MonoBehaviour
{
    public Toggle toggle;

    public void ApplyDecodeBypass()
    {
        AkSoundEngine.SetRTPCValue("BypassDecode", toggle.isOn ? 0f : 1f);
    }
}
