using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Visualizes game objects as a white graph with lines connecting them
/// </summary>
public class GraphVisualizer : MonoBehaviour
{
    [Header("Visualization Settings")]
    [Tooltip("Objects to visualize in the graph")]
    public List<GameObject> nodes = new List<GameObject>();
    
    [Tooltip("Connections between nodes (pairs of indices)")]
    public List<(int from, int to)> connections = new List<(int, int)>();
    
    [Tooltip("Material for white nodes")]
    public Material whiteMaterial;
    
    [Tooltip("Color for the connecting lines")]
    public Color lineColor = Color.white;
    
    [Tooltip("Width of the connecting lines")]
    [Range(0.01f, 1f)]
    public float lineWidth = 0.1f;

    private List<LineRenderer> lineRenderers = new List<LineRenderer>();

    private void Start()
    {
        SetupVisualization();
    }

    /// <summary>
    /// Sets up the graph visualization by applying white materials to nodes
    /// and creating line renderers for connections
    /// </summary>
    private void SetupVisualization()
    {
        // Apply white material to all nodes
        foreach (var node in nodes)
        {
            if (node != null)
            {
                ApplyWhiteMaterial(node);
            }
        }

        // Create line renderers for connections
        CreateConnections();
    }

    /// <summary>
    /// Applies a white material to a game object
    /// </summary>
    private void ApplyWhiteMaterial(GameObject obj)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null && whiteMaterial != null)
        {
            renderer.material = whiteMaterial;
        }
    }

    /// <summary>
    /// Creates line renderers to visualize connections between nodes
    /// </summary>
    private void CreateConnections()
    {
        // Clear existing line renderers
        foreach (var lineRenderer in lineRenderers)
        {
            Destroy(lineRenderer.gameObject);
        }
        lineRenderers.Clear();

        // Create new line renderers for each connection
        foreach (var (from, to) in connections)
        {
            if (from >= 0 && from < nodes.Count && to >= 0 && to < nodes.Count &&
                nodes[from] != null && nodes[to] != null)
            {
                CreateLineConnection(nodes[from], nodes[to]);
            }
        }
    }

    /// <summary>
    /// Creates a line renderer between two game objects
    /// </summary>
    private void CreateLineConnection(GameObject fromNode, GameObject toNode)
    {
        // Create a new game object for the line renderer
        GameObject lineObj = new GameObject("Line_" + fromNode.name + "_to_" + toNode.name);
        lineObj.transform.SetParent(transform);

        LineRenderer lineRenderer = lineObj.AddComponent<LineRenderer>();
        
        // Configure the line renderer
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = lineColor;
        lineRenderer.endColor = lineColor;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        
        // Set positions
        lineRenderer.SetPosition(0, fromNode.transform.position);
        lineRenderer.SetPosition(1, toNode.transform.position);
        
        lineRenderers.Add(lineRenderer);
    }

    /// <summary>
    /// Updates the line positions (call this in Update if nodes move)
    /// </summary>
    public void UpdateLinePositions()
    {
        int lineIndex = 0;
        foreach (var (from, to) in connections)
        {
            if (from >= 0 && from < nodes.Count && to >= 0 && to < nodes.Count &&
                nodes[from] != null && nodes[to] != null && lineIndex < lineRenderers.Count)
            {
                lineRenderers[lineIndex].SetPosition(0, nodes[from].transform.position);
                lineRenderers[lineIndex].SetPosition(1, nodes[to].transform.position);
                lineIndex++;
            }
        }
    }

    private void Update()
    {
        // Update lines if nodes are moving
        UpdateLinePositions();
    }
}
