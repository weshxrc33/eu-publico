// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetNColor25BSettingRes // TypeDefIndex: 9624
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public NColor25BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<NColor25BMentorSettingDesc> mentor_settings; // 0x28
	[ProtoMember(5)]
	public List<NColor25BChallengeSettingDesc> challenge_settings; // 0x30
	[ProtoMember(6)]
	public List<NColor25BGameplayDesc> gameplay_settings; // 0x38
	[ProtoMember(7)]
	public List<NColor25BNinjutsuDesc> ninjutsu_settings; // 0x40
	[ProtoMember(8)]
	public List<NColor25BKeepsakeDesc> keepsake_settings; // 0x48

	// Methods

	// RVA: 0x3DAFD1C Offset: 0x3DAFD1C VA: 0x3DAFD1C
	public void .ctor() { }
}
