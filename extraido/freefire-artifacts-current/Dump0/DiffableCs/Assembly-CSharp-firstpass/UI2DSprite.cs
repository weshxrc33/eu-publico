// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI Unity2D Sprite")]
[ExecuteInEditMode]
public class UI2DSprite : UIBasicSprite // TypeDefIndex: 41732
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private Sprite mSprite; // 0x1E0
	[SerializeField]
	[HideInInspector]
	private Material mMat; // 0x1E8
	[HideInInspector]
	[SerializeField]
	private Shader mShader; // 0x1F0
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder; // 0x1F8
	[SerializeField]
	[HideInInspector]
	private bool mFixedAspect; // 0x208
	[SerializeField]
	[HideInInspector]
	private float mPixelSize; // 0x20C
	public Sprite nextSprite; // 0x210
	private int mPMA; // 0x218

	// Properties
	public Sprite sprite2D { get; set; }
	public override Material material { get; set; }
	public override Shader shader { get; set; }
	public override Texture mainTexture { get; }
	public override bool premultipliedAlpha { get; }
	public override float pixelSize { get; }
	public override Vector4 drawingDimensions { get; }
	public override Vector4 border { get; set; }

	// Methods

	// RVA: 0x14FCA48 Offset: 0x14FCA48 VA: 0x14FCA48
	public Sprite get_sprite2D() { }

	// RVA: 0x14FCA50 Offset: 0x14FCA50 VA: 0x14FCA50
	public void set_sprite2D(Sprite value) { }

	// RVA: 0x14FCB30 Offset: 0x14FCB30 VA: 0x14FCB30
	public void ForceSetSprite2d(Sprite spr) { }

	// RVA: 0x14FCB80 Offset: 0x14FCB80 VA: 0x14FCB80 Slot: 37
	public override Material get_material() { }

	// RVA: 0x14FCB88 Offset: 0x14FCB88 VA: 0x14FCB88 Slot: 38
	public override void set_material(Material value) { }

	// RVA: 0x14FCC70 Offset: 0x14FCC70 VA: 0x14FCC70 Slot: 41
	public override Shader get_shader() { }

	// RVA: 0x14FCDAC Offset: 0x14FCDAC VA: 0x14FCDAC Slot: 42
	public override void set_shader(Shader value) { }

	// RVA: 0x14FCED4 Offset: 0x14FCED4 VA: 0x14FCED4 Slot: 39
	public override Texture get_mainTexture() { }

	// RVA: 0x14FCFE8 Offset: 0x14FCFE8 VA: 0x14FCFE8 Slot: 54
	public override bool get_premultipliedAlpha() { }

	// RVA: 0x14FD100 Offset: 0x14FD100 VA: 0x14FD100 Slot: 55
	public override float get_pixelSize() { }

	// RVA: 0x14FD108 Offset: 0x14FD108 VA: 0x14FD108 Slot: 36
	public override Vector4 get_drawingDimensions() { }

	// RVA: 0x14FDA20 Offset: 0x14FDA20 VA: 0x14FDA20 Slot: 49
	public override Vector4 get_border() { }

	// RVA: 0x14FDA34 Offset: 0x14FDA34 VA: 0x14FDA34 Slot: 50
	public override void set_border(Vector4 value) { }

	// RVA: 0x14FDAD0 Offset: 0x14FDAD0 VA: 0x14FDAD0 Slot: 29
	protected override void OnUpdate() { }

	// RVA: 0x14FE3C8 Offset: 0x14FE3C8 VA: 0x14FE3C8 Slot: 24
	public override bool NeedUpdate() { }

	// RVA: 0x14FE46C Offset: 0x14FE46C VA: 0x14FE46C Slot: 46
	public override void MakePixelPerfect() { }

	// RVA: 0x14FE804 Offset: 0x14FE804 VA: 0x14FE804 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x14FEB2C Offset: 0x14FEB2C VA: 0x14FEB2C
	public void .ctor() { }
}
