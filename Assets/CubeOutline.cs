
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class CubeOutline : MonoBehaviour
{
    void Start()
    {
        LineRenderer line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.positionCount = 16;
        line.loop = false;
        line.startWidth = 0.025f;
        line.endWidth = 0.025f;
        line.numCornerVertices = 2;

        Vector3[] points =
        {
            new(-.5f,-.5f,-.5f),
            new(.5f,-.5f,-.5f),
            new(.5f,.5f,-.5f),
            new(-.5f,.5f,-.5f),
            new(-.5f,-.5f,-.5f),

            new(-.5f,-.5f,.5f),
            new(.5f,-.5f,.5f),
            new(.5f,.5f,.5f),
            new(-.5f,.5f,.5f),
            new(-.5f,-.5f,.5f),

            new(.5f,-.5f,.5f),
            new(.5f,-.5f,-.5f),
            new(.5f,.5f,-.5f),
            new(.5f,.5f,.5f),
            new(-.5f,.5f,.5f),
            new(-.5f,.5f,-.5f)
        };

        line.SetPositions(points);

        line.material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        line.material.color = Color.cyan;
    }
}
