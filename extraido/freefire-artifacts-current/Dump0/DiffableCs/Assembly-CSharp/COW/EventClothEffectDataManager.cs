// Dll : Assembly-CSharp.dll
// Namespace: COW
public class EventClothEffectDataManager : SingletonModule<EventClothEffectDataManager> // TypeDefIndex: 24856
{

	// Fields
	private Dictionary<uint, EventClothEffectsData> m_DictStateIdToData; // 0x18
	private Dictionary<uint, LinkedList<EventClothEffectsData>> m_DictClothesIdToData; // 0x20
	private Dictionary<uint, EventTriggerData> m_DictEventEffectTrigger; // 0x28
	private Dictionary<uint, List<uint>> m_StateIdListDict; // 0x30
	private uint[] m_TransformKillTriggerIds; // 0x38

	// Methods

	// RVA: 0x4531FF8 Offset: 0x4531FF8 VA: 0x4531FF8 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4532058 Offset: 0x4532058 VA: 0x4532058
	public void LoadCSVData() { }

	// RVA: 0x4532A08 Offset: 0x4532A08 VA: 0x4532A08
	public bool CheckClothHasEvent(uint id) { }

	// RVA: 0x4532AA8 Offset: 0x4532AA8 VA: 0x4532AA8 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4532BA4 Offset: 0x4532BA4 VA: 0x4532BA4
	public bool IsClientClothEffects(EventClothEffectDataManager.EBehaviorClientType behaviorType, uint stateId) { }

	// RVA: 0x4532C8C Offset: 0x4532C8C VA: 0x4532C8C
	public void GetEventClothEffectsDataByClothes(uint clothesId, List<EventClothEffectsData> list, bool partialClone = false) { }

	// RVA: 0x4532FFC Offset: 0x4532FFC VA: 0x4532FFC
	public LinkedList<EventClothEffectsData> GetEventClothEffectsDataListById(uint clothId) { }

	// RVA: 0x45330B8 Offset: 0x45330B8 VA: 0x45330B8
	public bool IsTransformKillTrigger(uint effectsTriggerId) { }

	// RVA: 0x4533160 Offset: 0x4533160 VA: 0x4533160
	public bool HasTransformKillTrigger(uint clothId) { }

	// RVA: 0x4533388 Offset: 0x4533388 VA: 0x4533388
	public List<EventClothEffectsData> removeDuplicationEffectsTriggerID(List<EventClothEffectsData> list) { }

	// RVA: 0x4533690 Offset: 0x4533690 VA: 0x4533690
	public EventTriggerData FindEventTriggerDataById(uint eventId) { }

	// RVA: 0x453374C Offset: 0x453374C VA: 0x453374C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBehaviorClientType // TypeDefIndex: 24854
{

	// Fields
	public int value__; // 0x0
	public const EventClothEffectDataManager.EBehaviorClientType None = 0;
	public const EventClothEffectDataManager.EBehaviorClientType SafeZone = 9;
	public const EventClothEffectDataManager.EBehaviorClientType KillShowOnTarget = 18;
	public const EventClothEffectDataManager.EBehaviorClientType KnockDownShowOnTarget = 19;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 24855
{

	// Fields
	public List<EventClothEffectsData> list; // 0x10
	public int i; // 0x18
	public Predicate<EventClothEffectsData> <>9__0; // 0x20

	// Methods

	// RVA: 0x4533688 Offset: 0x4533688 VA: 0x4533688
	public void .ctor() { }

	// RVA: 0x453393C Offset: 0x453393C VA: 0x453393C
	internal bool <removeDuplicationEffectsTriggerID>b__0(EventClothEffectsData o) { }
}
