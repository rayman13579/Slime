using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreatePrefab : MonoBehaviour
{
    public int center;
    public GameObject circle;

    private Mesh mesh;
    private Vector3[] vertices;
    private int count;
    private List<GameObject> points = new ();
    
    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        vertices = mesh.vertices;
        count = vertices.Length;
        center = vertices.Length - 1;

        for (int i = 0; i < count; i++)
        {
            GameObject child = Instantiate(circle, transform.position + vertices[i], Quaternion.identity);
            child.name = "Point " + i;
            child.transform.parent = transform;
            points.Add(child);
        }

        for (int i = 0; i < points.Count; i++)
        {
    //        if (i != center)
       //     {
                if (i == points.Count - 1)
                {
                    points[i].GetComponent<HingeJoint2D>().connectedBody = points[0].GetComponent<Rigidbody2D>();
                }
                else
                {
                    points[i].GetComponent<HingeJoint2D>().connectedBody = points[i + 1].GetComponent<Rigidbody2D>();
                }
      //      }
        }
    }

    void Update()
    {
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = points[i].transform.localPosition;
        }

        mesh.vertices = vertices;
    }
}