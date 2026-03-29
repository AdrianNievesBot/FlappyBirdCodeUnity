using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Text;
public class ScoreGuyCoDe : MonoBehaviour
{
    // Start is called before the first frame update
    private TextMeshProUGUI text;
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();

    }

    // Update is called once per frame
    void Update()
    {
        StringBuilder str = new StringBuilder(128);
        foreach (char digit in GlObAlStUfF.score.ToString())
        {
            str.Append($"<sprite name=\"numbers_{digit}\">");    
        }
        text.SetText(str);
    }
}
