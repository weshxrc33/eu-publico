// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ForceTutorialNavigator : MonoBehaviour // TypeDefIndex: 13646
{

	// Fields
	protected bool m_ShowNavigator; // 0x20
	public GameObject EffectNode; // 0x28
	private Vector3 m_ToPos; // 0x30
	private readonly float OFFSET; // 0x3C
	private List<Transform> m_TrArrows; // 0x40

	// Properties
	protected bool ShowNavigator { get; set; }

	// Methods

	// RVA: 0x64D8510 Offset: 0x64D8510 VA: 0x64D8510
	protected bool get_ShowNavigator() { }

	// RVA: 0x64D8568 Offset: 0x64D8568 VA: 0x64D8568
	protected void set_ShowNavigator(bool value) { }

	// RVA: 0x64D85E4 Offset: 0x64D85E4 VA: 0x64D85E4
	private void OnShowGrenadeLineChanged() { }

	// RVA: 0x64D88B4 Offset: 0x64D88B4 VA: 0x64D88B4
	private void Start() { }

	// RVA: 0x64D8A3C Offset: 0x64D8A3C VA: 0x64D8A3C
	private void OnDestroy() { }

	// RVA: 0x64D8B74 Offset: 0x64D8B74 VA: 0x64D8B74
	private void Update() { }

	// RVA: 0x64D8CA8 Offset: 0x64D8CA8 VA: 0x64D8CA8
	private void DrawLine(Vector3 fromPos, Vector3 toPos) { }

	// RVA: 0x64D86F8 Offset: 0x64D86F8 VA: 0x64D86F8
	private void DestroyTrArrows() { }

	// RVA: 0x64D92CC Offset: 0x64D92CC VA: 0x64D92CC
	private void OnNavigatorChange(UiTutorialNavigatorChangeContext ctx) { }

	// RVA: 0x64D940C Offset: 0x64D940C VA: 0x64D940C
	public void .ctor() { }
}
