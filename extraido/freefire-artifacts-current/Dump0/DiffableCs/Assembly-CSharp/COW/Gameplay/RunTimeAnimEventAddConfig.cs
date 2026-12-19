// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class RunTimeAnimEventAddConfig : MonoBehaviour // TypeDefIndex: 32704
{

	// Fields
	public bool m_IsPlayFootSoundByEvent; // 0x20
	public List<ClipEvents> m_ListClipEvents; // 0x28
	private Dictionary<string, bool> m_AddedClipNameMap; // 0x30

	// Methods

	// RVA: 0x56DCE0C Offset: 0x56DCE0C VA: 0x56DCE0C
	public Dictionary<uint, bool> InitConfigEvents(Dictionary<uint, bool> addedConfigs, uint configUID) { }

	// RVA: 0x56DCF30 Offset: 0x56DCF30 VA: 0x56DCF30
	public void AddEventsToClip() { }

	// RVA: 0x56DD650 Offset: 0x56DD650 VA: 0x56DD650
	private string GetFunctionNameByType(AnimEventType type, string functionName) { }

	// RVA: 0x56DD780 Offset: 0x56DD780 VA: 0x56DD780
	private uint GetResourceIDFromString(string strResID) { }

	// RVA: 0x56DD944 Offset: 0x56DD944 VA: 0x56DD944
	public void .ctor() { }
}
