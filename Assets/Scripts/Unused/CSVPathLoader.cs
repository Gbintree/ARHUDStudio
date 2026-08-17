using UnityEngine;
using System.Collections.Generic;
using System.IO;

public class CSVPathLoader : MonoBehaviour
{
    public string fileName;
    public LineRenderer line;

    void Start()
    {
        var points = new List<Vector3>();
        var lines = File.ReadAllLines(Application.dataPath + "/" + fileName);

        foreach (var l in lines)
        {
            var s = l.Split(',');
            float x = float.Parse(s[0]);
            float y = float.Parse(s[1]);
            points.Add(new Vector3(x, 0, y));   // Z used as forward
        }

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());
    }
}

