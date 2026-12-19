// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/NGUI Sprite")]
public class UISprite : UIBasicSprite // TypeDefIndex: 41808
{

	// Fields
	private static Dictionary<string, string> m_SpriteNameDictionary; // 0x0
	private static readonly object m_SpriteNameDictionaryLock; // 0x8
	private static readonly int s_MatPropIDSourceAlpha; // 0x10
	private static readonly int s_MatPropIDDestAlpha; // 0x14
	private static readonly int s_MatPropIDBlendOp; // 0x18
	private static readonly int s_MatPropIDAlphaTex; // 0x1C
	public static bool EnableUIAtlasReleaser; // 0x20
	private static Dictionary<int, Dictionary<int, Material>> mCachedAtlasMaterials; // 0x28
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas; // 0x1E0
	[HideInInspector]
	[SerializeField]
	private string mSpriteName; // 0x1E8
	[HideInInspector]
	[SerializeField]
	private Material mCustomMaterial; // 0x1F0
	protected UISpriteData mSprite; // 0x1F8
	protected Material mMaterial; // 0x200
	[HideInInspector]
	[SerializeField]
	protected UIBasicSprite.BlendType mColorOverlay; // 0x208
	private int originalWidth; // 0x20C
	private int originalHeight; // 0x210
	private bool mSpriteSet; // 0x214
	public bool SpriteCDN; // 0x215
	public static bool EnableUpdate; // 0x30

	// Properties
	private Action<int> m_SpriteDestoryCallBack { get; set; }
	private Action<int> m_SpriteChangeCallBack { get; set; }
	protected string m_LastAsyncSetSpriteName { get; set; }
	private int mCustomMatPMA { get; set; }
	public string LastAsyncSetSpriteName { get; set; }
	public override Material material { get; set; }
	public Material customMaterial { get; set; }
	public override Texture mainTexture { get; }
	public UIAtlas atlas { get; set; }
	public string spriteName { get; set; }
	public bool isValid { get; }
	[Obsolete("Use 'centerType' instead")]
	public bool fillCenter { get; set; }
	public UIBasicSprite.ApplyGradient applyGradient { get; set; }
	public Color gradientTop { get; set; }
	public Color gradientBottom { get; set; }
	public override Vector4 border { get; }
	public override float pixelSize { get; }
	public override int minWidth { get; }
	public override int minHeight { get; }
	public override Vector4 drawingDimensions { get; }
	public override bool premultipliedAlpha { get; }
	public virtual UIBasicSprite.BlendType ColorOverlay { get; set; }
	public string SpriteNameWithFixedWidth { set; }
	public string SpriteNameWithFixedHeight { set; }
	public string SpriteNameWithBestFillBoarder { set; }
	public string SpriteNameWithShrinkFit { set; }
	public string SpriteNameWithShrinkFitNoSpace { set; }
	public string SpriteNameWithFillFitNoSpace { set; }

	// Methods

	// RVA: 0x13F3200 Offset: 0x13F3200 VA: 0x13F3200
	private Action<int> get_m_SpriteDestoryCallBack() { }

	// RVA: 0x13F321C Offset: 0x13F321C VA: 0x13F321C
	private void set_m_SpriteDestoryCallBack(Action<int> value) { }

	// RVA: 0x13F3250 Offset: 0x13F3250 VA: 0x13F3250
	private Action<int> get_m_SpriteChangeCallBack() { }

	// RVA: 0x13F326C Offset: 0x13F326C VA: 0x13F326C
	private void set_m_SpriteChangeCallBack(Action<int> value) { }

	// RVA: 0x13F32A0 Offset: 0x13F32A0 VA: 0x13F32A0
	protected string get_m_LastAsyncSetSpriteName() { }

	// RVA: 0x13F32BC Offset: 0x13F32BC VA: 0x13F32BC
	protected void set_m_LastAsyncSetSpriteName(string value) { }

	// RVA: 0x13F32F0 Offset: 0x13F32F0 VA: 0x13F32F0
	private int get_mCustomMatPMA() { }

	// RVA: 0x13F330C Offset: 0x13F330C VA: 0x13F330C
	private void set_mCustomMatPMA(int value) { }

	// RVA: 0x13F333C Offset: 0x13F333C VA: 0x13F333C
	public string get_LastAsyncSetSpriteName() { }

	// RVA: 0x13F3358 Offset: 0x13F3358 VA: 0x13F3358
	public void set_LastAsyncSetSpriteName(string value) { }

	// RVA: 0x13F338C Offset: 0x13F338C VA: 0x13F338C
	public void SetSpriteDestoryCallBack(Action<int> callBack) { }

