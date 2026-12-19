// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditFeedBackDataManager : SingletonModule<SceneEditFeedBackDataManager> // TypeDefIndex: 11982
{

	// Fields
	private List<UGCFeedBackConfigData> m_FirstQuestionList; // 0x18
	private List<UGCFeedBackConfigData> m_SecondQuestionList; // 0x20

	// Methods

	// RVA: 0x50DD4C8 Offset: 0x50DD4C8 VA: 0x50DD4C8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x50DD99C Offset: 0x50DD99C VA: 0x50DD99C
	public List<UGCFeedBackConfigData> GetFirstQuestionList() { }

	// RVA: 0x50DD9F4 Offset: 0x50DD9F4 VA: 0x50DD9F4
	public List<UGCFeedBackConfigData> GetSecondQuestionList() { }

	// RVA: 0x50DDA4C Offset: 0x50DDA4C VA: 0x50DDA4C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x50DDB20 Offset: 0x50DDB20 VA: 0x50DDB20
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11981
{

	// Fields
	public static readonly SceneEditFeedBackDataManager.<>c <>9; // 0x0
	public static Comparison<UGCFeedBackConfigData> <>9__2_0; // 0x8
	public static Comparison<UGCFeedBackConfigData> <>9__2_1; // 0x10

	// Methods

	// RVA: 0x50DDBEC Offset: 0x50DDBEC VA: 0x50DDBEC
	private static void .cctor() { }

	// RVA: 0x50DDC50 Offset: 0x50DDC50 VA: 0x50DDC50
	public void .ctor() { }

	// RVA: 0x50DDC58 Offset: 0x50DDC58 VA: 0x50DDC58
	internal int <OnInit>b__2_0(UGCFeedBackConfigData a, UGCFeedBackConfigData b) { }

	// RVA: 0x50DDC84 Offset: 0x50DDC84 VA: 0x50DDC84
	internal int <OnInit>b__2_1(UGCFeedBackConfigData a, UGCFeedBackConfigData b) { }
}
