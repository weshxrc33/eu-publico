// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVetBarrageInfoRes // TypeDefIndex: 8148
{

	// Fields
	[ProtoMember(1)]
	public uint main_group_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] sub_group_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] barrage_types; // 0x20
	[ProtoMember(4)]
	public uint highlight_group; // 0x28
	[ProtoMember(5)]
	public List<VetBarrageInfo> infos; // 0x30

	// Methods

	// RVA: 0x3BA77DC Offset: 0x3BA77DC VA: 0x3BA77DC
	public void .ctor() { }
}
