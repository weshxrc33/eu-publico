// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/NGUI Font")]
[ExecuteInEditMode]
public class UIFont : MonoBehaviour // TypeDefIndex: 41775
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private Material mMat; // 0x20
	[SerializeField]
	[HideInInspector]
	private Rect mUVRect; // 0x28
	[SerializeField]
	[HideInInspector]
	private BMFont mFont; // 0x38
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas; // 0x40
	[HideInInspector]
	[SerializeField]
	private UIFont mReplacement; // 0x48
	[HideInInspector]
	[SerializeField]
	private List<BMSymbol> mSymbols; // 0x50
	[SerializeField]
	[HideInInspector]
	private Font mDynamicFont; // 0x58
	[SerializeField]
	[HideInInspector]
	private int mDynamicFontSize; // 0x60
	[SerializeField]
	[HideInInspector]
	private FontStyle mDynamicFontStyle; // 0x64
	private UISpriteData mSprite; // 0x68
	private int mPMA; // 0x70
	private int mPacked; // 0x74

	// Properties
	public BMFont bmFont { get; set; }
	public int texWidth { get; set; }
	public int texHeight { get; set; }
	public bool hasSymbols { get; }
	public List<BMSymbol> symbols { get; }
	public UIAtlas atlas { get; set; }
	public Material material { get; set; }
	[Obsolete("Use UIFont.premultipliedAlphaShader instead")]
	public bool premultipliedAlpha { get; }
	public bool premultipliedAlphaShader { get; }
	public bool packedFontShader { get; }
	public Texture2D texture { get; }
	public Rect uvRect { get; set; }
	public string spriteName { get; set; }
	public bool isValid { get; }
	[Obsolete("Use UIFont.defaultSize instead")]
	public int size { get; set; }
	public int defaultSize { get; set; }
	public UISpriteData sprite { get; }
	public UIFont replacement { get; set; }
	public bool isDynamic { get; }
	public Font dynamicFont { get; set; }
	public FontStyle dynamicFontStyle { get; set; }
	private Texture dynamicTexture { get; }

	// Methods

	// RVA: 0x151C850 Offset: 0x151C850 VA: 0x151C850
	public BMFont get_bmFont() { }

	// RVA: 0x151C900 Offset: 0x151C900 VA: 0x151C900
	public void set_bmFont(BMFont value) { }

	// RVA: 0x151C9BC Offset: 0x151C9BC VA: 0x151C9BC
	public int get_texWidth() { }

	// RVA: 0x151CA8C Offset: 0x151CA8C VA: 0x151CA8C
	public void set_texWidth(int value) { }

	// RVA: 0x151CB48 Offset: 0x151CB48 VA: 0x151CB48
	public int get_texHeight() { }

	// RVA: 0x151CC18 Offset: 0x151CC18 VA: 0x151CC18
	public void set_texHeight(int value) { }

	// RVA: 0x151CCD4 Offset: 0x151CCD4 VA: 0x151CCD4
	public bool get_hasSymbols() { }

	// RVA: 0x151CDBC Offset: 0x151CDBC VA: 0x151CDBC
	public List<BMSymbol> get_symbols() { }

	// RVA: 0x151CE6C Offset: 0x151CE6C VA: 0x151CE6C
	public UIAtlas get_atlas() { }

	// RVA: 0x151CF1C Offset: 0x151CF1C VA: 0x151CF1C
	public void set_atlas(UIAtlas value) { }

	// RVA: 0x151D7F0 Offset: 0x151D7F0 VA: 0x151D7F0
	public Material get_material() { }

	// RVA: 0x151DA40 Offset: 0x151DA40 VA: 0x151DA40
	public void set_material(Material value) { }

	// RVA: 0x151DB64 Offset: 0x151DB64 VA: 0x151DB64
	public bool get_premultipliedAlpha() { }

	// RVA: 0x151DB68 Offset: 0x151DB68 VA: 0x151DB68
	public bool get_premultipliedAlphaShader() { }

	// RVA: 0x151DD5C Offset: 0x151DD5C VA: 0x151DD5C
	public bool get_packedFontShader() { }

	// RVA: 0x151DF48 Offset: 0x151DF48 VA: 0x151DF48
	public Texture2D get_texture() { }

	// RVA: 0x151D388 Offset: 0x151D388 VA: 0x151D388
	public Rect get_uvRect() { }

	// RVA: 0x151E084 Offset: 0x151E084 VA: 0x151E084
	public void set_uvRect(Rect value) { }

	// RVA: 0x151E1A8 Offset: 0x151E1A8 VA: 0x151E1A8
	public string get_spriteName() { }

	// RVA: 0x151E260 Offset: 0x151E260 VA: 0x151E260
	public void set_spriteName(string value) { }

	// RVA: 0x151E358 Offset: 0x151E358 VA: 0x151E358
	public bool get_isValid() { }

	// RVA: 0x151E414 Offset: 0x151E414 VA: 0x151E414
	public int get_size() { }

	// RVA: 0x151E5D4 Offset: 0x151E5D4 VA: 0x151E5D4
	public void set_size(int value) { }

	// RVA: 0x151E4F4 Offset: 0x151E4F4 VA: 0x151E4F4
	public int get_defaultSize() { }

	// RVA: 0x151E688 Offset: 0x151E688 VA: 0x151E688
	public void set_defaultSize(int value) { }

	// RVA: 0x151D0D4 Offset: 0x151D0D4 VA: 0x151D0D4
	public UISpriteData get_sprite() { }

	// RVA: 0x151E9E8 Offset: 0x151E9E8 VA: 0x151E9E8
	public UIFont get_replacement() { }

	// RVA: 0x151E9F0 Offset: 0x151E9F0 VA: 0x151E9F0
	public void set_replacement(UIFont value) { }

	// RVA: 0x151E73C Offset: 0x151E73C VA: 0x151E73C
	public bool get_isDynamic() { }

	// RVA: 0x151EC20 Offset: 0x151EC20 VA: 0x151EC20
	public Font get_dynamicFont() { }

	// RVA: 0x151ECD0 Offset: 0x151ECD0 VA: 0x151ECD0
	public void set_dynamicFont(Font value) { }

	// RVA: 0x151EE3C Offset: 0x151EE3C VA: 0x151EE3C
	public FontStyle get_dynamicFontStyle() { }

	// RVA: 0x151EEEC Offset: 0x151EEEC VA: 0x151EEEC
	public void set_dynamicFontStyle(FontStyle value) { }

	// RVA: 0x151EFC4 Offset: 0x151EFC4 VA: 0x151EFC4
	private void Trim() { }

	// RVA: 0x151F4D0 Offset: 0x151F4D0 VA: 0x151F4D0
	private bool References(UIFont font) { }

	// RVA: 0x151F5E0 Offset: 0x151F5E0 VA: 0x151F5E0
	public static bool CheckIfRelated(UIFont a, UIFont b) { }

	// RVA: 0x151F8B8 Offset: 0x151F8B8 VA: 0x151F8B8
	private Texture get_dynamicTexture() { }

	// RVA: 0x151D4AC Offset: 0x151D4AC VA: 0x151D4AC
	public void MarkAsChanged() { }

	// RVA: 0x151E810 Offset: 0x151E810 VA: 0x151E810
	public void UpdateUVRect() { }

	// RVA: 0x151FA88 Offset: 0x151FA88 VA: 0x151FA88
	private BMSymbol GetSymbol(string sequence, bool createIfMissing) { }

	// RVA: 0x151FC24 Offset: 0x151FC24 VA: 0x151FC24
	public BMSymbol MatchSymbol(string text, int offset, int textLength) { }

	// RVA: 0x151FE08 Offset: 0x151FE08 VA: 0x151FE08
	public void AddSymbol(string sequence, string spriteName) { }

	// RVA: 0x151FE48 Offset: 0x151FE48 VA: 0x151FE48
	public void RemoveSymbol(string sequence) { }

	// RVA: 0x151FF5C Offset: 0x151FF5C VA: 0x151FF5C
	public void RenameSymbol(string before, string after) { }

	// RVA: 0x151FF98 Offset: 0x151FF98 VA: 0x151FF98
	public bool UsesSprite(string s) { }

	// RVA: 0x1520224 Offset: 0x1520224 VA: 0x1520224
	public void .ctor() { }
}
