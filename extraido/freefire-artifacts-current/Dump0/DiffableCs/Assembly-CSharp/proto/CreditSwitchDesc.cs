// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditSwitchDesc : IMessage // TypeDefIndex: 10759
{

	// Fields
	[ProtoMember(1)]
	public bool credit_switch; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string open_key; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string close_key; // 0x20
	[ProtoMember(4)]
	public uint reduce_exemption_day_cnt; // 0x28
	[ProtoMember(5)]
	public bool write_penalty_info_switch; // 0x2C

	// Methods

	// RVA: 0x3FC0EDC Offset: 0x3FC0EDC VA: 0x3FC0EDC
	public void .ctor() { }

	// RVA: 0x3FC0F50 Offset: 0x3FC0F50 VA: 0x3FC0F50 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
