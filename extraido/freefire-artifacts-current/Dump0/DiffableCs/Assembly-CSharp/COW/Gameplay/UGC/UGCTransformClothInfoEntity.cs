// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCTransformClothInfoEntity // TypeDefIndex: 33095
{

	// Fields
	private UGCTransformClothInfoRepItem m_ugcTransformClothInfoEntity; // 0x10
	private Dictionary<int, int> m_ugcUserSetClothType2ClothIDMap; // 0x18
	private int m_userSetBagSkinID; // 0x20
	private int m_userSetCurWeaponSkinID; // 0x24
	private UGCSkeletonAvatarSystem m_avatar; // 0x28

	// Methods

	// RVA: 0x5829B4C Offset: 0x5829B4C VA: 0x5829B4C
	public void ChangeAvatar(UGCSkeletonAvatarSystem avatar) { }

	// RVA: 0x5829DF8 Offset: 0x5829DF8 VA: 0x5829DF8
	public void OnTransformClothInfoChanged(string clothInfoEntityID) { }

	// RVA: 0x582A174 Offset: 0x582A174 VA: 0x582A174
	private void OnTransformClothBagSkinIDChangeEvent(int newValue) { }

	// RVA: 0x582A2EC Offset: 0x582A2EC VA: 0x582A2EC
	private void OnTransformClothCurWeaponSkinIDChangeEvent(int newValue) { }

	// RVA: 0x582A3C4 Offset: 0x582A3C4 VA: 0x582A3C4
	private void OnTransformClothSetIDChangeEvent(int newValue) { }

	// RVA: 0x582A5C0 Offset: 0x582A5C0 VA: 0x582A5C0
	private void OnTransformClothHairIDChangeEvent(int newValue) { }

	// RVA: 0x582A630 Offset: 0x582A630 VA: 0x582A630
	private void OnTransformClothHeadAdditiveIDChangeEvent(int newValue) { }

	// RVA: 0x582A6A0 Offset: 0x582A6A0 VA: 0x582A6A0
	private void OnTransformClothChestIDChangeEvent(int newValue) { }

	// RVA: 0x582A710 Offset: 0x582A710 VA: 0x582A710
	private void OnTransformClothFeetIDChangeEvent(int newValue) { }

	// RVA: 0x582A780 Offset: 0x582A780 VA: 0x582A780
	private void OnTransformClothLegsIDChangeEvent(int newValue) { }

	// RVA: 0x582A7F0 Offset: 0x582A7F0 VA: 0x582A7F0
	private void OnTransformClothFaceIDChangeEvent(int newValue) { }

	// RVA: 0x582A434 Offset: 0x582A434 VA: 0x582A434
	private void OnTransformClothChangeEvent(int newValue, UIModelAvatarBase.EWardrobeType type) { }

	// RVA: 0x582A860 Offset: 0x582A860 VA: 0x582A860
	public void .ctor() { }
}
