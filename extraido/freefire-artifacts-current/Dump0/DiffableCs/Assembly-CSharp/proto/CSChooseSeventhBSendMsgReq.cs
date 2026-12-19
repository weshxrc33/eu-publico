// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseSeventhBSendMsgReq // TypeDefIndex: 9453
{

	// Fields
	[ProtoMember(1)]
	public uint send_msg_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string other_message; // 0x18
	[ProtoMember(3)]
	public ulong signature_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string signature; // 0x28

	// Methods

	// RVA: 0x3DAC41C Offset: 0x3DAC41C VA: 0x3DAC41C
	public void .ctor() { }
}
