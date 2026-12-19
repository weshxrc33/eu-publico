// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGameMissionInfoController : UIBaseController // TypeDefIndex: 21405
{

	// Fields
	private UIHudGameMissionInfoView m_View; // 0xB0
	private const string IN_ANIMATION = "UIFX_UIHudGameMissionInfo_In";
	private const string OUT_ANIMATION = "UIFX_UIHudGameMissionInfo_Out";
	private const float OUT_ANIMATION_LEAD_TIME = 1.2;
	private UIHudGameMissionInfoViewData m_ViewData; // 0xB8
	private VisualInstanceHolder m_EffectHolder; // 0xC0
	private uint m_IconLoadTicket; // 0xC8
	private bool m_IsPlaying; // 0xCC
	private bool m_HasPlayedOutAnimation; // 0xCD
	private float m_EndTime; // 0xD0

	// Methods

	// RVA: 0x3569A80 Offset: 0x3569A80 VA: 0x3569A80
	public static ResourceID GetResourceID() { }

	// RVA: 0x3569B34 Offset: 0x3569B34 VA: 0x3569B34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3569CD0 Offset: 0x3569CD0 VA: 0x3569CD0
	public void SetViewData(UIHudGameMissionInfoViewData viewData, float duration) { }

	// RVA: 0x356A000 Offset: 0x356A000 VA: 0x356A000
	private void StartPlayback(UIHudGameMissionInfoViewData data) { }

	// RVA: 0x356A618 Offset: 0x356A618 VA: 0x356A618
	private void OnEffectAttached(GameObject instance) { }

	// RVA: 0x356A9DC Offset: 0x356A9DC VA: 0x356A9DC
	private void Update() { }

	// RVA: 0x356A4E8 Offset: 0x356A4E8 VA: 0x356A4E8
	private bool IsAnimationVisible() { }

	// RVA: 0x3569DF0 Offset: 0x3569DF0 VA: 0x3569DF0
	public void Finish(bool interrupted) { }

	// RVA: 0x356ABD0 Offset: 0x356ABD0 VA: 0x356ABD0 Slot: 40
	public override void Hide() { }

	// RVA: 0x356AC40 Offset: 0x356AC40 VA: 0x356AC40
	public Vector3 GetGlobalMissionPos() { }

	// RVA: 0x356ACB0 Offset: 0x356ACB0 VA: 0x356ACB0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x356AD20 Offset: 0x356AD20 VA: 0x356AD20 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x356AD90 Offset: 0x356AD90 VA: 0x356AD90
	public void .ctor() { }

	// RVA: 0x356AE18 Offset: 0x356AE18 VA: 0x356AE18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x356AE20 Offset: 0x356AE20 VA: 0x356AE20
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x356AE28 Offset: 0x356AE28 VA: 0x356AE28
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x356AE30 Offset: 0x356AE30 VA: 0x356AE30
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
