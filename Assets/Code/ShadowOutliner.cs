using UnityEngine;
using System.Collections.Generic;

public class ShadowOutlinerUpdated : MonoBehaviour
{
    public Transform LightSource;
    
    public GameObject Polyhedron;
    private Mesh _polyhedronMesh;
    private List<Transform> _polyhedronVertices = new List<Transform>();
    private List<Transform> _shadowVertices = new List<Transform>();

    private LayerMask _groundLayer = 1 << 6;
    
    void Start()
    {
        // Initialize private variables
        _polyhedronMesh = Polyhedron.GetComponent<MeshFilter>().mesh;
        
        for (int i = 0; i < _polyhedronMesh.vertices.Length; i++)
        {
            // TODO: Removed duplicate vertices from the collection
            Debug.Log(string.Format("Local position of vertex: {0}", _polyhedronMesh.vertices[i]));   // Returns local positions

            // Create a game object to represent the vertex and parent it to the cube
            GameObject cubeVertexGO = new GameObject(string.Format("Vertex {0}", i));
            // Assign the vertex's position to be the cube mesh filter vertex position converted to world space
            // Both give the same results
            //vertexGO.transform.position = CubeGO.transform.TransformPoint(_cubeMesh.vertices[i]);
            cubeVertexGO.transform.position = Polyhedron.transform.localToWorldMatrix.MultiplyPoint3x4(_polyhedronMesh.vertices[i]);
            // Set the parent of the vertex to be the cube so that its position updates when the cube moves
            cubeVertexGO.transform.SetParent(Polyhedron.transform);
            // Add the vertex to _cubeVertices
            _polyhedronVertices.Add(cubeVertexGO.transform);
            
            // Create a shadow vertex counterpart
            GameObject shadowVertexGO = new GameObject(string.Format("Shadow Vertex {0}", i));
            shadowVertexGO.transform.SetParent(Polyhedron.transform);
            _shadowVertices.Add(shadowVertexGO.transform);
        }
    }

    void Update()
    {
        for (int i = 0; i < _polyhedronVertices.Count; i++)
        {
            // Draw the raycast from LightSource to the cube's world space vertices
            Debug.DrawRay(LightSource.position, 
                (_polyhedronVertices[i].position - LightSource.position) * 10f, 
                Color.red);
            
            // Detect collision with the ground
            if (Physics.Raycast(LightSource.position, 
                    (_polyhedronVertices[i].position - LightSource.position) * 10f, 
                    out RaycastHit outHit, 
                    100, 
                    _groundLayer))
            {
                _shadowVertices[i].position = outHit.point;
            }
        }
         
        // Draw a ray from every shadow vertex to the other shadow vertices
        for (int j = 0; j < _shadowVertices.Count - 1; j++) // Excludes the last vertex
        {
            if (j == _shadowVertices.Count - 1) // Does this part matter??
            {
                Debug.DrawRay(_shadowVertices[0].position,
                    _shadowVertices[j].position - _shadowVertices[0].position,
                    Color.green);
            }
            else
            {
                Debug.DrawRay(_shadowVertices[j].position, 
                    (_shadowVertices[j + 1].position - _shadowVertices[j].position), 
                    Color.green);
            }
        }
    }
}