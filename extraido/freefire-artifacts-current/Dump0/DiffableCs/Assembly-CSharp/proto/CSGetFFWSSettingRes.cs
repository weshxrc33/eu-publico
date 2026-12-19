// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFFWSSettingRes // TypeDefIndex: 8747
{

	// Fields
	[ProtoMember(1)]
	public FFWSSettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<FFWSTeamInfoDesc> team_infos; // 0x18
	[ProtoMember(3)]
	public List<FFWSGuessingAwardDesc> awards; // 0x20
	[ProtoMember(4)]
	public List<FFWSDailyTaskTextDesc> daily_task; // 0x28
	[ProtoMember(5)]
	public List<FFWSSpecialTaskTextDesc> special_task; // 0x30

	// Methods

	// RVA: 0x3CA0F34 Offset: 0x3CA0F34 VA: 0x3CA0F34
	public void .ctor() { }
}
