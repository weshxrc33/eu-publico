// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CreditAutoReportDesc : IMessage // TypeDefIndex: 10766
{

	// Fields
	[ProtoMember(1)]
	public uint behavior_rule_id; // 0x10
	[ProtoMember(2)]
	public uint report_type; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18

	// Methods

	// RVA: 0x3FC1724 Offset: 0x3FC1724 VA: 0x3FC1724
	public void .ctor() { }

	// RVA: 0x3FC172C Offset: 0x3FC172C VA: 0x3FC172C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
