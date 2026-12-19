// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class BMFont // TypeDefIndex: 41609
{

	// Fields
	[SerializeField]
	[HideInInspector]
	private int mSize; // 0x10
	[SerializeField]
	[HideInInspector]
	private int mBase; // 0x14
	[SerializeField]
	[HideInInspector]
	private int mWidth; // 0x18
	[SerializeField]
	[HideInInspector]
	private int mHeight; // 0x1C
	[SerializeField]
	[HideInInspector]
	private string mSpriteName; // 0x20
	[HideInInspector]
	[SerializeField]
	private List<BMGlyph> mSaved; // 0x28
	private Dictionary<int, BMGlyph> mDict; // 0x30

	// Properties
	public bool isValid { get; }
	public int charSize { get; set; }
	public int baseOffset { get; set; }
	public int texWidth { get; set; }
	public int texHeight { get; set; }
	public int glyphCount { get; }
	public string spriteName { get; set; }
	public List<BMGlyph> glyphs { get; }

	// Methods

	// RVA: 0x14B17D0 Offset: 0x14B17D0 VA: 0x14B17D0
	public bool get_isValid() { }

	// RVA: 0x14B1824 Offset: 0x14B1824 VA: 0x14B1824
	public int get_charSize() { }

	// RVA: 0x14B182C Offset: 0x14B182C VA: 0x14B182C
	public void set_charSize(int value) { }

	// RVA: 0x14B1834 Offset: 0x14B1834 VA: 0x14B1834
	public int get_baseOffset() { }

	// RVA: 0x14B183C Offset: 0x14B183C VA: 0x14B183C
	public void set_baseOffset(int value) { }

	// RVA: 0x14B1844 Offset: 0x14B1844 VA: 0x14B1844
	public int get_texWidth() { }

	// RVA: 0x14B184C Offset: 0x14B184C VA: 0x14B184C
	public void set_texWidth(int value) { }

	// RVA: 0x14B1854 Offset: 0x14B1854 VA: 0x14B1854
	public int get_texHeight() { }

	// RVA: 0x14B185C Offset: 0x14B185C VA: 0x14B185C
	public void set_texHeight(int value) { }

	// RVA: 0x14B1864 Offset: 0x14B1864 VA: 0x14B1864
	public int get_glyphCount() { }

	// RVA: 0x14B18E8 Offset: 0x14B18E8 VA: 0x14B18E8
	public string get_spriteName() { }

	// RVA: 0x14B18F0 Offset: 0x14B18F0 VA: 0x14B18F0
	public void set_spriteName(string value) { }

	// RVA: 0x14B18F8 Offset: 0x14B18F8 VA: 0x14B18F8
	public List<BMGlyph> get_glyphs() { }

	// RVA: 0x14B1900 Offset: 0x14B1900 VA: 0x14B1900
	public BMGlyph GetGlyph(int index, bool createIfMissing) { }

	// RVA: 0x14B1B30 Offset: 0x14B1B30 VA: 0x14B1B30
	public BMGlyph GetGlyph(int index) { }

	// RVA: 0x14B1B38 Offset: 0x14B1B38 VA: 0x14B1B38
	public void Clear() { }

	// RVA: 0x14B1BD0 Offset: 0x14B1BD0 VA: 0x14B1BD0
	public void Trim(int xMin, int yMin, int xMax, int yMax) { }

	// RVA: 0x14B1E18 Offset: 0x14B1E18 VA: 0x14B1E18
	public void .ctor() { }
}