	// RVA: 0x13F33C0 Offset: 0x13F33C0 VA: 0x13F33C0
	public void OnSpriteChangeCallBack(Action<int> callBack) { }

	// RVA: 0x13F33F4 Offset: 0x13F33F4 VA: 0x13F33F4
	public static void ClearCachedAtlasMaterials() { }

	// RVA: 0x13F3488 Offset: 0x13F3488 VA: 0x13F3488 Slot: 37
	public override Material get_material() { }

	// RVA: 0x13F37F4 Offset: 0x13F37F4 VA: 0x13F37F4 Slot: 38
	public override void set_material(Material value) { }

	// RVA: 0x13F3CE4 Offset: 0x13F3CE4 VA: 0x13F3CE4
	public Material get_customMaterial() { }

	// RVA: 0x13F3CEC Offset: 0x13F3CEC VA: 0x13F3CEC
	public void set_customMaterial(Material value) { }

	// RVA: 0x13F3A3C Offset: 0x13F3A3C VA: 0x13F3A3C
	private static void CopyAlphaTex(Material src, Material dst) { }

	// RVA: 0x13F3D28 Offset: 0x13F3D28 VA: 0x13F3D28 Slot: 39
	public override Texture get_mainTexture() { }

	// RVA: 0x13F3EDC Offset: 0x13F3EDC VA: 0x13F3EDC
	public UIAtlas get_atlas() { }

	// RVA: 0x13F3EE4 Offset: 0x13F3EE4 VA: 0x13F3EE4
	public void set_atlas(UIAtlas value) { }

	// RVA: 0x13F4270 Offset: 0x13F4270 VA: 0x13F4270
	private void CheckNeedClearSpriteRegisterInfo(UIAtlas oldAtlas, UIAtlas newAtlas) { }

	// RVA: 0x13F4620 Offset: 0x13F4620 VA: 0x13F4620
	public string get_spriteName() { }

	// RVA: 0x13F4568 Offset: 0x13F4568 VA: 0x13F4568
	public void set_spriteName(string value) { }

	// RVA: 0x13F4628 Offset: 0x13F4628 VA: 0x13F4628
	public bool get_isValid() { }

	// RVA: 0x13F4854 Offset: 0x13F4854 VA: 0x13F4854
	public bool get_fillCenter() { }

	// RVA: 0x13F4864 Offset: 0x13F4864 VA: 0x13F4864
	public void set_fillCenter(bool value) { }

	// RVA: 0x13F48B8 Offset: 0x13F48B8 VA: 0x13F48B8
	public UIBasicSprite.ApplyGradient get_applyGradient() { }

	// RVA: 0x13F48C0 Offset: 0x13F48C0 VA: 0x13F48C0
	public void set_applyGradient(UIBasicSprite.ApplyGradient value) { }

	// RVA: 0x13F490C Offset: 0x13F490C VA: 0x13F490C
	public Color get_gradientTop() { }

	// RVA: 0x13F4920 Offset: 0x13F4920 VA: 0x13F4920
	public void set_gradientTop(Color value) { }

	// RVA: 0x13F49C4 Offset: 0x13F49C4 VA: 0x13F49C4
	public Color get_gradientBottom() { }

	// RVA: 0x13F49D8 Offset: 0x13F49D8 VA: 0x13F49D8
	public void set_gradientBottom(Color value) { }

	// RVA: 0x13F4A7C Offset: 0x13F4A7C VA: 0x13F4A7C Slot: 49
	public override Vector4 get_border() { }

	// RVA: 0x13F4AD0 Offset: 0x13F4AD0 VA: 0x13F4AD0 Slot: 55
	public override float get_pixelSize() { }

	// RVA: 0x13F4B8C Offset: 0x13F4B8C VA: 0x13F4B8C Slot: 47
	public override int get_minWidth() { }

	// RVA: 0x13F4EA0 Offset: 0x13F4EA0 VA: 0x13F4EA0 Slot: 48
	public override int get_minHeight() { }

	// RVA: 0x13F51B4 Offset: 0x13F51B4 VA: 0x13F51B4 Slot: 36
	public override Vector4 get_drawingDimensions() { }

	// RVA: 0x13F597C Offset: 0x13F597C VA: 0x13F597C Slot: 54
	public override bool get_premultipliedAlpha() { }

	// RVA: 0x13F5B48 Offset: 0x13F5B48 VA: 0x13F5B48 Slot: 57
	public virtual UIBasicSprite.BlendType get_ColorOverlay() { }

