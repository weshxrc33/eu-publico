// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCSimulateAvatarEntity : Entity // TypeDefIndex: 33096
{

	// Fields
	private AvatarPropManager m_AvatarPropManager; // 0x68
	protected ResourceID m_GunResId; // 0x70
	protected ResourceID m_GunDefaultResId; // 0x74
	private ResourceID m_GunParticleId; // 0x78
	private ResourceID m_GunFireEffectId; // 0x7C
	private ResourceID m_MeleeRunEffectId; // 0x80
	protected ResourceID m_GunResIdSecond; // 0x84
	protected LEIDHOPHNBO m_CollectionResData; // 0x88
	private ResourceID m_GunFireSoundId; // 0x90
	private bool m_DualWield; // 0x94
	private bool m_FistUseForeArm; // 0x95
	private bool m_FistRightZScaleInverse; // 0x96
	private bool m_DoubleWeapon; // 0x97
	protected Transform m_entityTransform; // 0x98

	// Properties
	public uint WeaponSkinOnHand { get; }

	// Methods

	// RVA: 0x582A8EC Offset: 0x582A8EC VA: 0x582A8EC
	public uint get_WeaponSkinOnHand() { }

	// RVA: 0x582A964 Offset: 0x582A964 VA: 0x582A964
	public void InitSimulateAvatar(GameObject entityObject) { }

	// RVA: 0x582AA60 Offset: 0x582AA60 VA: 0x582AA60
	public void LoadFFWeapon(uint weaponSkinID, uint avatarID) { }

	// RVA: 0x582B0C0 Offset: 0x582B0C0 VA: 0x582B0C0
	public static bool CreateWeaponObject(uint weaponSkinID, out GameObject outWeaponObj, out GameObject outEffObj) { }

	// RVA: 0x582B048 Offset: 0x582B048 VA: 0x582B048
	public void ShowWeapon(bool show = true) { }

	[IDTag(1)]
	// RVA: 0x582AF14 Offset: 0x582AF14 VA: 0x582AF14
	public void loadFFWeapon(LEIDHOPHNBO data, ResourceID defaultid, bool rebind = true, bool dualWeild = false) { }

	[IDTag(0)]
	// RVA: 0x582B348 Offset: 0x582B348 VA: 0x582B348
	private void loadFFWeapon(LEIDHOPHNBO data, ResourceID weaponresid, ResourceID weaponpaticleid, ResourceID weaponfireeffectid, ResourceID weaponfiresoundid, ResourceID weapondefaultid, ResourceID weaponMeleeRunEffectId, bool rebind = true, bool dualWeild = false) { }

	// RVA: 0x582B894 Offset: 0x582B894 VA: 0x582B894
	public void .ctor() { }
}
