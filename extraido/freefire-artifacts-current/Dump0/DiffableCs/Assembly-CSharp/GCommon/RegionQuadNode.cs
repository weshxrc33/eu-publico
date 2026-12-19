// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[Serializable]
public struct RegionQuadNode // TypeDefIndex: 38961
{

	// Fields
	public byte packedMeta; // 0x0
	public uint childStart; // 0x1
	private const byte LEAF_BIT = 128;
	private const byte REGION_MASK = 15;

	// Properties
	public bool IsLeaf { get; }
	public byte regionID { get; }
	public byte flags { get; }

	// Methods

	// RVA: 0x7199FB8 Offset: 0x7199FB8 VA: 0x7199FB8
	public bool get_IsLeaf() { }

	// RVA: 0x7199FD0 Offset: 0x7199FD0 VA: 0x7199FD0
	public byte get_regionID() { }

	// RVA: 0x7199FE8 Offset: 0x7199FE8 VA: 0x7199FE8
	public byte get_flags() { }

	// RVA: 0x719A000 Offset: 0x719A000 VA: 0x719A000
	public static RegionQuadNode CreateLeaf(byte regionID) { }

	// RVA: 0x719A010 Offset: 0x719A010 VA: 0x719A010
	public static RegionQuadNode CreateInternal(uint childStart) { }
}
