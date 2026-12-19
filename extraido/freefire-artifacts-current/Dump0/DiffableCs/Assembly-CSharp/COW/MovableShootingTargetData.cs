// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MovableShootingTargetData : MonoBehaviour // TypeDefIndex: 13712
{

	// Fields
	public float MaxHP; // 0x20
	public List<Vector3> MovePointList; // 0x28
	public float DelayToNextPoint; // 0x30
	public float DelayToRevive; // 0x34
	public float ReviveTime; // 0x38
	public float MoveSpeed; // 0x3C
	public string ModelResID; // 0x40
	public Transform ModelContainer; // 0x48
	public Transform HitColliderContainer; // 0x50
	public GameObject WeaponGoodContainer; // 0x58
	public GameObject WeaponNormalContainer; // 0x60
	public GameObject WeaponBadContainer; // 0x68
	public bool CouldSelectedInShootingGame; // 0x70
	public bool NeedAimAssist; // 0x71
	public EPJDIMPLGCN TargetType; // 0x74
	public uint Group; // 0x78

	// Methods

	// RVA: 0x68EAE94 Offset: 0x68EAE94 VA: 0x68EAE94
	public void .ctor() { }
}
