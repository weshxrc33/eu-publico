// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseQuickMsgsReq // TypeDefIndex: 7846
{

	// Fields
	[ProtoMember(1)]
	public QuickMsgSettings quick_msg_settings; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20
	[ProtoMember(4)]
	public int entrance; // 0x28

	// Methods

	// RVA: 0x3B9B630 Offset: 0x3B9B630 VA: 0x3B9B630
	public void .ctor() { }
}
