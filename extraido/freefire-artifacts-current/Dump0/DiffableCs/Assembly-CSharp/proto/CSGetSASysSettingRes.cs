// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSASysSettingRes // TypeDefIndex: 10166
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public SASysSettingDesc settings; // 0x18
	[ProtoMember(3)]
	public List<SASysLevelDesc> levels; // 0x20
	[ProtoMember(4)]
	public List<SASysPoseDesc> poses; // 0x28
	[ProtoMember(5)]
	public List<SASysClanDesc> clans; // 0x30
	[ProtoMember(6)]
	public List<SASysPrestigeDesc> prestiges; // 0x38

	// Methods

	// RVA: 0x3DBB578 Offset: 0x3DBB578 VA: 0x3DBB578
	public void .ctor() { }
}
