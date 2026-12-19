// Dll : Assembly-CSharp.dll
// Namespace: 
internal class PetsPawn : MonoBehaviour, MPMNEEGFDPD, IPetsPawnAnimPlayer // TypeDefIndex: 272
{

	// Fields
	public float PawnHeight; // 0x20
	public List<PetAnimation> animationList; // 0x28
	[HideInInspector]
	public Transform BipBoneTransform; // 0x30
	private uint skinID; // 0x38
	private Animation m_Animation; // 0x40
	[HideInInspector]
	public ResourceID WalkSFXResId; // 0x48
	public float AnimationBaseSpeed; // 0x4C
	private Dictionary<string, Transform> m_Bones; // 0x50

	// Methods

	// RVA: 0x1FD4FD4 Offset: 0x1FD4FD4 VA: 0x1FD4FD4
	public void Init(uint skinid) { }

	// RVA: 0x1FD50CC Offset: 0x1FD50CC VA: 0x1FD50CC
	public List<PetAnimation> BindAnimation() { }

	// RVA: 0x1FD55A4 Offset: 0x1FD55A4 VA: 0x1FD55A4
	private void SetAnimtionSpeed(string name, float scale) { }

	// RVA: 0x1FD5618 Offset: 0x1FD5618 VA: 0x1FD5618
	public void SetAnimtionEnable(bool enable) { }

	// RVA: 0x1FD5634 Offset: 0x1FD5634 VA: 0x1FD5634 Slot: 6
	public GameObject GameObject() { }

	// RVA: 0x1FD563C Offset: 0x1FD563C VA: 0x1FD563C Slot: 4
	public void OnEnterTransform() { }

	// RVA: 0x1FD5664 Offset: 0x1FD5664 VA: 0x1FD5664 Slot: 5
	public void OnExitTransform() { }

	// RVA: 0x1FD568C Offset: 0x1FD568C VA: 0x1FD568C Slot: 7
	public void SetColliderEnable(bool isEnable, int layerMask) { }

	// RVA: 0x1FD5690 Offset: 0x1FD5690 VA: 0x1FD5690 Slot: 8
	public Transform GetBoneByName(string boneName) { }

	// RVA: 0x1FD5860 Offset: 0x1FD5860 VA: 0x1FD5860 Slot: 9
	public bool IsUseTransformCameraBackOffset() { }

	// RVA: 0x1FD5868 Offset: 0x1FD5868 VA: 0x1FD5868 Slot: 10
	public void SetUseTransformCameraBackOffset(bool isUse) { }

	// RVA: 0x1FD586C Offset: 0x1FD586C VA: 0x1FD586C Slot: 11
	public void PlayAnim(string animName, float speed = 1) { }

	// RVA: 0x1FD5998 Offset: 0x1FD5998 VA: 0x1FD5998 Slot: 12
	public void PlayAnim(JNKPELKGKIG petAction) { }

	// RVA: 0x1FD5AF8 Offset: 0x1FD5AF8 VA: 0x1FD5AF8
	public void SetVisible(bool isVisible) { }

	// RVA: 0x1FD5B2C Offset: 0x1FD5B2C VA: 0x1FD5B2C
	public void .ctor() { }
}
