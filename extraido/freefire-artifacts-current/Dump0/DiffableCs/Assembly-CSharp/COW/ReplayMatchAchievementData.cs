// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReplayMatchAchievementData : CSVBaseData, IComparable<ReplayMatchAchievementData> // TypeDefIndex: 11837
{

	// Fields
	private ResourceID m_AchievementBigIcon; // 0x10
	private ResourceID m_AchievementBigIcon_India; // 0x14
	private ResourceID m_AchievementSmallIcon; // 0x18
	private ResourceID m_AchievementSmallIcon_India; // 0x1C
	public uint AchievementID; // 0x20
	public string m_AchievementBigIconName; // 0x28
	public ResourceID AchievementBigIconEffect; // 0x30
	public string m_AchievementSmallIconName; // 0x38
	public ResourceID AchievementSmallIconEffect; // 0x40
	public string m_AchievementName; // 0x48
	public string AchievementDes; // 0x50
	public string AchievementHighlightDes; // 0x58
	public bool SplitDes; // 0x60
	public uint Priority; // 0x64
	public uint AchievementGroup; // 0x68

	// Properties
	public ResourceID AchievementBigIcon { get; }
	public ResourceID AchievementSmallIcon { get; }
	public string AchievementName { get; }

	// Methods

	// RVA: 0x4F36718 Offset: 0x4F36718 VA: 0x4F36718
	public ResourceID get_AchievementBigIcon() { }

	// RVA: 0x4F36840 Offset: 0x4F36840 VA: 0x4F36840
	public ResourceID get_AchievementSmallIcon() { }

	// RVA: 0x4F36968 Offset: 0x4F36968 VA: 0x4F36968
	public string get_AchievementName() { }

	// RVA: 0x4F36B48 Offset: 0x4F36B48 VA: 0x4F36B48 Slot: 14
	public int CompareTo(ReplayMatchAchievementData other) { }

	// RVA: 0x4F36BB4 Offset: 0x4F36BB4 VA: 0x4F36BB4 Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x4F36E80 Offset: 0x4F36E80 VA: 0x4F36E80 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F373FC Offset: 0x4F373FC VA: 0x4F373FC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F37458 Offset: 0x4F37458 VA: 0x4F37458 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F376AC Offset: 0x4F376AC VA: 0x4F376AC
	public void .ctor() { }

	// RVA: 0x4F37764 Offset: 0x4F37764 VA: 0x4F37764
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x4F3776C Offset: 0x4F3776C VA: 0x4F3776C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F37774 Offset: 0x4F37774 VA: 0x4F37774
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F377C0 Offset: 0x4F377C0 VA: 0x4F377C0
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
