// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AchievementEntryInfo // TypeDefIndex: 7367
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint data; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] awarded_level; // 0x18
	[ProtoMember(4)]
	public List<AchievementLevelInfo> completed_level; // 0x20

	// Methods

	// RVA: 0x3A91A00 Offset: 0x3A91A00 VA: 0x3A91A00
	public void .ctor() { }
}
