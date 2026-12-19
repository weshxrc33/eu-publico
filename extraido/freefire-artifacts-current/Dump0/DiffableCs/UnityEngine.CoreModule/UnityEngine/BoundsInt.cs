// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
public struct BoundsInt : IEquatable<BoundsInt>, IFormattable // TypeDefIndex: 42246
{

	// Fields
	private Vector3Int m_Position; // 0x0
	private Vector3Int m_Size; // 0xC

	// Properties
	public int x { get; }
	public int y { get; }
	public int z { get; }
	public Vector3 center { get; }
	public Vector3Int min { get; }
	public Vector3Int max { get; }
	public int xMin { get; }
	public int yMin { get; }
	public int zMin { get; }
	public int xMax { get; }
	public int yMax { get; }
	public int zMax { get; }
	public Vector3Int position { get; }
	public Vector3Int size { get; }

	// Methods

	// RVA: 0x8D4AD30 Offset: 0x8D4AD30 VA: 0x8D4AD30
	public int get_x() { }

	// RVA: 0x8D4AD40 Offset: 0x8D4AD40 VA: 0x8D4AD40
	public int get_y() { }

	// RVA: 0x8D4AD50 Offset: 0x8D4AD50 VA: 0x8D4AD50
	public int get_z() { }

	// RVA: 0x8D4AD60 Offset: 0x8D4AD60 VA: 0x8D4AD60
	public Vector3 get_center() { }

	// RVA: 0x8D4ADE0 Offset: 0x8D4ADE0 VA: 0x8D4ADE0
	public Vector3Int get_min() { }

	// RVA: 0x8D4AF20 Offset: 0x8D4AF20 VA: 0x8D4AF20
	public Vector3Int get_max() { }

	// RVA: 0x8D4B060 Offset: 0x8D4B060 VA: 0x8D4B060
	public int get_xMin() { }

	// RVA: 0x8D4B140 Offset: 0x8D4B140 VA: 0x8D4B140
	public int get_yMin() { }

	// RVA: 0x8D4B220 Offset: 0x8D4B220 VA: 0x8D4B220
	public int get_zMin() { }

	// RVA: 0x8D4B300 Offset: 0x8D4B300 VA: 0x8D4B300
	public int get_xMax() { }

	// RVA: 0x8D4B3E0 Offset: 0x8D4B3E0 VA: 0x8D4B3E0
	public int get_yMax() { }

	// RVA: 0x8D4B4C0 Offset: 0x8D4B4C0 VA: 0x8D4B4C0
	public int get_zMax() { }

	// RVA: 0x8D4B5A0 Offset: 0x8D4B5A0 VA: 0x8D4B5A0
	public Vector3Int get_position() { }

	// RVA: 0x8D4B5C0 Offset: 0x8D4B5C0 VA: 0x8D4B5C0
	public Vector3Int get_size() { }

	// RVA: 0x8D4B5E0 Offset: 0x8D4B5E0 VA: 0x8D4B5E0 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4B798 Offset: 0x8D4B798 VA: 0x8D4B798 Slot: 5
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D4BB38 Offset: 0x8D4BB38 VA: 0x8D4BB38 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0x8D4BD58 Offset: 0x8D4BD58 VA: 0x8D4BD58 Slot: 4
	public bool Equals(BoundsInt other) { }

	// RVA: 0x8D4BE20 Offset: 0x8D4BE20 VA: 0x8D4BE20 Slot: 2
	public override int GetHashCode() { }
}
