// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class AchievementSubTypeDataManager : SingletonModule<AchievementSubTypeDataManager> // TypeDefIndex: 24646
{

	// Fields
	private CSVAsyncDataMap<uint, AchievementSubTypeData> m_Dict; // 0x18
	private List<CSVBaseData> m_List; // 0x20

	// Methods

	// RVA: 0x448F3D4 Offset: 0x448F3D4 VA: 0x448F3D4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x448F5C0 Offset: 0x448F5C0 VA: 0x448F5C0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x448F65C Offset: 0x448F65C VA: 0x448F65C Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x448F6BC Offset: 0x448F6BC VA: 0x448F6BC
	public AchievementSubTypeData GetAchievementSubTypeDataBySubTypeId(uint subTypeId) { }

	// RVA: 0x448F788 Offset: 0x448F788 VA: 0x448F788
	public List<AchievementSubTypeData> GetAchievementSubTypeDataListByTypeId(uint typeId) { }

	// RVA: 0x448FAB8 Offset: 0x448FAB8 VA: 0x448FAB8
	public List<AchievementSubTypeData> GetBigEventSubTypeDataListForAchievement() { }

	// RVA: 0x448FCA8 Offset: 0x448FCA8 VA: 0x448FCA8
	public void .ctor() { }

	// RVA: 0x448FDA4 Offset: 0x448FDA4 VA: 0x448FDA4
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24645
{

	// Fields
	public static readonly AchievementSubTypeDataManager.<>c <>9; // 0x0
	public static Func<AchievementSubTypeData, uint> <>9__2_0; // 0x8
	public static Comparison<AchievementSubTypeData> <>9__7_0; // 0x10

	// Methods

	// RVA: 0x448FE04 Offset: 0x448FE04 VA: 0x448FE04
	private static void .cctor() { }

	// RVA: 0x448FE68 Offset: 0x448FE68 VA: 0x448FE68
	public void .ctor() { }

	// RVA: 0x448FE70 Offset: 0x448FE70 VA: 0x448FE70
	internal uint <OnInit>b__2_0(AchievementSubTypeData value) { }

	// RVA: 0x448FE8C Offset: 0x448FE8C VA: 0x448FE8C
	internal int <GetBigEventSubTypeDataListForAchievement>b__7_0(AchievementSubTypeData a, AchievementSubTypeData b) { }
}
