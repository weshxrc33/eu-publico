// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DigitaluniverseBThreeDesc // TypeDefIndex: 10590
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.DigitaluniverseBGateType gate_type; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public uint previous_id; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] activity_ids; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string unlock_time; // 0x28
	[ProtoMember(6)]
	public long unlock_timestamp; // 0x30
	[ProtoMember(7)]
	public uint progress; // 0x38

	// Methods

	// RVA: 0x3FB9F58 Offset: 0x3FB9F58 VA: 0x3FB9F58
	public void .ctor() { }
}
