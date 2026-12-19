// Dll : UnityEngine.TextRenderingModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
public struct CharacterInfo // TypeDefIndex: 44437
{

	// Fields
	public int index; // 0x0
	[Obsolete("CharacterInfo.uv is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead.")]
	public Rect uv; // 0x4
	[Obsolete("CharacterInfo.vert is deprecated. Use minX, maxX, minY, maxY instead.")]
	public Rect vert; // 0x14
	[NativeName("advance")]
	[Obsolete("CharacterInfo.width is deprecated. Use advance instead.")]
	public float width; // 0x24
	public int size; // 0x28
	public FontStyle style; // 0x2C
	[Obsolete("CharacterInfo.flipped is deprecated. Use uvBottomLeft, uvBottomRight, uvTopRight or uvTopLeft instead, which will be correct regardless of orientation.")]
	public bool flipped; // 0x30

	// Properties
	public int advance { get; }
	public int minY { get; }
	public int maxY { get; }
	public int minX { get; }
	public int maxX { get; }
	internal Vector2 uvBottomLeftUnFlipped { get; }
	internal Vector2 uvBottomRightUnFlipped { get; }
	internal Vector2 uvTopRightUnFlipped { get; }
	internal Vector2 uvTopLeftUnFlipped { get; }
	public Vector2 uvBottomLeft { get; }
	public Vector2 uvBottomRight { get; }
	public Vector2 uvTopRight { get; }
	public Vector2 uvTopLeft { get; }

	// Methods

	// RVA: 0x8E32BC0 Offset: 0x8E32BC0 VA: 0x8E32BC0
	public int get_advance() { }

	// RVA: 0x8E32DA0 Offset: 0x8E32DA0 VA: 0x8E32DA0
	public int get_minY() { }

	// RVA: 0x8E32DF0 Offset: 0x8E32DF0 VA: 0x8E32DF0
	public int get_maxY() { }

	// RVA: 0x8E32E30 Offset: 0x8E32E30 VA: 0x8E32E30
	public int get_minX() { }

	// RVA: 0x8E32E70 Offset: 0x8E32E70 VA: 0x8E32E70
	public int get_maxX() { }

	// RVA: 0x8E32EC0 Offset: 0x8E32EC0 VA: 0x8E32EC0
	internal Vector2 get_uvBottomLeftUnFlipped() { }

	// RVA: 0x8E32ED0 Offset: 0x8E32ED0 VA: 0x8E32ED0
	internal Vector2 get_uvBottomRightUnFlipped() { }

	// RVA: 0x8E32EF0 Offset: 0x8E32EF0 VA: 0x8E32EF0
	internal Vector2 get_uvTopRightUnFlipped() { }

	// RVA: 0x8E32F18 Offset: 0x8E32F18 VA: 0x8E32F18
	internal Vector2 get_uvTopLeftUnFlipped() { }

	// RVA: 0x8E32F38 Offset: 0x8E32F38 VA: 0x8E32F38
	public Vector2 get_uvBottomLeft() { }

	// RVA: 0x8E32F48 Offset: 0x8E32F48 VA: 0x8E32F48
	public Vector2 get_uvBottomRight() { }

	// RVA: 0x8E32F98 Offset: 0x8E32F98 VA: 0x8E32F98
	public Vector2 get_uvTopRight() { }

	// RVA: 0x8E32FC0 Offset: 0x8E32FC0 VA: 0x8E32FC0
	public Vector2 get_uvTopLeft() { }
}
