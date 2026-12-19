// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Texture")]
public class UITexture : UIBasicSprite // TypeDefIndex: 41817
{

	// Fields
	[HideInInspector]
	[SerializeField]
	private Rect mRect; // 0x1E0
	[HideInInspector]
	[SerializeField]
	private Texture mTexture; // 0x1F0
	[HideInInspector]
	[SerializeField]
	private Material mMat; // 0x1F8
	[HideInInspector]
	[SerializeField]
	private Shader mShader; // 0x200
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder; // 0x208
	[SerializeField]
	[HideInInspector]
	private bool mFixedAspect; // 0x218
	[SerializeField]
	[HideInInspector]
	protected UIBasicSprite.BlendType mColorOverlay; // 0x21C
	private int mPMA; // 0x220

	// Properties
	public virtual UIBasicSprite.BlendType ColorOverlay { get; set; }
	public override Texture mainTexture { get; set; }
	public override Material material { get; set; }
	public override Shader shader { get; set; }
	public override bool premultipliedAlpha { get; }
	public UIBasicSprite.ApplyGradient applyGradient { get; set; }
	public Color gradientTop { get; set; }
	public Color gradientBottom { get; set; }
	public override Vector4 border { get; set; }
	public Rect uvRect { get; set; }
	public override Vector4 drawingDimensions { get; }
	public bool fixedAspect { get; set; }

	// Methods

	// RVA: 0x13FBDE0 Offset: 0x13FBDE0 VA: 0x13FBDE0 Slot: 57
	public virtual UIBasicSprite.BlendType get_ColorOverlay() { }

	// RVA: 0x13FBDE8 Offset: 0x13FBDE8 VA: 0x13FBDE8 Slot: 58
	public virtual void set_ColorOverlay(UIBasicSprite.BlendType value) { }

	// RVA: 0x13FBE44 Offset: 0x13FBE44 VA: 0x13FBE44 Slot: 39
	public override Texture get_mainTexture() { }

	// RVA: 0x13FBF34 Offset: 0x13FBF34 VA: 0x13FBF34 Slot: 40
	public override void set_mainTexture(Texture value) { }

	// RVA: 0x13F110C Offset: 0x13F110C VA: 0x13F110C Slot: 23
	protected override void Awake() { }

	// RVA: 0x13FC0E0 Offset: 0x13FC0E0 VA: 0x13FC0E0
	private void OnDestroy() { }

	// RVA: 0x13FC0E4 Offset: 0x13FC0E4 VA: 0x13FC0E4 Slot: 37
	public override Material get_material() { }

	// RVA: 0x13FC0EC Offset: 0x13FC0EC VA: 0x13FC0EC Slot: 38
	public override void set_material(Material value) { }

	// RVA: 0x13FC1E4 Offset: 0x13FC1E4 VA: 0x13FC1E4 Slot: 41
	public override Shader get_shader() { }

	// RVA: 0x13FC328 Offset: 0x13FC328 VA: 0x13FC328 Slot: 42
	public override void set_shader(Shader value) { }

	// RVA: 0x13FC4E4 Offset: 0x13FC4E4 VA: 0x13FC4E4 Slot: 54
	public override bool get_premultipliedAlpha() { }

	// RVA: 0x13FC64C Offset: 0x13FC64C VA: 0x13FC64C
	public UIBasicSprite.ApplyGradient get_applyGradient() { }

	// RVA: 0x13FC654 Offset: 0x13FC654 VA: 0x13FC654
	public void set_applyGradient(UIBasicSprite.ApplyGradient value) { }

	// RVA: 0x13FC6A0 Offset: 0x13FC6A0 VA: 0x13FC6A0
	public Color get_gradientTop() { }

	// RVA: 0x13FC6B4 Offset: 0x13FC6B4 VA: 0x13FC6B4
	public void set_gradientTop(Color value) { }

	// RVA: 0x13FC758 Offset: 0x13FC758 VA: 0x13FC758
	public Color get_gradientBottom() { }

	// RVA: 0x13FC76C Offset: 0x13FC76C VA: 0x13FC76C
	public void set_gradientBottom(Color value) { }

	// RVA: 0x13FC810 Offset: 0x13FC810 VA: 0x13FC810 Slot: 49
	public override Vector4 get_border() { }

	// RVA: 0x13FC824 Offset: 0x13FC824 VA: 0x13FC824 Slot: 50
	public override void set_border(Vector4 value) { }

	// RVA: 0x13FC8C0 Offset: 0x13FC8C0 VA: 0x13FC8C0
	public Rect get_uvRect() { }

	// RVA: 0x13F1094 Offset: 0x13F1094 VA: 0x13F1094
	public void set_uvRect(Rect value) { }

	// RVA: 0x13FC8D4 Offset: 0x13FC8D4 VA: 0x13FC8D4 Slot: 36
	public override Vector4 get_drawingDimensions() { }

	// RVA: 0x13FCC80 Offset: 0x13FCC80 VA: 0x13FCC80
	public bool get_fixedAspect() { }

	// RVA: 0x13FCC88 Offset: 0x13FCC88 VA: 0x13FCC88
	public void set_fixedAspect(bool value) { }

	// RVA: 0x13FCD60 Offset: 0x13FCD60 VA: 0x13FCD60 Slot: 46
	public override void MakePixelPerfect() { }

	// RVA: 0x13FCEEC Offset: 0x13FCEEC VA: 0x13FCEEC
	public void MakePixelPerfect(int ffwidth, int ffheight) { }

	// RVA: 0x13FD04C Offset: 0x13FD04C VA: 0x13FD04C Slot: 29
	protected override void OnUpdate() { }

	// RVA: 0x13FD284 Offset: 0x13FD284 VA: 0x13FD284 Slot: 24
	public override bool NeedUpdate() { }

	// RVA: 0x13FD2C8 Offset: 0x13FD2C8 VA: 0x13FD2C8 Slot: 28
	protected override void OnStart() { }

	// RVA: 0x13FD308 Offset: 0x13FD308 VA: 0x13FD308 Slot: 59
	public virtual void OnColorOverLayChange(bool ignoreNormal = false) { }

	// RVA: 0x13FDA04 Offset: 0x13FDA04 VA: 0x13FDA04 Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x13FDD30 Offset: 0x13FDD30 VA: 0x13FDD30
	public void SetChanged() { }

	// RVA: 0x13F1C28 Offset: 0x13F1C28 VA: 0x13F1C28
	public void .ctor() { }
}
