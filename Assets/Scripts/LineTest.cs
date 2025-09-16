using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineTest : MonoBehaviour
{
    private LineRenderer lr;

    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.enabled = true;

        lr.positionCount = 2;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        lr.sortingLayerName = "UI";
        lr.sortingOrder = 100;

        lr.material = new Material(Shader.Find("Unlit/Color"));
        lr.material.color = Color.yellow;

        lr.SetPosition(0, new Vector3(0, 0, 0));
        lr.SetPosition(1, new Vector3(5, 0, 0));
    }
}
