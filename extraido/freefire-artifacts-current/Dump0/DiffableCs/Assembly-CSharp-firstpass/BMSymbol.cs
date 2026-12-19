// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class BMSymbol // TypeDefIndex: 41611
{

	// Fields
	public string sequence; // 0x10
	public string spriteName; // 0x18
	private UISpriteData mSprite; // 0x20
	private bool mIsValid; // 0x28
	private int mLength; // 0x2C
	private int mOffsetX; // 0x30
	private int mOffsetY; // 0x34
	private int mWidth; // 0x38
	private int mHeight; // 0x3C
	private int mAdvance; // 0x40
	private Rect mUV; // 0x44

	// Properties
	public int length { get; }
	public int offsetX { get; }
	public int offsetY { get; }
	public int width { get; }
	public int height { get; }
	public int advance { get; }
	public Rect uvRect { get; }

	// Methods

	// RVA: 0x14B2204 Offset: 0x14B2204 VA: 0x14B2204
	public int get_length() { }

	// RVA: 0x14B2238 Offset: 0x14B2238 VA: 0x14B2238
	public int get_offsetX() { }

	// RVA: 0x14B2240 Offset: 0x14B2240 VA: 0x14B2240
	public int get_offsetY() { }

	// RVA: 0x14B2248 Offset: 0x14B2248 VA: 0x14B2248
	public int get_width() { }

	// RVA: 0x14B2250 Offset: 0x14B2250 VA: 0x14B2250
	public int get_height() { }

	// RVA: 0x14B2258 Offset: 0x14B2258 VA: 0x14B2258
	public int get_advance() { }

	// RVA: 0x14B2260 Offset: 0x14B2260 VA: 0x14B2260
	public Rect get_uvRect() { }

	// RVA: 0x14B226C Offset: 0x14B226C VA: 0x14B226C
	public void MarkAsChanged() { }

	// RVA: 0x14B2274 Offset: 0x14B2274 VA: 0x14B2274
	public bool Validate(UIAtlas atlas) { }

	// RVA: 0x14B2594 Offset: 0x14B2594 VA: 0x14B2594
	public void .ctor() { }
}
