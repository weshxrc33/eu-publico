// Dll : Assembly-CSharp.dll
// Namespace: DecalAtlas
public class DecalGroup : MonoBehaviour // TypeDefIndex: 958
{

	// Fields
	[SerializeField]
	protected DecalManager DecalManager; // 0x20
	[HideInInspector]
	public Texture2D MainTexAtlas; // 0x28
	[HideInInspector]
	public List<Vector4> RectList; // 0x30
	[HideInInspector]
	[SerializeField]
	public int Granularities; // 0x38
	[SerializeField]
	[HideInInspector]
	public GranularityGrids PersistGridData; // 0x40
	[SerializeField]
	[HideInInspector]
	protected Vector2[] PersistDecalPositions; // 0x48
	protected MeshRenderer _MeshRenderer; // 0x50
	protected MeshFilter _MeshFilter; // 0x58
	protected Mesh m_mesh; // 0x60
	public Material m_mat; // 0x68
	protected int m_layerMask; // 0x70
	protected MaterialPropertyBlock m_matBlock; // 0x78
	[SerializeField]
	public float m_visiblePercent; // 0x80
	protected bool m_partVisible; // 0x84

	// Methods

	// RVA: 0x16BFC8C Offset: 0x16BFC8C VA: 0x16BFC8C Slot: 4
	protected virtual void Start() { }

	// RVA: 0x16BFDA8 Offset: 0x16BFDA8 VA: 0x16BFDA8 Slot: 5
	protected virtual void UpdateDecalMesh(int swapDataIndex) { }

	// RVA: 0x16BFDE8 Offset: 0x16BFDE8 VA: 0x16BFDE8 Slot: 6
	public virtual void DrawDecalMesh() { }

	// RVA: 0x16BFE28 Offset: 0x16BFE28 VA: 0x16BFE28
	public void UpdateDecals() { }

	// RVA: 0x16C0074 Offset: 0x16C0074 VA: 0x16C0074
	private bool _UpdateGridCellVisibilityCheckEach(int swapDataIndex, ref GranularityDatum granularityDatum, ref GridForGranularity granularityGrid) { }

	// RVA: 0x16BFFB0 Offset: 0x16BFFB0 VA: 0x16BFFB0
	private bool _UpdateGridCellVisibility(int swapDataIndex, ref GranularityDatum granularityDatum, ref GridForGranularity granularityGrid) { }

	// RVA: 0x16C08C4 Offset: 0x16C08C4 VA: 0x16C08C4
	public void .ctor() { }
}
