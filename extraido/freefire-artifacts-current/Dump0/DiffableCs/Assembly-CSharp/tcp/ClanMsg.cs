// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ClanMsg // TypeDefIndex: 1678
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public uint date; // 0x18
	[ProtoMember(3)]
	public ulong msg_id; // 0x20
	[ProtoMember(4)]
	public uint msg_type; // 0x28
	[ProtoMember(5)]
	public ulong msg_trigger; // 0x30
	[ProtoMember(6)]
	public ClanMsgContent content; // 0x38
	[ProtoMember(7)]
	public List<ClanMsgReply> replies; // 0x40
	[ProtoMember(8)]
	public long create_time; // 0x48

	// Methods

	// RVA: 0x22019B4 Offset: 0x22019B4 VA: 0x22019B4
	public void .ctor() { }
}
