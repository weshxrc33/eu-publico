// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BigEventMissionManager // TypeDefIndex: 14753
{

	// Fields
	private List<IBigEventMissionData> m_MissionDataList; // 0x10
	private List<BigEventActivityTipsDesc> m_ActivityTipsDescList; // 0x18
	private uint tokenId; // 0x20
	private EActivity.SubType subType; // 0x24
	[CompilerGenerated]
	private bool <IsInitialized>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <IsLoadSpecialMission>k__BackingField; // 0x29
	private ELimitedEvent.EventID m_EventId; // 0x2C
	private UIModelBigEvent m_ModelBigEvent; // 0x30
	private readonly List<BigEventActivityTipsDesc> m_TempEventDescList; // 0x38

	// Properties
	public bool IsInitialized { get; set; }
	public bool IsLoadSpecialMission { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1708A08 Offset: 0x1708A08 VA: 0x1708A08
	public bool get_IsInitialized() { }

	[CompilerGenerated]
	// RVA: 0x1708A10 Offset: 0x1708A10 VA: 0x1708A10
	private void set_IsInitialized(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1708A18 Offset: 0x1708A18 VA: 0x1708A18
	public bool get_IsLoadSpecialMission() { }

	[CompilerGenerated]
	// RVA: 0x1708A20 Offset: 0x1708A20 VA: 0x1708A20
	private void set_IsLoadSpecialMission(bool value) { }

	// RVA: 0x1708A28 Offset: 0x1708A28 VA: 0x1708A28
	public void .ctor(uint tokenId, EActivity.SubType subType, ELimitedEvent.EventID eventId) { }

	// RVA: 0x1708B28 Offset: 0x1708B28 VA: 0x1708B28
	public void Initialize() { }

	// RVA: 0x1709374 Offset: 0x1709374 VA: 0x1709374
	public void Clear() { }

	// RVA: 0x170943C Offset: 0x170943C VA: 0x170943C
	public void Refresh() { }

	// RVA: 0x170968C Offset: 0x170968C VA: 0x170968C
	public List<IBigEventMissionData> GetMissionDataList() { }

	// RVA: 0x17096EC Offset: 0x17096EC VA: 0x17096EC
	public bool GetMissionPromptDesc(out string promptDesc, out int hashCode) { }

	// RVA: 0x170A194 Offset: 0x170A194 VA: 0x170A194
	private BigEventActivityTipsDesc GetTokenNoEnough4BubbleType() { }

	// RVA: 0x1709E1C Offset: 0x1709E1C VA: 0x1709E1C
	private BigEventActivityTipsDesc GetActivityTipsDesc(IBigEventMissionData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ActivityType // TypeDefIndex: 14750
{

	// Fields
	public int value__; // 0x0
	public const BigEventMissionManager.ActivityType Special = 0;
	public const BigEventMissionManager.ActivityType Daily = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BubbleType // TypeDefIndex: 14751
{

	// Fields
	public int value__; // 0x0
	public const BigEventMissionManager.BubbleType TokenNoEnough = 1;
	public const BigEventMissionManager.BubbleType InGameDrop = 2;
	public const BigEventMissionManager.BubbleType Progress = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14752
{

	// Fields
	public static readonly BigEventMissionManager.<>c <>9; // 0x0
	public static Comparison<BigEventActivityTipsDesc> <>9__22_0; // 0x8

	// Methods

	// RVA: 0x170A36C Offset: 0x170A36C VA: 0x170A36C
	private static void .cctor() { }

	// RVA: 0x170A3D0 Offset: 0x170A3D0 VA: 0x170A3D0
	public void .ctor() { }

	// RVA: 0x170A3D8 Offset: 0x170A3D8 VA: 0x170A3D8
	internal int <GetMissionPromptDesc>b__22_0(BigEventActivityTipsDesc a, BigEventActivityTipsDesc b) { }
}
