// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ClanReplyMsgReq // TypeDefIndex: 1682
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public ulong msg_id; // 0x18
	[ProtoMember(3)]
	public uint emoji; // 0x20
	[ProtoMember(4)]
	public ulong replier; // 0x28

	// Methods

	// RVA: 0x2201ADC Offset: 0x2201ADC VA: 0x2201ADC
	public void .ctor() { }
}
