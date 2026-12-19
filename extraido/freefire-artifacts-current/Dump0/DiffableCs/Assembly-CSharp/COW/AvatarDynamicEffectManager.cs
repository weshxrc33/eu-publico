// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarDynamicEffectManager // TypeDefIndex: 11180
{

	// Fields
	private Entity m_OwnerAvatar; // 0x10
	private DynamicBone m_HairDynamicBone; // 0x18
	private DynamicBone m_HairDynamicBone_L; // 0x20
	private DynamicBone m_HairDynamicBone_R; // 0x28
	private DynamicBone m_TailDBL; // 0x30
	private DynamicBone m_TailDBR; // 0x38
	private DynamicBone m_ClownHatDB; // 0x40
	private bool m_IsHairDescending; // 0x48
	private ITransformNode m_ChestL; // 0x50
	private ITransformNode m_TailL; // 0x58
	private ITransformNode m_TailR; // 0x60
	private ITransformNode m_ClownHat; // 0x68
	private ITransformNode m_ChestR; // 0x70
	private ITransformNode m_HairNode; // 0x78
	private ITransformNode m_HairNode_L; // 0x80
	private ITransformNode m_HairNode_R; // 0x88
	private DynamicBone[] m_DynamicBones; // 0x90

	// Properties
	public Entity OwnerAvatar { get; set; }
	protected Transform ChestL { get; }
	protected Transform TailL { get; }
	protected Transform TailR { get; }
	protected Transform ClownHat { get; }
	protected Transform ChestR { get; }
	protected Transform HairTransform { get; }
	protected Transform HairTransform_L { get; }
	protected Transform HairTransform_R { get; }

	// Methods

	// RVA: 0x41BB594 Offset: 0x41BB594 VA: 0x41BB594
	public Entity get_OwnerAvatar() { }

	// RVA: 0x41BB5EC Offset: 0x41BB5EC VA: 0x41BB5EC
	public void set_OwnerAvatar(Entity value) { }

	// RVA: 0x41BB654 Offset: 0x41BB654 VA: 0x41BB654
	protected Transform get_ChestL() { }

	// RVA: 0x41BB930 Offset: 0x41BB930 VA: 0x41BB930
	protected Transform get_TailL() { }

	// RVA: 0x41BBC0C Offset: 0x41BBC0C VA: 0x41BBC0C
	protected Transform get_TailR() { }

	// RVA: 0x41BBEE8 Offset: 0x41BBEE8 VA: 0x41BBEE8
	protected Transform get_ClownHat() { }

	// RVA: 0x41BC1C4 Offset: 0x41BC1C4 VA: 0x41BC1C4
	protected Transform get_ChestR() { }

	// RVA: 0x41BC4A0 Offset: 0x41BC4A0 VA: 0x41BC4A0
	protected Transform get_HairTransform() { }

	// RVA: 0x41BC77C Offset: 0x41BC77C VA: 0x41BC77C
	protected Transform get_HairTransform_L() { }

	// RVA: 0x41BCA58 Offset: 0x41BCA58 VA: 0x41BCA58
	protected Transform get_HairTransform_R() { }

	// RVA: 0x41BCD34 Offset: 0x41BCD34 VA: 0x41BCD34
	private void SetUpChestDynamicBone(DynamicBone dBone) { }

	// RVA: 0x41BCE78 Offset: 0x41BCE78 VA: 0x41BCE78
	public void SetUpHairDBStatus(bool isDescending) { }

	// RVA: 0x41BD088 Offset: 0x41BD088 VA: 0x41BD088
	public void AddDynamicChest() { }

	// RVA: 0x41BD2F0 Offset: 0x41BD2F0 VA: 0x41BD2F0
	public void OnPlayerGetOnFastMovePlatform() { }

	// RVA: 0x41BD404 Offset: 0x41BD404 VA: 0x41BD404
	public void OnPlayerGetOffFastMovePlatform() { }

	// RVA: 0x41BD514 Offset: 0x41BD514 VA: 0x41BD514
	public void SetupDynamicBoneForIngameMode() { }

	// RVA: 0x41BDBDC Offset: 0x41BDBDC VA: 0x41BDBDC
	public void .ctor() { }
}
