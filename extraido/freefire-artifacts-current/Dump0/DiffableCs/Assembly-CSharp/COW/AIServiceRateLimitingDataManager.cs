// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIServiceRateLimitingDataManager : SingletonModule<AIServiceRateLimitingDataManager> // TypeDefIndex: 24675
{

	// Fields
	private CSVAsyncDataMap<uint, AIServiceRateLimitingData> m_Dict; // 0x18
	private Dictionary<int, AIServiceRateLimitingData> m_DictRuleIdToData; // 0x20

	// Methods

	// RVA: 0x44A431C Offset: 0x44A431C VA: 0x44A431C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x44A46B4 Offset: 0x44A46B4 VA: 0x44A46B4 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44A4768 Offset: 0x44A4768 VA: 0x44A4768 Slot: 9
	public override bool NeedResetCleanup() { }

	// RVA: 0x44A47C8 Offset: 0x44A47C8 VA: 0x44A47C8
	public AIServiceRateLimitingData GetAIServiceRateLimitingDataByRuleId(int ruleId) { }

	// RVA: 0x44A488C Offset: 0x44A488C VA: 0x44A488C
	public void .ctor() { }

	// RVA: 0x44A4988 Offset: 0x44A4988 VA: 0x44A4988
	public bool <>iFixBaseProxy_NeedResetCleanup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24674
{

	// Fields
	public static readonly AIServiceRateLimitingDataManager.<>c <>9; // 0x0
	public static Func<AIServiceRateLimitingData, uint> <>9__2_0; // 0x8

	// Methods

	// RVA: 0x44A49E8 Offset: 0x44A49E8 VA: 0x44A49E8
	private static void .cctor() { }

	// RVA: 0x44A4A4C Offset: 0x44A4A4C VA: 0x44A4A4C
	public void .ctor() { }

	// RVA: 0x44A4A54 Offset: 0x44A4A54 VA: 0x44A4A54
	internal uint <OnInit>b__2_0(AIServiceRateLimitingData value) { }
}
