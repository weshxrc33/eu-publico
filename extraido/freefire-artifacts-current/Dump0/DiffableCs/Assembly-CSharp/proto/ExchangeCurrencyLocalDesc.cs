// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeCurrencyLocalDesc : IMessage // TypeDefIndex: 10438
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string origin; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string start_time; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string end_time; // 0x28
	[ProtoMember(5)]
	public uint go_pos; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string sub_go_pos; // 0x38

	// Methods

	// RVA: 0x3EC5388 Offset: 0x3EC5388 VA: 0x3EC5388
	public void .ctor() { }

	// RVA: 0x3EC541C Offset: 0x3EC541C VA: 0x3EC541C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
