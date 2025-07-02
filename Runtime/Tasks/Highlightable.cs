using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Highlightable : MonoBehaviour
{
    [Header("Highlight Settings")]
    [SerializeField] private Material highlightMaterial;
    [SerializeField] private Material outlineMaterial;
    [SerializeField] private bool useOutlineOnly = false;

    // [SerializeField] private bool pulseHighlight = false;
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private Color pulseColor = Color.yellow;

    private Material[] defaultMaterials;
    private Color[] defaultColors;
    private Renderer rend;

    private bool isPulsing = false;
    private float pulseTime = 0f;

    private void Awake()
    {
        rend = GetComponent<Renderer>();
        defaultMaterials = rend.materials;
        // Store the original color(s) of the first material(s)
        defaultColors = new Color[defaultMaterials.Length];
        for (int i = 0; i < defaultMaterials.Length; i++)
        {
            if (defaultMaterials[i].HasProperty("_BaseColor"))
                defaultColors[i] = defaultMaterials[i].GetColor("_BaseColor");
            else if (defaultMaterials[i].HasProperty("_Color"))
                defaultColors[i] = defaultMaterials[i].GetColor("_Color");
            else
                defaultColors[i] = Color.white;
        }
    }


    private void Update()
    {
        if (isPulsing && highlightMaterial != null)
        {
            pulseTime += Time.deltaTime * pulseSpeed;
            float t = (Mathf.Sin(pulseTime) + 1f) * 0.5f; // 0 to 1

            // Lerp between default color and highlight color
            Color lerpedColor = Color.Lerp(defaultColors[0], pulseColor, t);

            // For URP/Lit use "_BaseColor", for Standard use "_Color"
            if (highlightMaterial.HasProperty("_BaseColor"))
                highlightMaterial.SetColor("_BaseColor", lerpedColor);
            else if (highlightMaterial.HasProperty("_Color"))
                highlightMaterial.SetColor("_Color", lerpedColor);
        }
    }

    public void Highlight(bool highlight, bool pulse = false)
    {
        if (highlight)
        {
            isPulsing = pulse;
            pulseTime = 0f;
            if (useOutlineOnly && outlineMaterial != null)
            {
                Material[] mats = new Material[defaultMaterials.Length + 1];
                defaultMaterials.CopyTo(mats, 0);
                mats[mats.Length - 1] = outlineMaterial;
                rend.materials = mats;
            }
            else if (highlightMaterial != null)
            {
                Material[] mats = new Material[defaultMaterials.Length];
                for (int i = 0; i < mats.Length; i++)
                    mats[i] = highlightMaterial;
                rend.materials = mats;
            }
        }
        else
        {
            isPulsing = false;
            // Restore original materials and colors
            rend.materials = defaultMaterials;
            for (int i = 0; i < defaultMaterials.Length; i++)
            {
                if (defaultMaterials[i].HasProperty("_BaseColor"))
                    defaultMaterials[i].SetColor("_BaseColor", defaultColors[i]);
                else if (defaultMaterials[i].HasProperty("_Color"))
                    defaultMaterials[i].SetColor("_Color", defaultColors[i]);
            }
        }
    }

    public void SetUseOutlineOnly(bool value)
    {
        useOutlineOnly = value;
    }
}