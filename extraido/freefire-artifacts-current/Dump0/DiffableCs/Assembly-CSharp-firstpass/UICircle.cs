// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI Circle")]
[ExecuteInEditMode]
public class UICircle : UIWidget // TypeDefIndex: 41766
{

	// Fields
	protected static Shader cacheShader; // 0x0
	[HideInInspector]
	[SerializeField]
	protected bool mApplyGradient; // 0x168
	[SerializeField]
	[HideInInspector]
	protected Gradient mGradient; // 0x170
	[SerializeField]
	[HideInInspector]
	protected RingSizeMode mRingSizeMode; // 0x178
	[SerializeField]
	[HideInInspector]
	[Range(0, 1)]
	protected float mInnerRadius; // 0x17C
	[HideInInspector]
	[SerializeField]
	protected float mRingWidth; // 0x180
	[SerializeField]
	[HideInInspector]
	protected CircleTextureType mTextureType; // 0x184
	[HideInInspector]
	[SerializeField]
	protected Texture mTexture; // 0x188
	[HideInInspector]
	[SerializeField]
	protected UIAtlas mAtlas; // 0x190
	[HideInInspector]
	[SerializeField]
	protected string mSpriteName; // 0x198
	[HideInInspector]
	[SerializeField]
	protected float mSpriteOuterUVScale; // 0x1A0

	// Properties
	public override Texture mainTexture { get; set; }
	public override Shader shader { get; set; }
	protected Color drawingColor { get; set; }
	public bool applyGradient { get; set; }
	public Gradient gradient { get; set; }
	public RingSizeMode ringSizeMode { get; set; }
	public float innerRadius { get; set; }
	public float ringWidth { get; set; }
	public float outerRadius { get; }
	public float effectiveInnerRadius { get; }
	public CircleTextureType textureType { get; set; }
	public Texture texture { get; set; }
	public UIAtlas atlas { get; set; }
	public string spriteName { get; set; }
	public float spriteOuterUVScale { get; set; }

	// Methods

	// RVA: 0x1514BA4 Offset: 0x1514BA4 VA: 0x1514BA4
	protected static Vector2 PackColorToRGBA(Color c) { }

	// RVA: 0x1514E70 Offset: 0x1514E70 VA: 0x1514E70 Slot: 39
	public override Texture get_mainTexture() { }

	// RVA: 0x1514F94 Offset: 0x1514F94 VA: 0x1514F94 Slot: 40
	public override void set_mainTexture(Texture value) { }

	// RVA: 0x1515068 Offset: 0x1515068 VA: 0x1515068 Slot: 41
	public override Shader get_shader() { }

	// RVA: 0x1515164 Offset: 0x1515164 VA: 0x1515164 Slot: 42
	public override void set_shader(Shader value) { }

	// RVA: 0x1515168 Offset: 0x1515168 VA: 0x1515168
	protected Color get_drawingColor() { }

	// RVA: 0x1515178 Offset: 0x1515178 VA: 0x1515178
	protected void set_drawingColor(Color value) { }

	// RVA: 0x151517C Offset: 0x151517C VA: 0x151517C Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x151521C Offset: 0x151521C VA: 0x151521C
	protected void Fill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x1515BE4 Offset: 0x1515BE4 VA: 0x1515BE4
	public bool get_applyGradient() { }

	// RVA: 0x1515BEC Offset: 0x1515BEC VA: 0x1515BEC
	public void set_applyGradient(bool value) { }

	// RVA: 0x1515C38 Offset: 0x1515C38 VA: 0x1515C38
	public Gradient get_gradient() { }

	// RVA: 0x1515C40 Offset: 0x1515C40 VA: 0x1515C40
	public void set_gradient(Gradient value) { }

	// RVA: 0x1515CA4 Offset: 0x1515CA4 VA: 0x1515CA4
	public RingSizeMode get_ringSizeMode() { }

	// RVA: 0x1515CAC Offset: 0x1515CAC VA: 0x1515CAC
	public void set_ringSizeMode(RingSizeMode value) { }

	// RVA: 0x1515D78 Offset: 0x1515D78 VA: 0x1515D78
	public float get_innerRadius() { }

	// RVA: 0x1515D80 Offset: 0x1515D80 VA: 0x1515D80
	public void set_innerRadius(float value) { }

	// RVA: 0x1515DE4 Offset: 0x1515DE4 VA: 0x1515DE4
	public float get_ringWidth() { }

	// RVA: 0x1515DEC Offset: 0x1515DEC VA: 0x1515DEC
	public void set_ringWidth(float value) { }

	// RVA: 0x1515D60 Offset: 0x1515D60 VA: 0x1515D60
	public float get_outerRadius() { }

	// RVA: 0x1515B8C Offset: 0x1515B8C VA: 0x1515B8C
	public float get_effectiveInnerRadius() { }

	// RVA: 0x1515E60 Offset: 0x1515E60 VA: 0x1515E60
	public CircleTextureType get_textureType() { }

	// RVA: 0x1515E68 Offset: 0x1515E68 VA: 0x1515E68
	public void set_textureType(CircleTextureType value) { }

	// RVA: 0x1515EB4 Offset: 0x1515EB4 VA: 0x1515EB4
	public Texture get_texture() { }

	// RVA: 0x1515EBC Offset: 0x1515EBC VA: 0x1515EBC
	public void set_texture(Texture value) { }

	// RVA: 0x1515F90 Offset: 0x1515F90 VA: 0x1515F90
	public UIAtlas get_atlas() { }

	// RVA: 0x1515F98 Offset: 0x1515F98 VA: 0x1515F98
	public void set_atlas(UIAtlas value) { }

	// RVA: 0x151606C Offset: 0x151606C VA: 0x151606C
	public string get_spriteName() { }

	// RVA: 0x1516074 Offset: 0x1516074 VA: 0x1516074
	public void set_spriteName(string value) { }

	// RVA: 0x15160D8 Offset: 0x15160D8 VA: 0x15160D8
	public float get_spriteOuterUVScale() { }

	// RVA: 0x15160E0 Offset: 0x15160E0 VA: 0x15160E0
	public void set_spriteOuterUVScale(float value) { }

	// RVA: 0x1516144 Offset: 0x1516144 VA: 0x1516144
	public void .ctor() { }
}
