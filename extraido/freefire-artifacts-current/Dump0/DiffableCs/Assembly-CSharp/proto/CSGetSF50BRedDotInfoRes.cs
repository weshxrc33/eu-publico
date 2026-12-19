// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSF50BRedDotInfoRes // TypeDefIndex: 9707
{

	// Fields
	[ProtoMember(1)]
	public bool has_progress_claimable; // 0x10
	[ProtoMember(2)]
	public SF50BAccountInfo info; // 0x18
	[ProtoMember(3)]
	public SF50BSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<SF50BCareerProficiencyDesc> career_proficiencies; // 0x28

	// Methods

	// RVA: 0x3DB1D80 Offset: 0x3DB1D80 VA: 0x3DB1D80
	public void .ctor() { }
}
