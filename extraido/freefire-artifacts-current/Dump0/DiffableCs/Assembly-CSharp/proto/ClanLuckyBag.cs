// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanLuckyBag // TypeDefIndex: 7986
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public ulong bag_id; // 0x18
	[ProtoMember(3)]
	public ulong creater_id; // 0x20
	[ProtoMember(4)]
	public ulong created_at; // 0x28
	[ProtoMember(5)]
	public uint total_num; // 0x30
	[ProtoMember(6)]
	public uint taken_num; // 0x34
	[ProtoMember(7)]
	public uint reason; // 0x38
	[ProtoMember(8)]
	public uint level; // 0x3C

	// Methods

	// RVA: 0x3BA2DA8 Offset: 0x3BA2DA8 VA: 0x3BA2DA8
	public void .ctor() { }
}
