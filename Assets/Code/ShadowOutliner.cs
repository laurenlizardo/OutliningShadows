using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[RequireComponent(typeof(MeshFilter))]
public class ShadowOutliner : MonoBehaviour
{
    public Transform LightSource;
    
    private Mesh _mesh;
    private List<Transform> _meshVertices = new List<Transform>();
    private List<Transform> _shadowVertices = new List<Transform>();

    private LayerMask _groundLayer = 1 << 6;
    
    void Start()
    {
        // Initialize private variables
        _mesh = GetComponent<MeshFilter>().mesh;
        
        for (int i = 0; i < _mesh.vertices.Length; i++)
        {
            Debug.Log(string.Format("Local position of vertex: {0}", _mesh.vertices[i]));   // Returns local positions

            Vector3 convertedPosition = transform.TransformPoint(_mesh.vertices[i]);    // Converts the vertex to world position. Both give the same results
            //Vector3 convertedPosition = transform.localToWorldMatrix.MultiplyPoint3x4(_mesh.vertices[i]);
            
            if (!_meshVertices.Any(x => x.position == convertedPosition))   // Checks if the vertex exists in the collection
            {
                GameObject meshVertexGO = new GameObject(string.Format("Mesh Vertex {0}", i));   // Creates a game object to represent the vertex and parent it to the cube
                meshVertexGO.transform.position = convertedPosition;    // Assigns the vertex's position to be the cube mesh filter vertex position converted to world space
                meshVertexGO.transform.SetParent(transform);    // Sets the parent of the vertex to be the cube so that its position updates when the cube moves
                _meshVertices.Add(meshVertexGO.transform);      // Adds the vertex to _cubeVertices
                
                // Create a shadow vertex counterpart. Its position will be updated by Update().
                GameObject shadowVertexGO = new GameObject(string.Format("Shadow Vertex {0}", i));
                shadowVertexGO.transform.SetParent(transform);
                _shadowVertices.Add(shadowVertexGO.transform);
            }
        }
    }

    void Update()
    {
        for (int i = 0; i < _meshVertices.Count; i++)
        {
            // Draw the raycast from LightSource to the mesh's world space vertices
            Debug.DrawRay(LightSource.position, 
                (_meshVertices[i].position - LightSource.position) * 10f, 
                Color.red);
            
            // Detect collision with the ground and assign the shadow vertex's position to the collision point
            if (Physics.Raycast(LightSource.position, 
                    (_meshVertices[i].position - LightSource.position) * 10f, 
                    out RaycastHit outHit, 
                    100, 
                    _groundLayer))
            {
                _shadowVertices[i].position = outHit.point;
            }
        }
         
        // Draw a ray from every shadow vertex to the other shadow vertices
        for (int j = 0; j < _shadowVertices.Count; j++)
        {
            if (j == _shadowVertices.Count - 1)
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