// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditSettingDesc : IMessage // TypeDefIndex: 10758
{

	// Fields
	[ProtoMember(1)]
	public uint credit_max; // 0x10
	[ProtoMember(2)]
	public uint credit_min; // 0x14
	[ProtoMember(3)]
	public uint credit_default; // 0x18
	[ProtoMember(4)]
	public uint teammate_report_mail_threshold; // 0x1C
	[ProtoMember(9)]
	public uint unreduce_survival_time; // 0x20

	// Methods

	// RVA: 0x3FC0DFC Offset: 0x3FC0DFC VA: 0x3FC0DFC
	public void .ctor() { }

	// RVA: 0x3FC0E04 Offset: 0x3FC0E04 VA: 0x3FC0E04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
