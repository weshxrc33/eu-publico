// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudDynamicSkillTemplateController : UIBaseController // TypeDefIndex: 21334
{

	// Fields
	private UIHudDynamicSkillTemplateView m_View; // 0xB0
	private UICamera m_UICamera; // 0xB8
	private Camera m_Camera; // 0xC0
	private float dist; // 0xC8
	public string m_SkillType; // 0xD0
	private float m_NextLoopAnimTime; // 0xD8
	private bool m_IsLoopAnim; // 0xDC
	private float m_SkillCoolingTime; // 0xE0
	private float m_SkillCDTime; // 0xE4
	private int m_SkillCDEndTime; // 0xE8
	private bool m_ShowCDAnim; // 0xEC
	private ESkillHudBrightStyle m_BrightStyle; // 0xF0
	private const string ActiveSkillBg = "icon_ingame_KillFeast_BG";
	private bool m_HasInitActiveSkill; // 0xF4
	private bool m_IsActiveSkill; // 0xF5
	private Vector3 m_ActiveSkillDescOffset; // 0xF8
	private int m_DefaultTemplateWidth; // 0x104
	private int m_DefaultTemplateHeight; // 0x108
	private int m_DefaultSkillBGWidth; // 0x10C
	private int m_DefaultSkillBGHeight; // 0x110
	private Vector2 m_DefaultSkillLabelPos; // 0x114
	private bool m_IsPetSkill; // 0x11C
	private bool m_IsOB; // 0x11D
	private uint m_LevelAnimDelay; // 0x120
	private bool m_IsEmptySkill; // 0x124
	private bool m_RefreshPos; // 0x125
	private float m_LabelOffsetX; // 0x128
	private float m_LabelOffsetY; // 0x12C

	// Methods

	// RVA: 0x34DCA9C Offset: 0x34DCA9C VA: 0x34DCA9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34DCB48 Offset: 0x34DCB48 VA: 0x34DCB48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34DD014 Offset: 0x34DD014 VA: 0x34DD014
	public void OnRecycle() { }

	// RVA: 0x34DD0C8 Offset: 0x34DD0C8 VA: 0x34DD0C8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34DD188 Offset: 0x34DD188 VA: 0x34DD188
	public void OnReInit() { }

	// RVA: 0x34DD414 Offset: 0x34DD414 VA: 0x34DD414
	public void RefreshSkillData(AvatarSkillData data, NMHIINHIEIG HudState, bool isInEffect, ESkillHudBrightStyle brightStyle) { }

	// RVA: 0x34DD990 Offset: 0x34DD990 VA: 0x34DD990
	public void SetBright(bool isShow, ESkillHudBrightStyle brightStyle, float brightTime = 0, uint brightEndTimeMs = 0) { }

	// RVA: 0x34DDC20 Offset: 0x34DDC20 VA: 0x34DDC20
	private bool IsBrightStateNotChanged(bool newState) { }

	// RVA: 0x34DDBA4 Offset: 0x34DDBA4 VA: 0x34DDBA4
	protected void SetEnhanced(uint skillLevel) { }

	// RVA: 0x34DDF0C Offset: 0x34DDF0C VA: 0x34DDF0C
	public void PlayLevelUpAnim() { }

	// RVA: 0x34DE040 Offset: 0x34DE040 VA: 0x34DE040
	public void SetActiveSkillIcon(bool isDynamic) { }

	// RVA: 0x34DE334 Offset: 0x34DE334 VA: 0x34DE334
	private void TryGetCameraComponent() { }

	// RVA: 0x34DE48C Offset: 0x34DE48C VA: 0x34DE48C
	public void SetFlash() { }

	// RVA: 0x34DDA78 Offset: 0x34DDA78 VA: 0x34DDA78
	public void PlayCoolDownAnim(float cdTime, int cdEndTime) { }

	// RVA: 0x34DD908 Offset: 0x34DD908 VA: 0x34DD908
	public void ResetCoolDownAnim() { }

	// RVA: 0x34DE64C Offset: 0x34DE64C VA: 0x34DE64C
	private void InitFlashAnimState() { }

	// RVA: 0x34DE6D8 Offset: 0x34DE6D8 VA: 0x34DE6D8
	private void UpdateFlashAnimState() { }

	// RVA: 0x34DDCB0 Offset: 0x34DDCB0 VA: 0x34DDCB0
	public void PlayBrightAnim() { }

	// RVA: 0x34DE58C Offset: 0x34DE58C VA: 0x34DE58C
	private void PlayFlashAnim() { }

	// RVA: 0x34DDE74 Offset: 0x34DDE74 VA: 0x34DDE74
	public void ResetBrightAnim() { }

	// RVA: 0x34DE7AC Offset: 0x34DE7AC VA: 0x34DE7AC
	private void Update() { }

	// RVA: 0x34DE9C4 Offset: 0x34DE9C4 VA: 0x34DE9C4
	private void OnPress(GameObject go, bool value) { }

	// RVA: 0x34DEABC Offset: 0x34DEABC VA: 0x34DEABC
	private void UpdateSkillLabelPosition() { }

	// RVA: 0x34DEE80 Offset: 0x34DEE80 VA: 0x34DEE80
	private UIHudDynamicSkillTemplateController.ScreenQuadrant GetScreenQuadrant(Vector3 screenPos, Vector2 screenCenter) { }

	// RVA: 0x34DEF44 Offset: 0x34DEF44 VA: 0x34DEF44
	private void OnChangeSilencedState(bool isBanned) { }

	// RVA: 0x34DEFD8 Offset: 0x34DEFD8 VA: 0x34DEFD8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x34DF078 Offset: 0x34DF078 VA: 0x34DF078
	private void <PlayLevelUpAnim>b__38_0() { }

	// RVA: 0x34DF0B8 Offset: 0x34DF0B8 VA: 0x34DF0B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34DF0C0 Offset: 0x34DF0C0 VA: 0x34DF0C0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ScreenQuadrant // TypeDefIndex: 21333
{

	// Fields
	public int value__; // 0x0
	public const UIHudDynamicSkillTemplateController.ScreenQuadrant TopLeft = 0;
	public const UIHudDynamicSkillTemplateController.ScreenQuadrant TopRight = 1;
	public const UIHudDynamicSkillTemplateController.ScreenQuadrant BottomLeft = 2;
	public const UIHudDynamicSkillTemplateController.ScreenQuadrant BottomRight = 3;
}
