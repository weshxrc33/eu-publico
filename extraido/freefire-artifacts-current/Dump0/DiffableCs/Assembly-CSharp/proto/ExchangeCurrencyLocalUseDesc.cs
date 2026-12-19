// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeCurrencyLocalUseDesc : IMessage // TypeDefIndex: 10439
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string use; // 0x18
	[ProtoMember(3)]
	public uint use_go_pos; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string use_sub_go_pos; // 0x28

	// Methods

	// RVA: 0x3EC5538 Offset: 0x3EC5538 VA: 0x3EC5538
	public void .ctor() { }

	// RVA: 0x3EC55AC Offset: 0x3EC55AC VA: 0x3EC55AC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
