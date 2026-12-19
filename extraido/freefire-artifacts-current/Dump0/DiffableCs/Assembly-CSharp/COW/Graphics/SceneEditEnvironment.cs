// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class SceneEditEnvironment : MonoSingleton<SceneEditEnvironment> // TypeDefIndex: 32507
{

	// Fields
	public SceneEditEnvironmentPlaneAO PlaneAOMgr; // 0x20
	public SceneEditEnvironmentAOFields AOFieldsMgr; // 0x28

	// Methods

	// RVA: 0x562A690 Offset: 0x562A690 VA: 0x562A690
	private void Awake() { }

	// RVA: 0x562ABE0 Offset: 0x562ABE0 VA: 0x562ABE0
	private void OnDestroy() { }

	// RVA: 0x562AD98 Offset: 0x562AD98 VA: 0x562AD98
	private void Update() { }

	[IDTag(1)]
	// RVA: 0x562AE80 Offset: 0x562AE80 VA: 0x562AE80
	private void OnGameLoadingOver(UiHudSceneeditSceneRefreshContext ctx) { }

	[IDTag(0)]
	// RVA: 0x562AEE8 Offset: 0x562AEE8 VA: 0x562AEE8
	private void OnGameLoadingOver() { }

	// RVA: 0x562AAB4 Offset: 0x562AAB4 VA: 0x562AAB4
	private bool CheckAOFields() { }

	// RVA: 0x562A93C Offset: 0x562A93C VA: 0x562A93C
	private bool CheckPlaneAO() { }

	// RVA: 0x562B608 Offset: 0x562B608 VA: 0x562B608
	public void .ctor() { }
}
