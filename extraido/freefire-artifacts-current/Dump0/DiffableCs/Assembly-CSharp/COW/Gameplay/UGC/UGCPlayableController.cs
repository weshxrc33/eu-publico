// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCPlayableController : MonoBehaviour // TypeDefIndex: 33005
{

	// Fields
	private GameObject m_Target; // 0x20
	private string m_UGCEntityID; // 0x28
	private UGCResPlayableController m_ResData; // 0x30
	private string m_ResID; // 0x38
	private bool m_IsDisposed; // 0x40
	private UGCLogicEntity m_Entity; // 0x48
	private List<string> m_Playables; // 0x50
	private Dictionary<string, List<string>> m_PendingPaths; // 0x58

	// Methods

	// RVA: 0x57F3F08 Offset: 0x57F3F08 VA: 0x57F3F08
	public static UGCPlayableController Create(GameObject go, string entityID) { }

	// RVA: 0x57F408C Offset: 0x57F408C VA: 0x57F408C
	private void Init() { }

	// RVA: 0x57F41A0 Offset: 0x57F41A0 VA: 0x57F41A0
	public void LoadResource(string resUUID) { }

	// RVA: 0x57F48A8 Offset: 0x57F48A8 VA: 0x57F48A8
	private void RefreshPlayableController() { }

	// RVA: 0x57F43B0 Offset: 0x57F43B0 VA: 0x57F43B0
	private void ClearPlayables() { }

	// RVA: 0x57F56A4 Offset: 0x57F56A4 VA: 0x57F56A4
	public void Dispose() { }

	// RVA: 0x57F482C Offset: 0x57F482C VA: 0x57F482C
	private void ReleaseResource() { }

	// RVA: 0x57F5798 Offset: 0x57F5798 VA: 0x57F5798
	private void OnPathEntityCreataed(GameObject obj) { }

	// RVA: 0x57F5AC0 Offset: 0x57F5AC0 VA: 0x57F5AC0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 33004
{

	// Fields
	public UGCPlayableController <>4__this; // 0x10
	public string resUUID; // 0x18

	// Methods

	// RVA: 0x57F43A8 Offset: 0x57F43A8 VA: 0x57F43A8
	public void .ctor() { }

	// RVA: 0x57F5BD4 Offset: 0x57F5BD4 VA: 0x57F5BD4
	internal void <LoadResource>b__0(bool succ, UGCResPlayableController resObj) { }
}
