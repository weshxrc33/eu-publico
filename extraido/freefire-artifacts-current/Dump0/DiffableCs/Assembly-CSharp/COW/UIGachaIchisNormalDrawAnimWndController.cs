// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisNormalDrawAnimWndController : UIPopupWindowController // TypeDefIndex: 17122
{

	// Fields
	private UIGachaIchisNormalDrawAnimWndView m_View; // 0xF0
	private uint m_ChestId; // 0xF8
	private uint m_ChestSubId; // 0xFC
	private uint m_DrawCount; // 0x100
	private Action m_OnAnimEndAction; // 0x108
	private bool m_AnimEnded; // 0x110
	private uint m_LoopAutoCloseDelayCall; // 0x114
	private GameObject m_GrandPrizeFx; // 0x118
	private const string ANIM_EVT_END = "IchisDrawAnimEnd";
	private const string CLIP_IN_1 = "UIFX_Ichis_Normal_Box_In1_Ainm";
	private const string CLIP_IN_5 = "UIFX_Ichis_Normal_Box_In5_Ainm";
	private const string CLIP_IN_10 = "UIFX_Ichis_Normal_Box_In10_Ainm";
	private const string CLIP_LOOP_1 = "UIFX_Ichis_Normal_Box_Loop1_Ainm";
	private const string CLIP_LOOP_10 = "UIFX_Ichis_Normal_Box_Loop10_Ainm";
	private const float LOOP_AUTO_CLOSE_SECONDS_1 = 2.8;
	private const float LOOP_AUTO_CLOSE_SECONDS_5 = 2.8;
	private const float LOOP_AUTO_CLOSE_SECONDS_10 = 3;
	private const string GRAND_PRIZE_FX_RES_NAME = "UIFX_Ichis_Normal_Box_DrawGrandPrize";
	private const string GRAND_PRIZE_VFX_RED = "UIFX_Ichis_Normal_Box_DrawGrandPrizeRed";
	private const string GRAND_PRIZE_VFX_YELLOW = "UIFX_Ichis_Normal_Box_DrawGrandPrizeYellow";
	private const string GRAND_PRIZE_VFX_PURPLE = "UIFX_Ichis_Normal_Box_DrawGrandPrizePurple";
	private const string GRAND_PRIZE_VFX_BLUE = "UIFX_Ichis_Normal_Box_DrawGrandPrizeBlue";
	private const int VFX_SORT_THRESHOLD_RED = 8;
	private const int VFX_SORT_THRESHOLD_YELLOW = 6;
	private const int VFX_SORT_THRESHOLD_PURPLE = 4;
	private ResourceID m_VFXRed; // 0x120
	private ResourceID m_VFXYellow; // 0x124
	private ResourceID m_VFXPurple; // 0x128
	private ResourceID m_VFXBlue; // 0x12C

	// Methods

	// RVA: 0x20C0B40 Offset: 0x20C0B40 VA: 0x20C0B40
	public static ResourceID GetResourceID() { }

	// RVA: 0x20C0BF4 Offset: 0x20C0BF4 VA: 0x20C0BF4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20C0EC4 Offset: 0x20C0EC4 VA: 0x20C0EC4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20C1240 Offset: 0x20C1240 VA: 0x20C1240 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x20C12AC Offset: 0x20C12AC VA: 0x20C12AC
	public void SetViewData(uint chestId, uint chestSubId, bool isBigPrize, uint drawCount, Action onAnimEnd) { }

	// RVA: 0x20C1384 Offset: 0x20C1384 VA: 0x20C1384
	private void EnsureGrandPrizeFx(bool isBigPrize) { }

	// RVA: 0x20C1718 Offset: 0x20C1718 VA: 0x20C1718
	private void RefreshDrawGrandPrizeVFX() { }

	// RVA: 0x20C1B5C Offset: 0x20C1B5C VA: 0x20C1B5C
	private int GetMaxAwardRareSortValue() { }

	// RVA: 0x20C1D38 Offset: 0x20C1D38 VA: 0x20C1D38
	private ResourceID ResolveDrawPrizeVFXResourceID(int maxRareSort) { }

	// RVA: 0x20C18C4 Offset: 0x20C18C4 VA: 0x20C18C4
	private void PlayDrawAnim() { }

	// RVA: 0x20C2174 Offset: 0x20C2174 VA: 0x20C2174
	private void ScheduleLoopAutoClose(float delayBeforeLoop) { }

	// RVA: 0x20C230C Offset: 0x20C230C VA: 0x20C230C
	private float GetLoopAutoCloseSeconds() { }

	// RVA: 0x20C1184 Offset: 0x20C1184 VA: 0x20C1184
	private void CancelLoopAutoClose() { }

	// RVA: 0x20C23A4 Offset: 0x20C23A4 VA: 0x20C23A4
	private void OnLoopAutoClose() { }

	// RVA: 0x20C24B8 Offset: 0x20C24B8 VA: 0x20C24B8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x20C2598 Offset: 0x20C2598 VA: 0x20C2598
	private void OnMaskClick() { }

	// RVA: 0x20C2408 Offset: 0x20C2408 VA: 0x20C2408
	public void OnAnimEnd() { }

	// RVA: 0x20C25F8 Offset: 0x20C25F8 VA: 0x20C25F8 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x20C2660 Offset: 0x20C2660 VA: 0x20C2660
	public void .ctor() { }

	// RVA: 0x20C26E4 Offset: 0x20C26E4 VA: 0x20C26E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20C26EC Offset: 0x20C26EC VA: 0x20C26EC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x20C26F4 Offset: 0x20C26F4 VA: 0x20C26F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x20C26FC Offset: 0x20C26FC VA: 0x20C26FC
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}
