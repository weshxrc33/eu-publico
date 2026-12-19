// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudActiveSkillPerksChooseController : UIBaseController // TypeDefIndex: 21081
{

	// Fields
	private const string NINTH_GP_OPEN_ANIM_NAME = "UIFX_Ninth_GP_UIHudActiveSkillPerksChoose_Ninth_GP_In";
	private const string NINTH_GP_CLOSE_ANIM_NAME = "UIFX_Ninth_GP_UIHudActiveSkillPerksChoose_Ninth_GP_OUT";
	private UIHudActiveSkillPerksChooseView m_View; // 0xB0
	private MNPDKEGEDNH m_SkillCard; // 0xB8
	private UIHudActiveSkillPerksChooseItem m_UIItem0; // 0xC0
	private UIHudActiveSkillPerksChooseItem m_UIItem1; // 0xC8
	private string m_Style; // 0xD0
	private VisualInstanceHolder m_StyledBgHolder; // 0xD8
	private Animation m_StyledBgAnimation; // 0xE0
	private uint m_NinthGpCloseDelayCallID; // 0xE8
	private bool m_IsPlayingNinthGpCloseAnimation; // 0xEC
	private bool m_HasCachedSkillItemOriginalParent; // 0xED
	private bool m_IsSkillItemParentResetForNinthGp; // 0xEE
	private Transform m_ItemPos1OriginalParent; // 0xF0
	private Transform m_ItemPos2OriginalParent; // 0xF8
	private int m_ItemPos1OriginalSiblingIndex; // 0x100
	private int m_ItemPos2OriginalSiblingIndex; // 0x104
	private Vector3 m_ItemPos1OriginalLocalPosition; // 0x108
	private Vector3 m_ItemPos2OriginalLocalPosition; // 0x114
	private Quaternion m_ItemPos1OriginalLocalRotation; // 0x120
	private Quaternion m_ItemPos2OriginalLocalRotation; // 0x130
	private Vector3 m_ItemPos1OriginalLocalScale; // 0x140
	private Vector3 m_ItemPos2OriginalLocalScale; // 0x14C
	private bool m_IsSkillPowerUpMode; // 0x158
	private uint m_SkillPowerUpItemUniqueID; // 0x15C

	// Methods

	// RVA: 0x33D8088 Offset: 0x33D8088 VA: 0x33D8088
	public static ResourceID GetResourceID() { }

	// RVA: 0x33D8134 Offset: 0x33D8134 VA: 0x33D8134 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33D8670 Offset: 0x33D8670 VA: 0x33D8670 Slot: 39
	public override void Show() { }

	// RVA: 0x33D879C Offset: 0x33D879C VA: 0x33D879C Slot: 40
	public override void Hide() { }

	// RVA: 0x33D8CAC Offset: 0x33D8CAC VA: 0x33D8CAC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x33D8F70 Offset: 0x33D8F70 VA: 0x33D8F70
	public void SetData(uint originalSkillId, uint skillCardDataId) { }

	// RVA: 0x33D99BC Offset: 0x33D99BC VA: 0x33D99BC
	public void ChooseSkillPerksIndex(int perksIndex) { }

	// RVA: 0x33D9C68 Offset: 0x33D9C68 VA: 0x33D9C68
	public void SetSkillPowerUpData(PMKODBIEEFG skillPowerUpItem) { }

	// RVA: 0x33DA0E8 Offset: 0x33DA0E8 VA: 0x33DA0E8
	private void ChooseSkillPowerUpIndex(int powerUpIndex) { }

	// RVA: 0x33DA368 Offset: 0x33DA368 VA: 0x33DA368
	private void TryPlaySkillPowerUpSelectedEffectIfTakingEffect() { }

	// RVA: 0x33D9724 Offset: 0x33D9724 VA: 0x33D9724
	private void TryChangeStyle(string style) { }

	// RVA: 0x33D9B64 Offset: 0x33D9B64 VA: 0x33D9B64
	private void CloseThisUI() { }

	// RVA: 0x33DA5E4 Offset: 0x33DA5E4 VA: 0x33DA5E4
	private void OnCloseBtnClick() { }

	// RVA: 0x33DA77C Offset: 0x33DA77C VA: 0x33DA77C
	private void OnLocalPlayerDead() { }

	// RVA: 0x33DA7DC Offset: 0x33DA7DC VA: 0x33DA7DC
	private bool IsNinthGpSkillMightyStyle() { }

	// RVA: 0x33D8970 Offset: 0x33D8970 VA: 0x33D8970
	private bool ShouldPlayNinthGpCloseAnimation() { }

	// RVA: 0x33DA4BC Offset: 0x33DA4BC VA: 0x33DA4BC
	private void CacheStyledBgAnimation() { }

	// RVA: 0x33D98DC Offset: 0x33D98DC VA: 0x33D98DC
	private void TryPlayNinthGpOpenAnimation() { }

	// RVA: 0x33D8B70 Offset: 0x33D8B70 VA: 0x33D8B70
	private float PlayStyledBgAnimation(string animName) { }

	// RVA: 0x33DA880 Offset: 0x33DA880 VA: 0x33DA880
	private void HideAfterNinthGpCloseAnimation() { }

	// RVA: 0x33D8734 Offset: 0x33D8734 VA: 0x33D8734
	private void CancelNinthGpCloseDelayCall() { }

	// RVA: 0x33D8A44 Offset: 0x33D8A44 VA: 0x33D8A44
	private void ResetSkillItemsParentForNinthGpAnimation() { }

	[IDTag(1)]
	// RVA: 0x33DA8EC Offset: 0x33DA8EC VA: 0x33DA8EC
	private void CacheSkillItemOriginalParent() { }

	[IDTag(0)]
	// RVA: 0x33DAB1C Offset: 0x33DAB1C VA: 0x33DAB1C
	private void CacheSkillItemOriginalParent(Transform itemPos, ref Transform originalParent, ref int originalSiblingIndex, ref Vector3 originalLocalPosition, ref Quaternion originalLocalRotation, ref Vector3 originalLocalScale) { }

	// RVA: 0x33DA9A0 Offset: 0x33DA9A0 VA: 0x33DA9A0
	private void ResetSkillItemParent(Transform itemPos, Transform targetParent) { }

	// RVA: 0x33DAC8C Offset: 0x33DAC8C VA: 0x33DAC8C
	private void RestoreSkillItemsParent() { }

	// RVA: 0x33DAD9C Offset: 0x33DAD9C VA: 0x33DAD9C
	private void RestoreSkillItemParent(Transform itemPos, Transform originalParent, int originalSiblingIndex, Vector3 originalLocalPosition, Quaternion originalLocalRotation, Vector3 originalLocalScale) { }

	// RVA: 0x33D8E14 Offset: 0x33D8E14 VA: 0x33D8E14
	private void SetSkillItemsVisible(bool visible) { }

	// RVA: 0x33D8D80 Offset: 0x33D8D80 VA: 0x33D8D80
	private void ReleaseStyledBg() { }

	// RVA: 0x33DAF90 Offset: 0x33DAF90 VA: 0x33DAF90
	public void .ctor() { }

	// RVA: 0x33DB018 Offset: 0x33DB018 VA: 0x33DB018
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33DB020 Offset: 0x33DB020 VA: 0x33DB020
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x33DB028 Offset: 0x33DB028 VA: 0x33DB028
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x33DB030 Offset: 0x33DB030 VA: 0x33DB030
	public void <>iFixBaseProxy_OnUIClose() { }
}
