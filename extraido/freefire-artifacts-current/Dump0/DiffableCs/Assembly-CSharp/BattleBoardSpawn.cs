// Dll : Assembly-CSharp.dll
// Namespace: 
public class BattleBoardSpawn : MonoBehaviour // TypeDefIndex: 298
{

	// Fields
	[Header("Team Index")]
	public int TeamIndex; // 0x20
	[Header("Spawn Point Settings")]
	public Transform SpawnPoint; // 0x28
	[Header("Gizmos Display Settings")]
	public Vector3 cubeSize; // 0x30
	[Tooltip("Gizmos display color")]
	public Color gizmoColor; // 0x3C
	[Tooltip("BoardScaler")]
	public float BoardScale; // 0x4C
	public GameObject board; // 0x50

	// Methods

	// RVA: 0x1FDAA14 Offset: 0x1FDAA14 VA: 0x1FDAA14
	public void .ctor() { }
}
