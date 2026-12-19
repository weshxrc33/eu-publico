// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class GameAssistantIntroductionData_DoubleCondition : GameAssistantIntroductionData // TypeDefIndex: 32708
{

	// Fields
	private HashSet<int> m_TriggeredConditionSet; // 0x18
	private HashSet<int> m_NeedTriggerConditionSet; // 0x20

	// Methods

	// RVA: 0x56DE69C Offset: 0x56DE69C VA: 0x56DE69C
	public void .ctor(uint eventType) { }

	// RVA: 0x56DE75C Offset: 0x56DE75C VA: 0x56DE75C Slot: 4
	public override void SetConfigData(int[] conditions, int[] subConditions) { }

	// RVA: 0x56DE8E0 Offset: 0x56DE8E0 VA: 0x56DE8E0 Slot: 5
	public override bool HasTriggered(int condition) { }

	// RVA: 0x56DE990 Offset: 0x56DE990 VA: 0x56DE990 Slot: 6
	public override bool MeetConditions(int condition) { }

	// RVA: 0x56DEA38 Offset: 0x56DEA38 VA: 0x56DEA38 Slot: 7
	public override void UpdateCacheData(int condition) { }

	// RVA: 0x56DEAE0 Offset: 0x56DEAE0 VA: 0x56DEAE0 Slot: 8
	public override bool CheckIsTriggerInThisMatch(int[] conditions, int[] subConditions) { }
}
