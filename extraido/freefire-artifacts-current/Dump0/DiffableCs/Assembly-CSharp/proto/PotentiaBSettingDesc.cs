// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PotentiaBSettingDesc // TypeDefIndex: 10816
{

	// Fields
	[ProtoMember(1)]
	public uint threshold_a; // 0x10
	[ProtoMember(2)]
	public uint threshold_s; // 0x14
	[ProtoMember(3)]
	public uint threshold_ss; // 0x18
	[ProtoMember(4)]
	public uint threshold_sss; // 0x1C
	[ProtoMember(5)]
	public uint friend_progress; // 0x20
	[ProtoMember(6)]
	public List<AwardDesc> friend_reward; // 0x28
	[ProtoMember(7)]
	public uint title_point; // 0x30
	[ProtoMember(8)]
	public uint threshold_ssss; // 0x34

	// Methods

	// RVA: 0x3FC5394 Offset: 0x3FC5394 VA: 0x3FC5394
	public void .ctor() { }
}
