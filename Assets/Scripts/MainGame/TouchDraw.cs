using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchDraw : MonoBehaviour
{
    Coroutine drawing;
    public SpriteRenderer targetSprite;
    public PolygonCollider2D drawArea;
    
    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0)) //if mouse left-click down (change to if arm moves)
        {
            StartLine();
        }
        if(Input.GetMouseButtonUp(0))
        {
            FinishLine();
        }
    }

    void StartLine()
    {
        if(drawing != null)
        {
            StopCoroutine(drawing);
        }
        drawing = StartCoroutine(DrawLine());
    }

    void FinishLine()
    {
        StopCoroutine(drawing);
    }


IEnumerator DrawLine()
{
    GameObject go = Instantiate(Resources.Load<GameObject>("Line"), targetSprite.transform);
    LineRenderer line = go.GetComponent<LineRenderer>();

    line.positionCount = 0;
    line.useWorldSpace = true;

    float z = targetSprite.transform.position.z - 0.01f;

    while (true)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldPos.z = z;

        //Convert to 2D for collider check
        Vector2 point2D = worldPos;

        // Only draw inside sprite
        //if (targetSprite.bounds.Contains(worldPos))
        if(drawArea.OverlapPoint(point2D))
        {
            line.positionCount++;
            line.SetPosition(line.positionCount - 1, worldPos);
        }

        yield return null;
    }
}

  /*  IEnumerator DrawLine()
    {
        GameObject newGameObject = Instantiate(Resources.Load("Line") as GameObject);
        LineRenderer line = newGameObject.GetComponent<LineRenderer>();

        line.sortingLayerName = "TopMost";
        line.sortingOrder = 1000;
        line.positionCount = 0;

        while(true)
        {
            Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            position.z = 0;
            line.positionCount++;
            line.SetPosition(line.positionCount-1, position);
            yield return null;
        }

    }
    */
}
