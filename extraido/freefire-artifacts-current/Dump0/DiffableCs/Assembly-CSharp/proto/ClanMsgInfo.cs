// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanMsgInfo // TypeDefIndex: 8024
{

	// Fields
	[ProtoMember(1)]
	public ulong msg_id; // 0x10
	[ProtoMember(2)]
	public EClan.ClanMsgType msg_type; // 0x18
	[ProtoMember(3)]
	public ulong msg_trigger; // 0x20
	[ProtoMember(4)]
	public ClanMsgContents msg_contents; // 0x28
	[ProtoMember(5)]
	public List<ClanMsgReply> msg_replies; // 0x30
	[ProtoMember(6)]
	public long create_time; // 0x38

	// Methods

	// RVA: 0x3BA3FB4 Offset: 0x3BA3FB4 VA: 0x3BA3FB4
	public void .ctor() { }
}
