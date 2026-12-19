// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFriendReq // TypeDefIndex: 8108
{

	// Fields
	[ProtoMember(1)]
	public ulong adder; // 0x10
	[ProtoMember(2)]
	public ulong addee; // 0x18
	[ProtoMember(3)]
	public uint add_from; // 0x20
	[ProtoMember(4)]
	public uint friend_tag; // 0x24
	[ProtoMember(5)]
	public ulong match_id; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string workshop_code; // 0x30
	[ProtoMember(7)]
	public uint booyah_times; // 0x38
	[ProtoMember(8)]
	public uint saving_times; // 0x3C
	[ProtoMember(9)]
	public uint match_times; // 0x40

	// Methods

	// RVA: 0x3BA6B44 Offset: 0x3BA6B44 VA: 0x3BA6B44
	public void .ctor() { }
}
