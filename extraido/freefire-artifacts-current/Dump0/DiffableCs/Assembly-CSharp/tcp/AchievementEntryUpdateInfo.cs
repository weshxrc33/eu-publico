// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AchievementEntryUpdateInfo // TypeDefIndex: 1573
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3)]
	public bool level_up; // 0x18
	[ProtoMember(4)]
	public List<AchLevelInfo> completed_level; // 0x20

	// Methods

	// RVA: 0x2200774 Offset: 0x2200774 VA: 0x2200774
	public void .ctor() { }
}
