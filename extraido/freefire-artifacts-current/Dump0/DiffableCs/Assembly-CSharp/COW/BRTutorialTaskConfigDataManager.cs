// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BRTutorialTaskConfigDataManager : SingletonModule<BRTutorialTaskConfigDataManager> // TypeDefIndex: 24756
{

	// Fields
	private CSVAsyncDataMap<uint, TutorialGoal> m_GoalConfigs; // 0x18
	private CSVAsyncDataMap<uint, TutorialSubGoal> m_SubGoalConfigs; // 0x20

	// Properties
	public CSVAsyncDataMap<uint, TutorialGoal> GoalConfigs { get; }
	public CSVAsyncDataMap<uint, TutorialSubGoal> SubGoalConfigs { get; }

	// Methods

	// RVA: 0x44D8AB0 Offset: 0x44D8AB0 VA: 0x44D8AB0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44D8DCC Offset: 0x44D8DCC VA: 0x44D8DCC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44D8EB0 Offset: 0x44D8EB0 VA: 0x44D8EB0 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44D8F10 Offset: 0x44D8F10 VA: 0x44D8F10
	public CSVAsyncDataMap<uint, TutorialGoal> get_GoalConfigs() { }

	// RVA: 0x44D8F68 Offset: 0x44D8F68 VA: 0x44D8F68
	public CSVAsyncDataMap<uint, TutorialSubGoal> get_SubGoalConfigs() { }

	// RVA: 0x44D8FC0 Offset: 0x44D8FC0 VA: 0x44D8FC0
	public uint[] GetSubGoalIds(TutorialGoal data) { }

	// RVA: 0x44D910C Offset: 0x44D910C VA: 0x44D910C
	private static uint[] NormalizeSubGoalIds(uint[] subGoalIds) { }

	// RVA: 0x44D9314 Offset: 0x44D9314 VA: 0x44D9314
	public void .ctor() { }

	// RVA: 0x44D9410 Offset: 0x44D9410 VA: 0x44D9410
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24755
{

	// Fields
	public static readonly BRTutorialTaskConfigDataManager.<>c <>9; // 0x0
	public static Func<TutorialGoal, uint> <>9__2_0; // 0x8
	public static Func<TutorialSubGoal, uint> <>9__2_1; // 0x10

	// Methods

	// RVA: 0x44D9470 Offset: 0x44D9470 VA: 0x44D9470
	private static void .cctor() { }

	// RVA: 0x44D94D4 Offset: 0x44D94D4 VA: 0x44D94D4
	public void .ctor() { }

	// RVA: 0x44D94DC Offset: 0x44D94DC VA: 0x44D94DC
	internal uint <OnInit>b__2_0(TutorialGoal value) { }

	// RVA: 0x44D94F8 Offset: 0x44D94F8 VA: 0x44D94F8
	internal uint <OnInit>b__2_1(TutorialSubGoal value) { }
}
