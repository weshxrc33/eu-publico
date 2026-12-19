// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSF50BSettingRes // TypeDefIndex: 9706
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public SF50BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<SF50BCareerBaseDesc> career_bases; // 0x28
	[ProtoMember(5)]
	public List<SF50BCareerProficiencyDesc> career_proficiencies; // 0x30

	// Methods

	// RVA: 0x3DB1C4C Offset: 0x3DB1C4C VA: 0x3DB1C4C
	public void .ctor() { }
}
