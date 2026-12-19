// Dll : Assembly-CSharp.dll
// Namespace: 
[RequireComponent]
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Effects/Label Segment Gradient")]
[DisallowMultipleComponent]
public sealed class UILabelSegmentGradient : MonoBehaviour // TypeDefIndex: 882
{

	// Fields
	public const string ExampleText = "[FF0000]PLAY[-] [00FF00]BR[-] [0000FF]TO WIN AWARDS![-]";
	[Tooltip("Single-line segments identified by RGB color tags. Repeated use of one marker shares a gradient range.")]
	[SerializeField]
	private UILabelSegmentGradient.GradientSegment[] m_Segments; // 0x20
	private UILabel m_Label; // 0x28
	private bool m_RefreshPending; // 0x30
	private Color[] m_Markers; // 0x38
	private Color[] m_StartColors; // 0x40
	private Color[] m_EndColors; // 0x48
	private float[] m_MinX; // 0x50
	private float[] m_MaxX; // 0x58
	private int[] m_VertexSegments; // 0x60

	// Methods

	// RVA: 0x157F024 Offset: 0x157F024 VA: 0x157F024
	private void OnEnable() { }

	// RVA: 0x157F338 Offset: 0x157F338 VA: 0x157F338
	private void OnDisable() { }

	// RVA: 0x157F524 Offset: 0x157F524 VA: 0x157F524
	private void OnValidate() { }

	// RVA: 0x157F530 Offset: 0x157F530 VA: 0x157F530
	private void LateUpdate() { }

	// RVA: 0x157F264 Offset: 0x157F264 VA: 0x157F264
	public void Refresh() { }

	// RVA: 0x157F610 Offset: 0x157F610 VA: 0x157F610
	private void OnPostFill(UIWidget widget, int bufferOffset, BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x157FA84 Offset: 0x157FA84 VA: 0x157FA84
	private void PrepareSegments() { }

	// RVA: 0x157FD8C Offset: 0x157FD8C VA: 0x157FD8C
	private int FindSegment(Color color) { }

	// RVA: 0x157FE54 Offset: 0x157FE54 VA: 0x157FE54
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public sealed class GradientSegment // TypeDefIndex: 881
{

	// Fields
	public string name; // 0x10
	[Tooltip("RGB marker in the localized text, e.g. FF0000 for [FF0000]text[-]. Use a different marker for each segment.")]
	[ColorUsage(false)]
	public Color markerColor; // 0x18
	[ColorUsage(false)]
	public Color startColor; // 0x28
	[ColorUsage(false)]
	public Color endColor; // 0x38

	// Methods

	// RVA: 0x1580098 Offset: 0x1580098 VA: 0x1580098
	public void .ctor() { }
}
