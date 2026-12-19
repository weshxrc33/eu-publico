// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[Serializable]
public class UGCTutorialAtomicTaskData // TypeDefIndex: 33223
{

	// Fields
	public string atomicTaskId; // 0x10
	public string taskType; // 0x18
	public List<UGCTutorialDialogueData> dialogues; // 0x20
	public List<UGCTutorialGuideData> guides; // 0x28
	public UGCTutorialMaskData mask; // 0x30
	public UGCTutorialRestrictionData restrictions; // 0x38
	public UGCTutorialCameraPoseData cameraPose; // 0x40
	public JsonData param; // 0x48
	private bool m_TypedParamResolved; // 0x50
	private object m_CachedTypedParam; // 0x58
	public string autoCompleteMode; // 0x60
	public UGCTutorialContextRefData outputContext; // 0x68
	public UGCTutorialContextRefData inputContext; // 0x70

	// Methods

	// RVA: 0x58B3C44 Offset: 0x58B3C44 VA: 0x58B3C44
	public object GetTypedParam() { }

	// RVA: 0x58C6B74 Offset: 0x58C6B74 VA: 0x58C6B74
	public UGCTutorialAutoCompleteMode GetAutoCompleteMode() { }

	// RVA: 0x58C6C6C Offset: 0x58C6C6C VA: 0x58C6C6C
	public void .ctor() { }
}
