// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class RegionMaskData // TypeDefIndex: 38964
{

	// Fields
	private RegionMaskHeader m_header; // 0x10
	private RegionColorEntry[] m_colorTable; // 0x40
	private byte[] m_typemask; // 0x48
	private uint[] m_internalChildStart; // 0x50
	private uint[] m_leafChildStart; // 0x58
	private byte[] m_leafRegionID; // 0x60
	private bool m_rootIsLeaf; // 0x68
	private RegionQuadNode[] m_nodes; // 0x70
	private static readonly int[] s_popCount4Tbl; // 0x0

	// Properties
	public RegionMaskHeader Header { get; }
	public RegionColorEntry[] ColorTable { get; }
	public byte[] Typemask { get; }
	public uint[] InternalChildStart { get; }
	public uint[] LeafChildStart { get; }
	public byte[] LeafRegionID { get; }
	public bool RootIsLeaf { get; }
	public RegionQuadNode[] Nodes { get; }

	// Methods

	// RVA: 0x719A09C Offset: 0x719A09C VA: 0x719A09C
	public RegionMaskHeader get_Header() { }

	// RVA: 0x719A0B0 Offset: 0x719A0B0 VA: 0x719A0B0
	public RegionColorEntry[] get_ColorTable() { }

	// RVA: 0x719A0B8 Offset: 0x719A0B8 VA: 0x719A0B8
	public byte[] get_Typemask() { }

	// RVA: 0x719A0C0 Offset: 0x719A0C0 VA: 0x719A0C0
	public uint[] get_InternalChildStart() { }

	// RVA: 0x719A0C8 Offset: 0x719A0C8 VA: 0x719A0C8
	public uint[] get_LeafChildStart() { }

	// RVA: 0x719A0D0 Offset: 0x719A0D0 VA: 0x719A0D0
	public byte[] get_LeafRegionID() { }

	// RVA: 0x719A0D8 Offset: 0x719A0D8 VA: 0x719A0D8
	public bool get_RootIsLeaf() { }

	// RVA: 0x719A0E0 Offset: 0x719A0E0 VA: 0x719A0E0
	public RegionQuadNode[] get_Nodes() { }

	// RVA: 0x719A0E8 Offset: 0x719A0E8 VA: 0x719A0E8
	public void .ctor() { }

	// RVA: 0x719A0F0 Offset: 0x719A0F0 VA: 0x719A0F0
	public void .ctor(RegionMaskHeader header, RegionQuadNode[] nodes, RegionColorEntry[] colorTable) { }

	// RVA: 0x719A15C Offset: 0x719A15C VA: 0x719A15C
	public bool BuildSplitArrays(bool releaseFlatNodes) { }

	// RVA: 0x719AE68 Offset: 0x719AE68 VA: 0x719AE68
	public bool LoadFromStream(BinaryReader reader) { }

	// RVA: 0x719B60C Offset: 0x719B60C VA: 0x719B60C
	private bool LoadV3Payload(BinaryReader reader) { }

	// RVA: 0x719B918 Offset: 0x719B918 VA: 0x719B918
	private static int PopCount4(byte nibble) { }

	// RVA: 0x719B9BC Offset: 0x719B9BC VA: 0x719B9BC
	public void SaveToStream(BinaryWriter writer) { }

	// RVA: 0x719BDD8 Offset: 0x719BDD8 VA: 0x719BDD8
	public bool LoadFromBytes(byte[] bytes) { }

	// RVA: 0x719C058 Offset: 0x719C058 VA: 0x719C058
	public byte[] ToBytes() { }

	// RVA: 0x719C308 Offset: 0x719C308 VA: 0x719C308
	public int GetMemorySize() { }

	// RVA: 0x719C354 Offset: 0x719C354 VA: 0x719C354
	public int GetFileSize() { }

	// RVA: 0x719C38C Offset: 0x719C38C VA: 0x719C38C
	private static void .cctor() { }
}
