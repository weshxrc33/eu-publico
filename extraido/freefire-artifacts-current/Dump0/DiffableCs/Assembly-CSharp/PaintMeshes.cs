// Dll : Assembly-CSharp.dll
// Namespace: 
public class PaintMeshes : MonoBehaviour // TypeDefIndex: 812
{

	// Fields
	public float radius; // 0x20
	public float offset; // 0x24
	public float density; // 0x28
	public float slopeInfluence; // 0x2C
	public float randomRotation; // 0x30
	public bool slopeCorrection; // 0x34
	public Vector2 randomScaleRange; // 0x38
	private float nextFeasibleStrokeTime; // 0x40
	[SerializeField]
	public List<GameObject> meshes; // 0x48
	protected List<Transform> paintedMeshes; // 0x50
	protected List<Transform> paintedMeshesInsideBrushArea; // 0x58

	// Properties
	public int meshCount { get; }
	public virtual bool HasMesh { get; }

	// Methods

	// RVA: 0x6FBADF8 Offset: 0x6FBADF8 VA: 0x6FBADF8
	public int get_meshCount() { }

	// RVA: 0x6FBAED0 Offset: 0x6FBAED0 VA: 0x6FBAED0 Slot: 4
	public virtual bool get_HasMesh() { }

	// RVA: 0x6FBAC0C Offset: 0x6FBAC0C VA: 0x6FBAC0C
	public void .ctor() { }
}
