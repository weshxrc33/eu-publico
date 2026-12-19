// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
public struct RectInt : IEquatable<RectInt>, IFormattable // TypeDefIndex: 42251
{

	// Fields
	private int m_XMin; // 0x0
	private int m_YMin; // 0x4
	private int m_Width; // 0x8
	private int m_Height; // 0xC

	// Properties
	public int x { get; }
	public int y { get; }
	public Vector2 center { get; }
	public Vector2Int min { get; }
	public Vector2Int max { get; }
	public int width { get; }
	public int height { get; }
	public int xMin { get; }
	public int yMin { get; }
	public int xMax { get; }
	public int yMax { get; }
	public Vector2Int position { get; }
	public Vector2Int size { get; }

	// Methods

	// RVA: 0x8D4E758 Offset: 0x8D4E758 VA: 0x8D4E758
	public int get_x() { }

	// RVA: 0x8D4E768 Offset: 0x8D4E768 VA: 0x8D4E768
	public int get_y() { }

	// RVA: 0x8D4E778 Offset: 0x8D4E778 VA: 0x8D4E778
	public Vector2 get_center() { }

	// RVA: 0x8D4E7B8 Offset: 0x8D4E7B8 VA: 0x8D4E7B8
	public Vector2Int get_min() { }

	// RVA: 0x8D4E948 Offset: 0x8D4E948 VA: 0x8D4E948
	public Vector2Int get_max() { }

	// RVA: 0x8D4EAD8 Offset: 0x8D4EAD8 VA: 0x8D4EAD8
	public int get_width() { }

	// RVA: 0x8D4EAE8 Offset: 0x8D4EAE8 VA: 0x8D4EAE8
	public int get_height() { }

	// RVA: 0x8D4EAF8 Offset: 0x8D4EAF8 VA: 0x8D4EAF8
	public int get_xMin() { }

	// RVA: 0x8D4EBD8 Offset: 0x8D4EBD8 VA: 0x8D4EBD8
	public int get_yMin() { }

	// RVA: 0x8D4ECB8 Offset: 0x8D4ECB8 VA: 0x8D4ECB8
	public int get_xMax() { }

	// RVA: 0x8D4ED98 Offset: 0x8D4ED98 VA: 0x8D4ED98
	public int get_yMax() { }

	// RVA: 0x8D4EE78 Offset: 0x8D4EE78 VA: 0x8D4EE78
	public Vector2Int get_position() { }

	// RVA: 0x8D4EE88 Offset: 0x8D4EE88 VA: 0x8D4EE88
	public Vector2Int get_size() { }

	// RVA: 0x8D4EE98 Offset: 0x8D4EE98 VA: 0x8D4EE98 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4F114 Offset: 0x8D4F114 VA: 0x8D4F114 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D4F374 Offset: 0x8D4F374 VA: 0x8D4F374 Slot: 4
	public bool Equals(RectInt other) { }
}
