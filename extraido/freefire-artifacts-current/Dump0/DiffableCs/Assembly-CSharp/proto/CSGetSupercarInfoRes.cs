// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSupercarInfoRes // TypeDefIndex: 8636
{

	// Fields
	[ProtoMember(1)]
	public uint car_id; // 0x10
	[ProtoMember(2)]
	public uint exchange_tokens; // 0x14
	[ProtoMember(3)]
	public uint rewarded_to; // 0x18
	[ProtoMember(4)]
	public List<SupercarHelpPlayer> helpers; // 0x20
	[ProtoMember(5)]
	public uint drive_sum; // 0x28
	[ProtoMember(6)]
	public long update_time; // 0x30
	[ProtoMember(7)]
	public long next_reset_time; // 0x38

	// Methods

	// RVA: 0x3C9EDCC Offset: 0x3C9EDCC VA: 0x3C9EDCC
	public void .ctor() { }
}
