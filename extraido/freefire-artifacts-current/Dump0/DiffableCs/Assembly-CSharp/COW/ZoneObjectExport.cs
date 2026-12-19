// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ZoneObjectExport : MonoBehaviour // TypeDefIndex: 14268
{

	// Fields
	[Tooltip("CS zone id this object belongs to")]
	public int ZoneID; // 0x20
	[Tooltip("Client resource id of the visual model")]
	public string ModelResName; // 0x28
	[Tooltip("Client resource id of the collider prefab")]
	public string ColliderResName; // 0x30
	[Tooltip("Collider name exported by ExportPrefabCollider, used by GS to build its physx collider")]
	public string GSColliderName; // 0x38
	[Tooltip("Load unconditionally at match start when the game mode is not CS")]
	public bool LoadInNonCSMode; // 0x40

	// Methods

	// RVA: 0x77E260C Offset: 0x77E260C VA: 0x77E260C
	public void .ctor() { }
}
