// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class NewLuckyBagReq // TypeDefIndex: 1670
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
	public uint reason; // 0x34
	[ProtoMember(7)]
	public uint level; // 0x38
	[ProtoMember(8)]
	public uint type; // 0x3C

	// Methods

	// RVA: 0x2201760 Offset: 0x2201760 VA: 0x2201760
	public void .ctor() { }
}