	// RVA: 0x13F5B50 Offset: 0x13F5B50 VA: 0x13F5B50 Slot: 58
	public virtual void set_ColorOverlay(UIBasicSprite.BlendType value) { }

	// RVA: 0x13F4644 Offset: 0x13F4644 VA: 0x13F4644
	public UISpriteData GetAtlasSprite() { }

	// RVA: 0x13F44A4 Offset: 0x13F44A4 VA: 0x13F44A4
	public void SetAtlasSprite(UISpriteData sp) { }

	// RVA: 0x13F5D18 Offset: 0x13F5D18 VA: 0x13F5D18 Slot: 46
	public override void MakePixelPerfect() { }

	// RVA: 0x13F5F1C Offset: 0x13F5F1C VA: 0x13F5F1C
	public int GetOriginalHeight() { }

	// RVA: 0x13F5F24 Offset: 0x13F5F24 VA: 0x13F5F24
	public int GetOriginalWidth() { }

	// RVA: 0x13F5F2C Offset: 0x13F5F2C VA: 0x13F5F2C
	private void SetOriginalSize() { }

	// RVA: 0x13F5F5C Offset: 0x13F5F5C VA: 0x13F5F5C
	public void set_SpriteNameWithFixedWidth(string value) { }

	// RVA: 0x13F5FF0 Offset: 0x13F5FF0 VA: 0x13F5FF0
	public void set_SpriteNameWithFixedHeight(string value) { }

	// RVA: 0x13F6084 Offset: 0x13F6084 VA: 0x13F6084
	public void set_SpriteNameWithBestFillBoarder(string value) { }

	// RVA: 0x13F6150 Offset: 0x13F6150 VA: 0x13F6150
	public void set_SpriteNameWithShrinkFit(string value) { }

	// RVA: 0x13F6250 Offset: 0x13F6250 VA: 0x13F6250
	public void set_SpriteNameWithShrinkFitNoSpace(string value) { }

	// RVA: 0x13F65B0 Offset: 0x13F65B0 VA: 0x13F65B0
	public void set_SpriteNameWithFillFitNoSpace(string value) { }

	// RVA: 0x13F68F4 Offset: 0x13F68F4 VA: 0x13F68F4
	public void SetSpriteNameWithBestFillBoarderWithNoSpace(string value, float sizeMaxRatio) { }

	// RVA: 0x13F6C6C Offset: 0x13F6C6C VA: 0x13F6C6C Slot: 23
	protected override void Awake() { }

	// RVA: 0x13F6DE8 Offset: 0x13F6DE8 VA: 0x13F6DE8
	private void OnDestroy() { }

	// RVA: 0x13F6E38 Offset: 0x13F6E38 VA: 0x13F6E38 Slot: 20
	protected override void OnEnable() { }

	// RVA: 0x13F6F34 Offset: 0x13F6F34 VA: 0x13F6F34 Slot: 22
	protected override void OnDisable() { }

	// RVA: 0x13F7030 Offset: 0x13F7030 VA: 0x13F7030 Slot: 21
	protected override void OnInit() { }

	// RVA: 0x13F706C Offset: 0x13F706C VA: 0x13F706C Slot: 29
	protected override void OnUpdate() { }

	// RVA: 0x13F719C Offset: 0x13F719C VA: 0x13F719C Slot: 24
	public override bool NeedUpdate() { }

	// RVA: 0x13F723C Offset: 0x13F723C VA: 0x13F723C Slot: 51
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color> cols) { }

	// RVA: 0x13F75B4 Offset: 0x13F75B4 VA: 0x13F75B4
	public void SetDimensions(int w, int h, bool updateOriginalSize) { }

	// RVA: 0x13F75C8 Offset: 0x13F75C8 VA: 0x13F75C8 Slot: 59
	public virtual void OnColorOverLayChange() { }

	// RVA: 0x13F7888 Offset: 0x13F7888 VA: 0x13F7888
	public static void ClearUISpriteCache() { }

	// RVA: 0x13F7A90 Offset: 0x13F7A90 VA: 0x13F7A90 Slot: 6
	public override void OnBeforeSerialize() { }

	// RVA: 0x13F7A98 Offset: 0x13F7A98 VA: 0x13F7A98 Slot: 7
	public override void OnAfterDeserialize() { }

	// RVA: 0x13F7CBC Offset: 0x13F7CBC VA: 0x13F7CBC
	public void .ctor() { }

	// RVA: 0x13F7D44 Offset: 0x13F7D44 VA: 0x13F7D44
	private static void .cctor() { }
}
