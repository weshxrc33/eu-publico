// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNB2ReSysSettingRes // TypeDefIndex: 10125
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public NB2ReSysSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<NB2ReSysMentorSettingDesc> mentor_settings; // 0x28
	[ProtoMember(5)]
	public List<NB2ReSysKeepsakeDesc> keepsake_settings; // 0x30
	[ProtoMember(6)]
	public List<NB2ReSysActivityMultiRewardDesc> activity_multi_rewards; // 0x38

	// Methods

	// RVA: 0x3DBAC7C Offset: 0x3DBAC7C VA: 0x3DBAC7C
	public void .ctor() { }
}
