// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SparkPetAvatarInfoComponent : MonoBehaviour // TypeDefIndex: 15925
{

	// Fields
	[Header("Animation")]
	public Animator animator; // 0x20
	[Header("SparkPetInput")]
	public UISparkPetInputHandler avatarInput; // 0x28
	[Header("BoxCollider")]
	public BoxCollider boxCollider; // 0x30
	[Header("NeedHideMaterial")]
	public GameObject[] hideMaterialByDressUp; // 0x38
	[Header("Effects to hide when dormant or dead")]
	public GameObject[] stateEffects; // 0x40
	[Header("ReplacementMaterial Death")]
	public Material replacementMaterialDeath; // 0x48
	[Header("ReplacementMaterial Active/Dormant")]
	public Material replacementMaterial; // 0x50
	[Header("VFX Prefab Ref")]
	public GameObject vfxPrefabRef; // 0x58
	[Header("Be Replaced Renders")]
	public SkinnedMeshRenderer targetRenderers; // 0x60
	[Header("Be Replaced Material Index")]
	public int materialIndex; // 0x68
	private Material m_OriginalMaterial; // 0x70
	private Material m_InstancedReplacementMaterial; // 0x78
	private Material m_InstancedReplacementMaterialDeath; // 0x80

	// Methods

	// RVA: 0x1B49514 Offset: 0x1B49514 VA: 0x1B49514
	public void EnsureReplacementMaterialInstances() { }

	// RVA: 0x1B49728 Offset: 0x1B49728 VA: 0x1B49728
	public void ReleaseReplacementMaterialInstances() { }

	// RVA: 0x1B498A8 Offset: 0x1B498A8 VA: 0x1B498A8
	public void ReplaceMaterial(EFriend.SparkState sparkState) { }

	// RVA: 0x1B49D60 Offset: 0x1B49D60 VA: 0x1B49D60
	public void ClearOriginalMaterial() { }

	// RVA: 0x1B49C18 Offset: 0x1B49C18 VA: 0x1B49C18
	public void UpdateStateEffects(EFriend.SparkState sparkState) { }

	// RVA: 0x1B49DC8 Offset: 0x1B49DC8 VA: 0x1B49DC8
	public void UpdateBoxCollider(uint stage, EFriend.SparkState sparkState, SparkPetDisplaySettings displaySettings) { }

	// RVA: 0x1B49F50 Offset: 0x1B49F50 VA: 0x1B49F50
	public void .ctor() { }
}
