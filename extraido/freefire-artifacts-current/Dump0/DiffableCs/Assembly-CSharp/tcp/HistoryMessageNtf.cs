// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HistoryMessageNtf // TypeDefIndex: 1652
{

	// Fields
	[ProtoMember(1)]
	public ChannelIDReq channel; // 0x10
	[ProtoMember(2)]
	public List<TextMsgReq> history_messages; // 0x18

	// Methods

	// RVA: 0x2201480 Offset: 0x2201480 VA: 0x2201480
	public void .ctor() { }
}
