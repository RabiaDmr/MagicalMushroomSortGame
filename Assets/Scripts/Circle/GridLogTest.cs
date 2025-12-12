using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GridLogTest : MonoBehaviour
{
    public GridState state;
    public TextMeshProUGUI text;
    public Image image;

    private void Update()
    {
        if (state == null)
        {
            return;
        }

        image.color = state.IsOccupied ? Color.red : Color.green;
    }
    public void SetText (string name)
    {
        text.text = name;
    }
}
