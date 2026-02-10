using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] //instances of this class can be serialized and shown in the inspector

public class Path
{
    public List<Vector2>points; //vector that starts the points of the path
    
    public Path(Vector2 centre) //center point
    {
        points = new List<Vector2>
        {
            centre + Vector2.left,
            centre + Vector2.left * 0.35f,
            centre + Vector2.right * 0.35f,
            centre + Vector2.right
        };
    }

    public Vector2 this[int i] => points[i]; //allows to get elements from the list

    public int NumPoints => points.Count; //returns number of elements in list

    public int NumSegments => (points.Count - 4) / 3 + 1; //calculates number of segments based on number of points

    public void AddSegment(Vector2 anchorPos) //provides anchor to the list
    {
        points.Add(anchorPos); //update a new segment
    }

    public Vector2[] GetPointsInSegment(int i) =>
            new Vector2[] { points[i * 3], points[i * 3 + 1], points[i * 3 + 2], points[i * 3 + 3] }; //get the four points that make up a segment

    public void MovePoint(int i, Vector2 pos) => points[i] = pos; //updates point position
}
