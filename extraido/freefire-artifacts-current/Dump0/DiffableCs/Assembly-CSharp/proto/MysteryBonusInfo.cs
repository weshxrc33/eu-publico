// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MysteryBonusInfo // TypeDefIndex: 7815
{

	// Fields
	[ProtoMember(1)]
	public uint bonus_max; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string start_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string end_time; // 0x20
	[ProtoMember(4)]
	public uint start_time_stamp; // 0x28
	[ProtoMember(5)]
	public uint end_time_stamp; // 0x2C
	[ProtoMember(6)]
	public uint bonus_percent; // 0x30
	[ProtoMember(7)]
	public uint bonus_topup_times; // 0x34

	// Methods

	// RVA: 0x3B9A0A4 Offset: 0x3B9A0A4 VA: 0x3B9A0A4
	public void .ctor() { }
}
