// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarPropManager // TypeDefIndex: 11196
{

	// Fields
	private GameObject m_PropGORight; // 0x10
	private GameObject m_PropGOLeft; // 0x18
	private GameObject m_PropGORoot; // 0x20
	private GameObject m_PropGOHead; // 0x28
	private GameObject m_PropSkyBoard; // 0x30
	private GameObject m_PropWeapon; // 0x38
	private ResourceID m_CurrentPropWeapon; // 0x40
	private GameObject m_PropFireEffect; // 0x48
	private GameObject m_PropSecondaryWeapon; // 0x50
	private ResourceID m_CurrentSecondaryPropWeapon; // 0x58
	private GameObject m_PropSecondaryFireEffect; // 0x60
	private GameObject m_PropMeleeRunEffect; // 0x68
	private GameObject m_PropSecondaryMeleeRunEffect; // 0x70
	private ResourceID m_CurrentPropIDRight; // 0x78
	private ResourceID m_CurrentPropIDLeft; // 0x7C
	private ResourceID m_CurrentPropIDRoot; // 0x80
	private ResourceID m_CurrentPropIDHead; // 0x84
	private ITransformNode m_ParentRight; // 0x88
	private ITransformNode m_ParentRightForeArm; // 0x90
	private ITransformNode m_ParentLeft; // 0x98
	private ITransformNode m_ParentLeftForeArm; // 0xA0
	private ITransformNode m_ParentRoot; // 0xA8
	private ITransformNode m_ParentHead; // 0xB0
	private Animator m_PropAnimator; // 0xB8
	private PropAnimComponent m_LeftPropAnim; // 0xC0
	private Entity m_OwnerEntity; // 0xC8
	private bool hasweapon; // 0xD0
	private bool isLocalPlayer; // 0xD1
	private UIMaleAvatar m_Avatar; // 0xD8
	private bool m_ShowState; // 0xE0

	// Methods

	// RVA: 0x42D31FC Offset: 0x42D31FC VA: 0x42D31FC
	public void .ctor(Entity ownerEntity, bool isLocal) { }

	// RVA: 0x42D3380 Offset: 0x42D3380 VA: 0x42D3380
	public void ClearShowingWeapon() { }

	// RVA: 0x42D3708 Offset: 0x42D3708 VA: 0x42D3708
	public bool IsDualWeild() { }

	// RVA: 0x42D37AC Offset: 0x42D37AC VA: 0x42D37AC
	public void RecycleCurrentProp() { }

	// RVA: 0x42D3AB0 Offset: 0x42D3AB0 VA: 0x42D3AB0
	public void Clear() { }

	// RVA: 0x42D3F00 Offset: 0x42D3F00 VA: 0x42D3F00
	public void SetPropItemVisibiltiy(bool visible) { }

	// RVA: 0x42D410C Offset: 0x42D410C VA: 0x42D410C
	public void SetPropCastShadow() { }

	// RVA: 0x42D43F8 Offset: 0x42D43F8 VA: 0x42D43F8
	private void ProcessCastShadow(GameObject go, ShadowCastingMode shadowCastingMode) { }

	// RVA: 0x42D4694 Offset: 0x42D4694 VA: 0x42D4694
	public void UpdatePropItem(PropertyData pData) { }

	// RVA: 0x42D56C8 Offset: 0x42D56C8 VA: 0x42D56C8
	public bool CheckHasPropWeapon() { }

	// RVA: 0x42D577C Offset: 0x42D577C VA: 0x42D577C
	public void ShowPropWeaponState(bool flag) { }

	// RVA: 0x42D57DC Offset: 0x42D57DC VA: 0x42D57DC
	public void ShowPropWeaponMesh(bool flag) { }

	// RVA: 0x42D5E7C Offset: 0x42D5E7C VA: 0x42D5E7C
	public GameObject GetCurPropWeapon() { }

	// RVA: 0x42D5ED4 Offset: 0x42D5ED4 VA: 0x42D5ED4
	public void ShowPropWeapon(bool show = true) { }

	[IDTag(1)]
	// RVA: 0x42D347C Offset: 0x42D347C VA: 0x42D347C
	public void UpdateWeaponItem(ResourceID weaponresid, ResourceID weaponpaticleid, ResourceID weaponfireeffectid, ResourceID weapondefaultid, ResourceID weaponMeleeRunId, bool secondary = false, bool isLeft = false, bool skipLeftOffset = false) { }

	// RVA: 0x42D75B4 Offset: 0x42D75B4 VA: 0x42D75B4
	public void UpdateNoAnimWeaponItem(ResourceID weaponResId, ResourceID weaponDefaultId) { }

	// RVA: 0x42D7B64 Offset: 0x42D7B64 VA: 0x42D7B64
	public bool CheckHasWeapon() { }

	[IDTag(0)]
	// RVA: 0x42D60D8 Offset: 0x42D60D8 VA: 0x42D60D8
	private void UpdateWeaponItem(ResourceID weaponresid, ResourceID weaponpaticleid, ResourceID weaponfireeffectid, ResourceID weapondefaultid, ResourceID weaponMeleeRunId, ref GameObject propWeapon, ref ResourceID currentPropWeapon, ref ITransformNode parent, ref GameObject propFireEffect, ref GameObject propMeleeRunEffect, bool secondary, bool isLeft, bool fistUseForeArm, bool fistZScaleInverse, bool skipLeftOffset = false) { }

	// RVA: 0x42D7BBC Offset: 0x42D7BBC VA: 0x42D7BBC
	public void UpdateSkyBoardItem(ResourceID skyboardid) { }

	// RVA: 0x42D5470 Offset: 0x42D5470 VA: 0x42D5470
	private void ResetObjectTransform(GameObject obj, bool isLeft = false) { }

	// RVA: 0x42D7F38 Offset: 0x42D7F38 VA: 0x42D7F38
	public void StartShowPose(bool immediately = false) { }

	// RVA: 0x42D809C Offset: 0x42D809C VA: 0x42D809C
	public void PlayClothesChangeAnim() { }

	// RVA: 0x42D8184 Offset: 0x42D8184 VA: 0x42D8184
	public void StopClothesChangeAnim() { }

	// RVA: 0x42D8294 Offset: 0x42D8294 VA: 0x42D8294
	public void StopShowPose(bool immediately = false) { }

	// RVA: 0x42D83F8 Offset: 0x42D83F8 VA: 0x42D83F8
	public void SetOverrideAnim(AnimationClip clip, AnimationClip baseClip) { }

	// RVA: 0x42D86BC Offset: 0x42D86BC VA: 0x42D86BC
	public void RebindAnimator() { }

	// RVA: 0x42D878C Offset: 0x42D878C VA: 0x42D878C
	public void PlayLeftPropAnim(int index) { }

	// RVA: 0x42D887C Offset: 0x42D887C VA: 0x42D887C
	public void PlayRootPropAnim(int index) { }

	// RVA: 0x42D89CC Offset: 0x42D89CC VA: 0x42D89CC
	public void PlayMeleeRunEffect() { }

	// RVA: 0x42D8B10 Offset: 0x42D8B10 VA: 0x42D8B10
	public bool PlayFistFireEffect(bool right) { }

	// RVA: 0x42D8C70 Offset: 0x42D8C70 VA: 0x42D8C70
	public void ResetCacheTransformNode() { }
}
