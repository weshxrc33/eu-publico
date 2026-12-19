// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public abstract class GameAssistantIntroductionData // TypeDefIndex: 32705
{

	// Fields
	public uint m_EventType; // 0x10

	// Methods

	// RVA: 0x56DD9D0 Offset: 0x56DD9D0 VA: 0x56DD9D0
	public void .ctor(uint eventType) { }

	//  Slot: 4
	public abstract void SetConfigData(int[] conditions, int[] subConditions);

	//  Slot: 5
	public abstract bool HasTriggered(int condition);

	//  Slot: 6
	public abstract bool MeetConditions(int condition);

	//  Slot: 7
	public abstract void UpdateCacheData(int condition);

	//  Slot: 8
	public abstract bool CheckIsTriggerInThisMatch(int[] conditions, int[] subConditions);
}
