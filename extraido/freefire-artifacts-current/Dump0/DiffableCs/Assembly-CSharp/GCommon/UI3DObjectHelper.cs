// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UI3DObjectHelper : MonoBehaviour // TypeDefIndex: 39311
{

	// Fields
	public Transform[] RegistedObjects; // 0x20
	private Dictionary<string, Transform> m_RegistedObjectDict; // 0x28
	private bool m_HideForGroupAnim; // 0x30
	private ulong m_GroupBgAccountId; // 0x38

	// Properties
	public Dictionary<string, Transform> RegistedObjectDict { get; }

	// Methods

	// RVA: 0x72C2AD0 Offset: 0x72C2AD0 VA: 0x72C2AD0
	public Dictionary<string, Transform> get_RegistedObjectDict() { }

	// RVA: 0x72C2CA8 Offset: 0x72C2CA8 VA: 0x72C2CA8
	private void Awake() { }

	// RVA: 0x72C2DB0 Offset: 0x72C2DB0 VA: 0x72C2DB0
	private void OnDestroy() { }

	// RVA: 0x72C2EB0 Offset: 0x72C2EB0 VA: 0x72C2EB0
	private void OnLobbyVisibleChanged(UiHdLobbyVisibleChangedContext ctx) { }

	// RVA: 0x72C2B5C Offset: 0x72C2B5C VA: 0x72C2B5C
	private void RefreshRegistedObjectDict() { }

	// RVA: 0x72C3074 Offset: 0x72C3074 VA: 0x72C3074
	public Transform GetRegistedObjectWithName(string name) { }

	// RVA: 0x72C3154 Offset: 0x72C3154 VA: 0x72C3154
	public void .ctor() { }
}
