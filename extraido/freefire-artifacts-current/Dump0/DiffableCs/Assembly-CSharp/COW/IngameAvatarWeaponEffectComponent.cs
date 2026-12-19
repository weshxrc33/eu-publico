// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameAvatarWeaponEffectComponent : MonoBehaviour // TypeDefIndex: 13555
{

	// Fields
	private Player m_Player; // 0x20
	private IUmaAvatar m_Avatar; // 0x28
	private EntityVisualEffectManager m_VisualEffectManager; // 0x30
	private uint m_CurrentWeaponSwitchEffectUniqueID; // 0x38
	private GameObject m_CurrentWeaponSwitchEffectInstance; // 0x40
	private List<BoneNameRef> m_BoneNameRefObjs; // 0x48
	public bool CastShadow; // 0x50

	// Methods

	// RVA: 0x606260C Offset: 0x606260C VA: 0x606260C
	private void Awake() { }

	// RVA: 0x6062770 Offset: 0x6062770 VA: 0x6062770
	private void Start() { }

	// RVA: 0x6062804 Offset: 0x6062804 VA: 0x6062804
	private void OnDestroy() { }

	// RVA: 0x60628F8 Offset: 0x60628F8 VA: 0x60628F8
	public uint PlayWeaponSwitchEffect(ResourceID weaponSwitchResID, Transform attachBone, int syncAnimationLayer = 0, float speedFactor = 1) { }

	// RVA: 0x606285C Offset: 0x606285C VA: 0x606285C
	public void ClearCurrentWeaponSwitchEffect() { }

	// RVA: 0x6063050 Offset: 0x6063050 VA: 0x6063050
	public void OnPlayerVisibleChanged(bool visible) { }

	[IDTag(1)]
	// RVA: 0x60630C0 Offset: 0x60630C0 VA: 0x60630C0
	public void OnWeaponSwitchEffectLoaded(uint uniqueID, ResourceID vfxResID, GameObject instance) { }

	[IDTag(0)]
	// RVA: 0x606319C Offset: 0x606319C VA: 0x606319C
	private void OnWeaponSwitchEffectLoaded(uint uniqueID, ResourceID vfxResID, GameObject instance, int syncAnimationLayer, float speedFactor = 1) { }

	// RVA: 0x606362C Offset: 0x606362C VA: 0x606362C
	private void ProcessCastShadow(GameObject effectInstance) { }

	// RVA: 0x6063738 Offset: 0x6063738 VA: 0x6063738
	private void ProcessBoneNameRefs(GameObject effectInstance) { }

	// RVA: 0x6063A6C Offset: 0x6063A6C VA: 0x6063A6C
	private void ProcessSingleBoneNameRef(BoneNameRef boneRef) { }

	// RVA: 0x6064270 Offset: 0x6064270 VA: 0x6064270
	private void RecordOriginalTransform(BoneNameRef boneRef) { }

	// RVA: 0x6062C34 Offset: 0x6062C34 VA: 0x6062C34
	private void RestoreBoneNameRefsBeforeRecycle() { }

	// RVA: 0x60643B4 Offset: 0x60643B4 VA: 0x60643B4
	private bool ScaleInLocalSpace(GameObject go) { }

	// RVA: 0x6064540 Offset: 0x6064540 VA: 0x6064540
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 13554
{

	// Fields
	public IngameAvatarWeaponEffectComponent <>4__this; // 0x10
	public int syncAnimationLayer; // 0x18
	public float speedFactor; // 0x1C

	// Methods

	// RVA: 0x6062C2C Offset: 0x6062C2C VA: 0x6062C2C
	public void .ctor() { }

	// RVA: 0x6064550 Offset: 0x6064550 VA: 0x6064550
	internal void <PlayWeaponSwitchEffect>b__0(uint uniqueID, ResourceID vfxResID, GameObject instance) { }
}
