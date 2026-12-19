// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSHelpTrea25BGridRes // TypeDefIndex: 9926
{

	// Fields
	[ProtoMember(1)]
	public ulong target_account_id; // 0x10
	[ProtoMember(2)]
	public uint map_id; // 0x18
	[ProtoMember(3)]
	public int grid_index; // 0x1C
	[ProtoMember(4)]
	public Trea25BErrorCode code; // 0x20
	[ProtoMember(5)]
	public uint goldenshovel_count; // 0x24
	[ProtoMember(6)]
	public Trea25BGridInfo grid_info; // 0x28
	[ProtoMember(7)]
	public List<Trea25BGridInfo> updated_grids; // 0x30
	[ProtoMember(8)]
	public uint target_be_helped_count; // 0x38

	// Methods

	// RVA: 0x3DB5F54 Offset: 0x3DB5F54 VA: 0x3DB5F54
	public void .ctor() { }
}
