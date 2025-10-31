using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DropdownControlledRTPC : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _Dropdown;
    [SerializeField] private AK.Wwise.RTPC RTPC;

    public void SetRTPC()
    {
        RTPC.SetGlobalValue(_Dropdown.value);
    }

}
