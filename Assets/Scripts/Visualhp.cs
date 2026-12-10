using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Visualhp : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI texthp;
    [SerializeField] Cursor player;

    

    void UpdateText()
    {
        if (player != null && texthp != null)
        {
            texthp.text = player._hp.ToString();
        }
    }
    void Update()
    {
        UpdateText();
    }
}
