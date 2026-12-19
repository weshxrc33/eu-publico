// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIFAQDataManager : SingletonModule<AIFAQDataManager> // TypeDefIndex: 24671
{

	// Fields
	private CSVAsyncDataMap<uint, AIFAQData> m_Dict; // 0x18

	// Methods

	// RVA: 0x44A3488 Offset: 0x44A3488 VA: 0x44A3488 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A3674 Offset: 0x44A3674 VA: 0x44A3674 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A3704 Offset: 0x44A3704 VA: 0x44A3704
	public AIFAQData GetAIFAQDataBySceneId(uint id) { }

	// RVA: 0x44A37C0 Offset: 0x44A37C0 VA: 0x44A37C0 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44A3820 Offset: 0x44A3820 VA: 0x44A3820
	public void .ctor() { }

	// RVA: 0x44A38C8 Offset: 0x44A38C8 VA: 0x44A38C8
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24670
{

	// Fields
	public static readonly AIFAQDataManager.<>c <>9; // 0x0
	public static Func<AIFAQData, uint> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x44A3928 Offset: 0x44A3928 VA: 0x44A3928
	private static void .cctor() { }

	// RVA: 0x44A398C Offset: 0x44A398C VA: 0x44A398C
	public void .ctor() { }

	// RVA: 0x44A3994 Offset: 0x44A3994 VA: 0x44A3994
	internal uint <OnInit>b__1_0(AIFAQData value) { }
}
