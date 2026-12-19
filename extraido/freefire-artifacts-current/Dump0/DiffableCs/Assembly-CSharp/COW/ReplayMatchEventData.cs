// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ReplayMatchEventData : CSVBaseData // TypeDefIndex: 11838
{

	// Fields
	private ResourceID m_EventIcon; // 0x10
	private ResourceID m_EventIconIndia; // 0x14
	public const uint EVENT_TYPE_CONTINUOUS_KILL = 16;
	public const uint EVENT_TYPE_ACCUMULATE_KILL = 20;
	public uint AchievementGroup; // 0x18
	public string Condition; // 0x20
	public string m_EventIconName; // 0x28
	public string m_EventName; // 0x30
	public uint Score; // 0x38
	public uint EventType; // 0x3C
	public uint GameMode; // 0x40
	public uint Priority; // 0x44
	public uint AfterSecond; // 0x48
	public uint BeforeSecond; // 0x4C
	public uint SubEventType; // 0x50
	public uint AchievementID; // 0x54
	public uint EventID; // 0x58

	// Properties
	public string EventName { get; }
	public ResourceID EventIcon { get; }

	// Methods

	// RVA: 0x4F377C8 Offset: 0x4F377C8 VA: 0x4F377C8
	public string get_EventName() { }

	// RVA: 0x4F378D4 Offset: 0x4F378D4 VA: 0x4F378D4
	public ResourceID get_EventIcon() { }

	// RVA: 0x4F379FC Offset: 0x4F379FC VA: 0x4F379FC Slot: 13
	public override void PostDeserializeData() { }

	// RVA: 0x4F37B88 Offset: 0x4F37B88 VA: 0x4F37B88 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F37F74 Offset: 0x4F37F74 VA: 0x4F37F74 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F37FD0 Offset: 0x4F37FD0 VA: 0x4F37FD0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F381D0 Offset: 0x4F381D0 VA: 0x4F381D0
	public void .ctor() { }

	// RVA: 0x4F382AC Offset: 0x4F382AC VA: 0x4F382AC
	public void <>iFixBaseProxy_PostDeserializeData() { }

	// RVA: 0x4F382B4 Offset: 0x4F382B4 VA: 0x4F382B4
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F382BC Offset: 0x4F382BC VA: 0x4F382BC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F38308 Offset: 0x4F38308 VA: 0x4F38308
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
