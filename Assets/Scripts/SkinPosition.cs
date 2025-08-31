using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkinPosition : MonoBehaviour
{
    private Mesh mesh;
    private Vector3[] vertices;
    private Transform skin;

    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        vertices = mesh.vertices;
        skin = transform.GetChild(1);
    }

    void Update()
    {
        for (int i = 0; i < vertices.Length; i++)
        {
            vertices[i] = skin.GetChild(i).transform.localPosition;
        }

        mesh.vertices = vertices;
        mesh.RecalculateBounds();
    }
}