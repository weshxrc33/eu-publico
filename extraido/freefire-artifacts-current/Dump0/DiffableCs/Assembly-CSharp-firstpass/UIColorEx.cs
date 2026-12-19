// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI ColorEx")]
public class UIColorEx : UIBasicSprite // TypeDefIndex: 41768
{

	// Fields
	protected static Shader cacheShader; // 0x0

	// Properties
	public override Texture mainTexture { get; set; }
	public override Shader shader { get; set; }
	public UIBasicSprite.ApplyGradient applyGradient { get; set; }
	public Color gradientTop { get; set; }
	public Color gradientBottom { get; set; }

	// Methods

	// RVA: 0x1516928 Offset: 0x1516928 VA: 0x1516928 Slot: 39
	public override Texture get_mainTexture() { }

	// RVA: 0x1516930 Offset: 0x1516930 VA: 0x1516930 Slot: 40
	public override void set_mainTexture(Texture value) { }

	// RVA: 0x1516934 Offset: 0x1516934 VA: 0x1516934 Slot: 41
	public override Shader get_shader() { }

	// RVA: 0x1516A30 Offset: 0x1516A30 VA: 0x1516A30 Slot: 42
	public override void set_shader(Shader value) { }

	// RVA: 0x1516A34 Offset: 0x1516A34 VA: 0x1516A34
	public UIBasicSprite.ApplyGradient get_applyGradient() { }

	// RVA: 0x1516A3C Offset: 0x1516A3C VA: 0x1516A3C
	public void set_applyGradient(UIBasicSprite.ApplyGradient value) { }

	// RVA: 0x1516A88 Offset: 0x1516A88 VA: 0x1516A88
	public Color get_gradientTop() { }

	// RVA: 0x1516A9C Offset: 0x1516A9C VA: 0x1516A9C
	public void set_gradientTop(Color value) { }

	// RVA: 0x1516B44 Offset: 0x1516B44 VA: 0x1516B44
	public Color get_gradientBottom() { }

	// RVA: 0x1516B58 Offset: 0x1516B58 VA: 0x1516B58
	public void set_gradientBottom(Color value) { }

	// RVA: 0x1516C00 Offset: 0x1516C00 VA: 0x1516C00 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x1516D18 Offset: 0x1516D18 VA: 0x1516D18
	public void .ctor() { }
}
