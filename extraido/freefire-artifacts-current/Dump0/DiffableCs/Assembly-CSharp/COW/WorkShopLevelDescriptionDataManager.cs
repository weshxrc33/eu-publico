// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class WorkShopLevelDescriptionDataManager : SingletonModule<WorkShopLevelDescriptionDataManager> // TypeDefIndex: 27542
{

	// Fields
	private List<WorkShopLevelDescriptionData> m_WorkShopLevelDescList; // 0x18

	// Methods

	// RVA: 0x4E4673C Offset: 0x4E4673C VA: 0x4E4673C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4E46844 Offset: 0x4E46844 VA: 0x4E46844
	public string GetKeyBySlotInfo(SceneEditSlotInfo info) { }

	// RVA: 0x4E469AC Offset: 0x4E469AC VA: 0x4E469AC
	public string GetKeyByTemplateId(uint gameMode, int templateID) { }

	// RVA: 0x4E46B18 Offset: 0x4E46B18 VA: 0x4E46B18
	public string GetCDNUrlBySlotInfo(SceneEditSlotInfo info) { }

	// RVA: 0x4E46BF4 Offset: 0x4E46BF4 VA: 0x4E46BF4
	public string GetCDNUrlByGameMode(uint gameMode, int customTemplateID = 0) { }

	// RVA: 0x4E46D58 Offset: 0x4E46D58 VA: 0x4E46D58
	public WorkShopLevelDescriptionData GetData(uint gameMode, uint templateIndex) { }

	// RVA: 0x4E46E88 Offset: 0x4E46E88 VA: 0x4E46E88 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4E46F38 Offset: 0x4E46F38 VA: 0x4E46F38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 27538
{

	// Fields
	public SceneEditSlotInfo info; // 0x10

	// Methods

	// RVA: 0x4E469A4 Offset: 0x4E469A4 VA: 0x4E469A4
	public void .ctor() { }

	// RVA: 0x4E46F90 Offset: 0x4E46F90 VA: 0x4E46F90
	internal bool <GetKeyBySlotInfo>b__0(WorkShopLevelDescriptionData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 27539
{

	// Fields
	public uint gameMode; // 0x10
	public int templateID; // 0x14

	// Methods

	// RVA: 0x4E46B10 Offset: 0x4E46B10 VA: 0x4E46B10
	public void .ctor() { }

	// RVA: 0x4E470D4 Offset: 0x4E470D4 VA: 0x4E470D4
	internal bool <GetKeyByTemplateId>b__0(WorkShopLevelDescriptionData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 27540
{

	// Fields
	public uint gameMode; // 0x10
	public int customTemplateID; // 0x14

	// Methods

	// RVA: 0x4E46D50 Offset: 0x4E46D50 VA: 0x4E46D50
	public void .ctor() { }

	// RVA: 0x4E47180 Offset: 0x4E47180 VA: 0x4E47180
	internal bool <GetCDNUrlByGameMode>b__0(WorkShopLevelDescriptionData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 27541
{

	// Fields
	public uint gameMode; // 0x10
	public uint templateIndex; // 0x14

	// Methods

	// RVA: 0x4E46E80 Offset: 0x4E46E80 VA: 0x4E46E80
	public void .ctor() { }

	// RVA: 0x4E472A0 Offset: 0x4E472A0 VA: 0x4E472A0
	internal bool <GetData>b__0(WorkShopLevelDescriptionData x) { }
}
