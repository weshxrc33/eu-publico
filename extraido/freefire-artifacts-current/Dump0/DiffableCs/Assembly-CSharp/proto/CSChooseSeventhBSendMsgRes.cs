// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseSeventhBSendMsgRes // TypeDefIndex: 9454
{

	// Fields
	[ProtoMember(1)]
	public uint send_msg_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string other_message; // 0x18
	[ProtoMember(3)]
	public ulong signature_time; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string signature; // 0x28

	// Methods

	// RVA: 0x3DAC490 Offset: 0x3DAC490 VA: 0x3DAC490
	public void .ctor() { }
}
