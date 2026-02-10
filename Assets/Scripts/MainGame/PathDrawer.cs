using System.Collections.Generic;
using UnityEngine;

public class PathDrawer : MonoBehaviour
{
    public Path path;
    private LineRenderer myLineRenderer;

    void Start()
    {
        CreatePath();
    }

    public void CreatePath()
    {
        path = new Path(transform.position);

        myLineRenderer = gameObject.AddComponent<LineRenderer>();
        myLineRenderer.widthMultiplier = 0.2f;
        myLineRenderer.useWorldSpace = true;
    }

    public void DrawPath(List<Vector2> points)
    {
        myLineRenderer.positionCount = points.Count;

        for (int i = 0; i < points.Count; i++)
        {
            myLineRenderer.SetPosition(
                i,
                new Vector3(points[i].x, points[i].y, 0f)
            );
        }
    }
}

/*
using System.Collections;
using System.Collections.Generic;
//using Unity.VisualScripting;
using UnityEngine;

public class PathDrawer : MonoBehaviour
{
    public Path path;
    private LineRenderer myLineRenderer;

    public void CreatePath()
    {

        path = new Path(transform.position); //initialize path object

        myLineRenderer = this.AddComponent<LineRenderer>();
        myLineRenderer.widthMultiplier = 0.2f;
    }

    public void DrawPath(List<Vector2> points)
    {
        this.GetComponent<LineRenderer>().positionCount = points.Count; //update the position of the lines based on the points
        for (int i = 0; i < points.Count; i++)
        {
            this.GetComponent<LineRenderer>().SetPosition(i, points[i]);
        }
    }
}
*/