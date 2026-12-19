// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCustomCardMainDescRes // TypeDefIndex: 9285
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public List<CustomCardInfoDesc> cards; // 0x18
	[ProtoMember(3)]
	public List<CustomCardProgressDesc> progress_infos; // 0x20
	[ProtoMember(4)]
	public List<CustomCardRewardDesc> floor_infos; // 0x28
	[ProtoMember(5)]
	public CustomCardConstantDesc constant; // 0x30

	// Methods

	// RVA: 0x3CB0EAC Offset: 0x3CB0EAC VA: 0x3CB0EAC
	public void .ctor() { }
}
