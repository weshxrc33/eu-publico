// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class GameAssistantIntroductionData_PlayerMatchData : GameAssistantIntroductionData // TypeDefIndex: 32706
{

	// Fields
	private FLAFMCPODKP valueCompareData; // 0x18
	private uint m_IsTriggered; // 0x20
	private Dictionary<Vector2Int, bool> m_DicValueAndCompareTypeToIsTrigger; // 0x28

	// Methods

	// RVA: 0x56DD9FC Offset: 0x56DD9FC VA: 0x56DD9FC
	public void .ctor(uint eventType) { }

	// RVA: 0x56DDAD0 Offset: 0x56DDAD0 VA: 0x56DDAD0 Slot: 4
	public override void SetConfigData(int[] conditions, int[] subConditions) { }

	// RVA: 0x56DDC30 Offset: 0x56DDC30 VA: 0x56DDC30 Slot: 5
	public override bool HasTriggered(int condition) { }

	// RVA: 0x56DDE18 Offset: 0x56DDE18 VA: 0x56DDE18 Slot: 6
	public override bool MeetConditions(int condition) { }

	// RVA: 0x56DDE80 Offset: 0x56DDE80 VA: 0x56DDE80 Slot: 7
	public override void UpdateCacheData(int condition) { }

	// RVA: 0x56DE26C Offset: 0x56DE26C VA: 0x56DE26C Slot: 8
	public override bool CheckIsTriggerInThisMatch(int[] conditions, int[] subConditions) { }
}
