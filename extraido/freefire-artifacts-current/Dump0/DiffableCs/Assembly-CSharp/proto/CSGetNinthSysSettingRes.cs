// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNinthSysSettingRes // TypeDefIndex: 10072
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public NinthSysSettingDesc setting; // 0x18
	[ProtoMember(3)]
	public List<NinthSysAwardDesc> awards; // 0x20
	[ProtoMember(4)]
	public List<NinthSysActivityMultiRewardDesc> activity_multi_rewards; // 0x28
	[ProtoMember(5)]
	public List<NinthSysSkillDesc> skills; // 0x30
	[ProtoMember(6)]
	public List<NinthSysEventDesc> events; // 0x38
	[ProtoMember(7)]
	public List<NinthSysGamePlayDesc> game_plays; // 0x40
	[ProtoMember(8)]
	public List<NinthSysActivityTipsDesc> activity_tips; // 0x48

	// Methods

	// RVA: 0x3DBA150 Offset: 0x3DBA150 VA: 0x3DBA150
	public void .ctor() { }
}
