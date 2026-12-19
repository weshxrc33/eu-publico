// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSkillTemplateController : UIBaseController // TypeDefIndex: 22044
{

	// Fields
	private UIHudSkillTemplateView m_View; // 0xB0
	private UICamera m_UICamera; // 0xB8
	private Camera m_Camera; // 0xC0
	public int m_PetSkillid; // 0xC8
	public string m_SkillType; // 0xD0
	private float m_FlashEndTime; // 0xD8
	private bool m_IsFlashing; // 0xDC
	private float m_FlashDuration; // 0xE0
	private float m_SkillCDTime; // 0xE4
	private int m_SkillCDEndTime; // 0xE8
	private bool m_ShowCDAnim; // 0xEC
	private ESkillHudBrightStyle m_BrightStyle; // 0xF0
	private float m_BrightTime; // 0xF4
	private uint m_BrightEndTimeMs; // 0xF8
	private bool m_IsPetSkill; // 0xFC
	private bool m_IsOB; // 0xFD
	private uint m_LevelAnimDelay; // 0x100
	private VisualInstanceHolder m_EnhancedBadgeVfxHolder; // 0x108

	// Methods

	// RVA: 0x38E5480 Offset: 0x38E5480 VA: 0x38E5480
	public static ResourceID GetResourceID() { }

	// RVA: 0x38E552C Offset: 0x38E552C VA: 0x38E552C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x38E5A10 Offset: 0x38E5A10 VA: 0x38E5A10
	public void OnRecycle() { }

	// RVA: 0x38E5A70 Offset: 0x38E5A70 VA: 0x38E5A70
	private void UpdateEnhancedBadgeVfx(bool isEnhanced) { }

	// RVA: 0x38E5C50 Offset: 0x38E5C50 VA: 0x38E5C50
	private void ReleaseEnhancedBadgeVfx() { }

	// RVA: 0x38E5CD4 Offset: 0x38E5CD4 VA: 0x38E5CD4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x38E58C8 Offset: 0x38E58C8 VA: 0x38E58C8
	private void ResetState() { }

	[IDTag(1)]
	// RVA: 0x38E5F3C Offset: 0x38E5F3C VA: 0x38E5F3C
	private void InitView(AvatarSkillData data, bool isInEffect) { }

	[IDTag(0)]
	// RVA: 0x38E629C Offset: 0x38E629C VA: 0x38E629C
	private void InitView(PetSkillLevelData data, CFFNIBAMCLJ hudState) { }

	[IDTag(0)]
	// RVA: 0x38E6424 Offset: 0x38E6424 VA: 0x38E6424
	public void RefreshSkillData(PetSkillLevelData data, CFFNIBAMCLJ HudState) { }

	// RVA: 0x38E61D0 Offset: 0x38E61D0 VA: 0x38E61D0
	public void SetIcon(ResourceID iconResID) { }

	[IDTag(1)]
	// RVA: 0x38E6818 Offset: 0x38E6818 VA: 0x38E6818
	public void RefreshSkillData(AvatarSkillData data, NMHIINHIEIG HudState, bool isInEffect, ESkillHudBrightStyle brightStyle) { }

	// RVA: 0x38E671C Offset: 0x38E671C VA: 0x38E671C
	public void SetBright(bool isShow, ESkillHudBrightStyle brightStyle = 0, float brightTime = 0, uint brightEndTimeMs = 0) { }

	// RVA: 0x38E6998 Offset: 0x38E6998 VA: 0x38E6998
	private bool IsBrightStateNotChanged(bool newState) { }

	// RVA: 0x38E718C Offset: 0x38E718C VA: 0x38E718C
	private bool IsBrightNodeHidden(GameObject brightGO, GameObject currentBrightGO) { }

	// RVA: 0x38E728C Offset: 0x38E728C VA: 0x38E728C
	public void PlayLevelUpAnim() { }

	// RVA: 0x38E73C0 Offset: 0x38E73C0 VA: 0x38E73C0
	private void TryGetCameraComponent() { }

	// RVA: 0x38E7518 Offset: 0x38E7518 VA: 0x38E7518
	public void SetFlash() { }

	// RVA: 0x38E65F4 Offset: 0x38E65F4 VA: 0x38E65F4
	public void PlayCoolDownAnim(float cdTime, int cdEndTime) { }

	// RVA: 0x38E7758 Offset: 0x38E7758 VA: 0x38E7758
	public void ResetCoolDownAnim() { }

	// RVA: 0x38E76E0 Offset: 0x38E76E0 VA: 0x38E76E0
	private void InitFlashAnimState() { }

	// RVA: 0x38E77DC Offset: 0x38E77DC VA: 0x38E77DC
	private void UpdateFlashAnimState() { }

	// RVA: 0x38E78C4 Offset: 0x38E78C4 VA: 0x38E78C4
	private void UpdateCD() { }

	// RVA: 0x38E6B34 Offset: 0x38E6B34 VA: 0x38E6B34
	public void PlayBrightAnim() { }

	// RVA: 0x38E7604 Offset: 0x38E7604 VA: 0x38E7604
	private void PlayFlashAnim() { }

	// RVA: 0x38E5E54 Offset: 0x38E5E54 VA: 0x38E5E54
	public void ResetBrightAnim() { }

	// RVA: 0x38E7A50 Offset: 0x38E7A50 VA: 0x38E7A50
	private void Update() { }

	// RVA: 0x38E7B80 Offset: 0x38E7B80 VA: 0x38E7B80
	private void OnClick() { }

	// RVA: 0x38E7C44 Offset: 0x38E7C44 VA: 0x38E7C44
	private void OnChangeSilencedState(bool isBanned) { }

	// RVA: 0x38E7CD8 Offset: 0x38E7CD8 VA: 0x38E7CD8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x38E7D60 Offset: 0x38E7D60 VA: 0x38E7D60
	private void <PlayLevelUpAnim>b__33_0() { }

	// RVA: 0x38E7DA0 Offset: 0x38E7DA0 VA: 0x38E7DA0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38E7DA8 Offset: 0x38E7DA8 VA: 0x38E7DA8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
