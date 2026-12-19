// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFeedBackDataManager : SingletonModule<UGCFeedBackDataManager> // TypeDefIndex: 11980
{

	// Fields
	private List<UGCFeedBackConfigData> m_FirstQuestionList; // 0x18
	private List<UGCFeedBackConfigData> m_SecondQuestionList; // 0x20

	// Methods

	// RVA: 0x50DCCA0 Offset: 0x50DCCA0 VA: 0x50DCCA0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50DD1B4 Offset: 0x50DD1B4 VA: 0x50DD1B4
	public List<UGCFeedBackConfigData> GetFirstQuestionList() { }

	// RVA: 0x50DD20C Offset: 0x50DD20C VA: 0x50DD20C
	public List<UGCFeedBackConfigData> GetSecondQuestionList() { }

	// RVA: 0x50DD264 Offset: 0x50DD264 VA: 0x50DD264 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50DD338 Offset: 0x50DD338 VA: 0x50DD338
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11979
{

	// Fields
	public static readonly UGCFeedBackDataManager.<>c <>9; // 0x0
	public static Comparison<UGCFeedBackConfigData> <>9__2_0; // 0x8
	public static Comparison<UGCFeedBackConfigData> <>9__2_1; // 0x10

	// Methods

	// RVA: 0x50DD404 Offset: 0x50DD404 VA: 0x50DD404
	private static void .cctor() { }

	// RVA: 0x50DD468 Offset: 0x50DD468 VA: 0x50DD468
	public void .ctor() { }

	// RVA: 0x50DD470 Offset: 0x50DD470 VA: 0x50DD470
	internal int <OnInit>b__2_0(UGCFeedBackConfigData a, UGCFeedBackConfigData b) { }

	// RVA: 0x50DD49C Offset: 0x50DD49C VA: 0x50DD49C
	internal int <OnInit>b__2_1(UGCFeedBackConfigData a, UGCFeedBackConfigData b) { }
}
