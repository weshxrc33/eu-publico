// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NB2ReSysChallengeSettingDesc // TypeDefIndex: 10963
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint ninja_id; // 0x14
	[ProtoMember(3)]
	public uint weight; // 0x18
	[ProtoMember(4)]
	public uint challenge_times; // 0x1C
	[ProtoMember(5)]
	public uint final_score; // 0x20
	[ProtoMember(6, IsPacked = true)]
	public uint[] probability_show; // 0x28

	// Methods

	// RVA: 0x40AD620 Offset: 0x40AD620 VA: 0x40AD620
	public void .ctor() { }
}
