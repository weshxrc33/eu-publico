// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPVESettingsRes // TypeDefIndex: 9251
{

	// Fields
	[ProtoMember(1)]
	public List<PVERoundInfoDesc> round_settings; // 0x10
	[ProtoMember(2)]
	public List<PVELobbyInfoDesc> pve_lobby_settings; // 0x18
	[ProtoMember(3)]
	public List<PVEChapterInfoDesc> pve_chapter_settings; // 0x20

	// Methods

	// RVA: 0x3CB0510 Offset: 0x3CB0510 VA: 0x3CB0510
	public void .ctor() { }
}
