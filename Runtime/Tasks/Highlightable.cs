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

    private Renderer[] renderers;
    private Material[][] defaultMaterialsPerRenderer;
    private Color[][] defaultColorsPerRenderer;

    // MaterialPropertyBlock for inexpensive per-renderer overrides (no instancing)
    private MaterialPropertyBlock propBlock;
    private bool isHighlighted = false;

    private bool isPulsing = false;
    private float pulseTime = 0f;

    private void Awake()
    {
        // gather all renderers under this object (MeshRenderer, SkinnedMeshRenderer, etc.)
        renderers = GetComponentsInChildren<Renderer>();

        defaultMaterialsPerRenderer = new Material[renderers.Length][];
        defaultColorsPerRenderer = new Color[renderers.Length][];

        for (int r = 0; r < renderers.Length; r++)
        {
            var rend = renderers[r];
            var mats = rend.sharedMaterials;
            defaultMaterialsPerRenderer[r] = mats;
            defaultColorsPerRenderer[r] = new Color[mats.Length];

            for (int i = 0; i < mats.Length; i++)
            {
                var m = mats[i];
                if (m == null) { defaultColorsPerRenderer[r][i] = Color.white; continue; }
                if (m.HasProperty("_BaseColor"))
                    defaultColorsPerRenderer[r][i] = m.GetColor("_BaseColor");
                else if (m.HasProperty("_Color"))
                    defaultColorsPerRenderer[r][i] = m.GetColor("_Color");
                else if (m.HasProperty("_EmissionColor"))
                    defaultColorsPerRenderer[r][i] = m.GetColor("_EmissionColor");
                else
                    defaultColorsPerRenderer[r][i] = Color.white;
            }
        }

        propBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (!isHighlighted) return;

        if (!isPulsing) return;

        // advance pulse (keep value small and monotonic for shader)
        pulseTime += Time.deltaTime * pulseSpeed;
        float phase = (Mathf.Sin(pulseTime) + 1f) * 0.5f; // 0..1

        // Preferred: shader supports a _Pulse (0..1) and _PulseColor property.
        // We'll set those if available; otherwise fall back to tinting _BaseColor/_Color.
        for (int r = 0; r < renderers.Length; r++)
        {
            var rend = renderers[r];
            var mats = rend.sharedMaterials;
            for (int i = 0; i < mats.Length; i++)
            {
                var m = mats[i];
                propBlock.Clear();

                if (m != null && m.HasProperty("_Pulse"))
                {
                    propBlock.SetFloat("_Pulse", phase);
                    if (m.HasProperty("_PulseColor"))
                        propBlock.SetColor("_PulseColor", pulseColor);
                    else if (m.HasProperty("_EmissionColor"))
                        propBlock.SetColor("_EmissionColor", Color.Lerp(defaultColorsPerRenderer[r][i], pulseColor, phase));
                }
                else
                {
                    // fallback: lerp base color on CPU and set it
                    var lerped = Color.Lerp(defaultColorsPerRenderer[r][i], pulseColor, phase);
                    if (m != null && m.HasProperty("_BaseColor"))
                        propBlock.SetColor("_BaseColor", lerped);
                    else if (m != null && m.HasProperty("_Color"))
                        propBlock.SetColor("_Color", lerped);
                    else if (m != null && m.HasProperty("_EmissionColor"))
                        propBlock.SetColor("_EmissionColor", lerped);
                }

                rend.SetPropertyBlock(propBlock, i);
            }
        }
    }

    public void Highlight(bool highlight, bool pulse = false)
    {
        if (highlight)
        {
            isPulsing = pulse;
            pulseTime = 0f;
            isHighlighted = true;
            if (useOutlineOnly && outlineMaterial != null)
            {
                // append outline material to each renderer's material array
                for (int r = 0; r < renderers.Length; r++)
                {
                    var rend = renderers[r];
                    var baseMats = defaultMaterialsPerRenderer[r];
                    var mats = new Material[baseMats.Length + 1];
                    baseMats.CopyTo(mats, 0);
                    mats[mats.Length - 1] = outlineMaterial;
                    rend.materials = mats; // intentional instance here for outline pass
                }
            }
            else if (highlightMaterial != null)
            {
                // Prefer shader-driven pulse: set a single property if shader supports it.
                for (int r = 0; r < renderers.Length; r++)
                {
                    var rend = renderers[r];
                    var mats = rend.sharedMaterials;
                    for (int i = 0; i < mats.Length; i++)
                    {
                        var m = mats[i];
                        propBlock.Clear();

                        if (m != null && m.HasProperty("_Pulse"))
                        {
                            // start pulse at 0 (shader will use _Pulse and _PulseColor)
                            propBlock.SetFloat("_Pulse", 0f);
                            if (m.HasProperty("_PulseColor"))
                                propBlock.SetColor("_PulseColor", highlightMaterial.HasProperty("_PulseColor") ? highlightMaterial.GetColor("_PulseColor") : pulseColor);
                            else if (m.HasProperty("_EmissionColor"))
                                propBlock.SetColor("_EmissionColor", highlightMaterial.HasProperty("_EmissionColor") ? highlightMaterial.GetColor("_EmissionColor") : pulseColor);
                        }
                        else
                        {
                            // fallback: tint base color via MPB
                            if (m != null && m.HasProperty("_BaseColor"))
                                propBlock.SetColor("_BaseColor", highlightMaterial.HasProperty("_BaseColor") ? highlightMaterial.GetColor("_BaseColor") : pulseColor);
                            else if (m != null && m.HasProperty("_Color"))
                                propBlock.SetColor("_Color", highlightMaterial.HasProperty("_Color") ? highlightMaterial.GetColor("_Color") : pulseColor);
                            else if (m != null && m.HasProperty("_EmissionColor"))
                                propBlock.SetColor("_EmissionColor", highlightMaterial.HasProperty("_EmissionColor") ? highlightMaterial.GetColor("_EmissionColor") : pulseColor);
                        }

                        rend.SetPropertyBlock(propBlock, i);
                    }
                }
            }
        }
        else
        {
            isPulsing = false;
            isHighlighted = false;
            // Restore original materials and colors
            for (int r = 0; r < renderers.Length; r++)
            {
                var rend = renderers[r];
                // restore original shared materials array (no instancing)
                rend.materials = defaultMaterialsPerRenderer[r];

                // clear property blocks for each material index
                var mats = defaultMaterialsPerRenderer[r];
                for (int i = 0; i < mats.Length; i++)
                {
                    propBlock.Clear();
                    rend.SetPropertyBlock(propBlock, i);
                }
            }
        }
    }

    public void SetUseOutlineOnly(bool value)
    {
        useOutlineOnly = value;
    }
}