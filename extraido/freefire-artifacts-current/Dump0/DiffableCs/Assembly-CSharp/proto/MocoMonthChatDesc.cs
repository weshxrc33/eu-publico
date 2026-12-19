// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MocoMonthChatDesc // TypeDefIndex: 10668
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint condition; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string chat_key; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string reply_key; // 0x20

	// Methods

	// RVA: 0x3FBD4CC Offset: 0x3FBD4CC VA: 0x3FBD4CC
	public void .ctor() { }
}
