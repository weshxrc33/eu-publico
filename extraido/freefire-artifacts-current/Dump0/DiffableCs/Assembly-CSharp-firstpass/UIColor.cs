// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI Color")]
[ExecuteInEditMode]
public class UIColor : UIWidget // TypeDefIndex: 41767
{

	// Fields
	protected static Shader cacheShader; // 0x0
	[HideInInspector]
	[SerializeField]
	protected bool mApplyGradient; // 0x168
	[HideInInspector]
	[SerializeField]
	protected Color mGradientTop; // 0x16C
	[HideInInspector]
	[SerializeField]
	protected Color mGradientBottom; // 0x17C

	// Properties
	public override Texture mainTexture { get; set; }
	public override Shader shader { get; set; }
	protected Color drawingColor { get; set; }

	// Methods

	// RVA: 0x1516208 Offset: 0x1516208 VA: 0x1516208 Slot: 39
	public override Texture get_mainTexture() { }

	// RVA: 0x1516210 Offset: 0x1516210 VA: 0x1516210 Slot: 40
	public override void set_mainTexture(Texture value) { }

	// RVA: 0x1516214 Offset: 0x1516214 VA: 0x1516214 Slot: 41
	public override Shader get_shader() { }

	// RVA: 0x1516310 Offset: 0x1516310 VA: 0x1516310 Slot: 42
	public override void set_shader(Shader value) { }

	// RVA: 0x1516314 Offset: 0x1516314 VA: 0x1516314
	protected Color get_drawingColor() { }

	// RVA: 0x1516324 Offset: 0x1516324 VA: 0x1516324
	protected void set_drawingColor(Color value) { }

	// RVA: 0x1516328 Offset: 0x1516328 VA: 0x1516328 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x15163C8 Offset: 0x15163C8 VA: 0x15163C8
	protected void Fill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x1516780 Offset: 0x1516780 VA: 0x1516780
	protected void AddVertexColours(BetterList<Color> cols, ref Color color, int x, int y) { }

	// RVA: 0x1516898 Offset: 0x1516898 VA: 0x1516898
	public void .ctor() { }
}
