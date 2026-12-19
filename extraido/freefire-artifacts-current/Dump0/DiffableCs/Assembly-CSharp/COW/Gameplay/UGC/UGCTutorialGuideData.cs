// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[Serializable]
public class UGCTutorialGuideData // TypeDefIndex: 33218
{

	// Fields
	public string guideType; // 0x10
	public string guideId; // 0x18
	public List<UGCTutorialDialogueData> dialogues; // 0x20
	public JsonData param; // 0x28
	private bool m_TypedParamResolved; // 0x30
	private object m_CachedTypedParam; // 0x38

	// Methods

	// RVA: 0x58BA7D8 Offset: 0x58BA7D8 VA: 0x58BA7D8
	public object GetTypedParam() { }

	// RVA: 0x58C45AC Offset: 0x58C45AC VA: 0x58C45AC
	public bool GetBoolParam(string fieldValue, bool defaultValue) { }

	// RVA: 0x58BB778 Offset: 0x58BB778 VA: 0x58BB778
	public float GetFloatParam(string fieldValue, float defaultValue) { }

	// RVA: 0x58C6430 Offset: 0x58C6430 VA: 0x58C6430
	public void .ctor() { }
}
