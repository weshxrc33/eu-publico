// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteInEditMode]
[Serializable]
public class TrailManager : MonoBehaviour // TypeDefIndex: 38733
{

	// Fields
	public TrailRenderer_Base[] Trails; // 0x20
	private Dictionary<Material, List<PCTrail>> m_MatToTrailList; // 0x28
	private Dictionary<Material, CombineInstance[]> m_CombineInstances; // 0x30
	private Dictionary<Material, int> m_TrailCountDic; // 0x38
	private Mesh[] combinedMesh; // 0x40

	// Methods

	// RVA: 0x7134B54 Offset: 0x7134B54 VA: 0x7134B54
	private void Start() { }

	// RVA: 0x7134F60 Offset: 0x7134F60 VA: 0x7134F60
	private void LateUpdate() { }

	// RVA: 0x71353C0 Offset: 0x71353C0 VA: 0x71353C0
	private void OnDestroy() { }

	// RVA: 0x7135574 Offset: 0x7135574 VA: 0x7135574
	public void AddTrail(Material mat, PCTrail trail) { }

	// RVA: 0x713542C Offset: 0x713542C VA: 0x713542C
	private void ClearMesh() { }

	// RVA: 0x71352C4 Offset: 0x71352C4 VA: 0x71352C4
	private void DrawMesh(Mesh trailMesh, Material trailMaterial) { }

	// RVA: 0x7135714 Offset: 0x7135714 VA: 0x7135714
	public void .ctor() { }
}
