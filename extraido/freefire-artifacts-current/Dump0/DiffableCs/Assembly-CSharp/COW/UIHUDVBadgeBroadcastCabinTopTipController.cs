// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDVBadgeBroadcastCabinTopTipController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22240
{

	// Fields
	private UIHUDVBadgeBroadcastCabinTopTipView m_View; // 0xB0
	private UIModelVBadgeBroadcast m_Model; // 0xB8
	private UIModelVBadgeBroadcast.VBadgeBroadcastData m_CurrentData; // 0xC0
	private uint m_HideDelayCallID; // 0xC8
	private bool m_IsShowing; // 0xCC
	private bool m_IsSuperEmotePlaying; // 0xCD
	private int m_LikeCount; // 0xD0
	private UIHudQuickChatThumbNodeController m_ThumbNodeController; // 0xD8

	// Methods

	// RVA: 0x39D0074 Offset: 0x39D0074 VA: 0x39D0074
	public static ResourceID GetResourceID() { }

	// RVA: 0x39D0128 Offset: 0x39D0128 VA: 0x39D0128 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39D0558 Offset: 0x39D0558 VA: 0x39D0558 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x39D06A4 Offset: 0x39D06A4 VA: 0x39D06A4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x39D0810 Offset: 0x39D0810 VA: 0x39D0810 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39D08C4 Offset: 0x39D08C4 VA: 0x39D08C4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x39D0CF8 Offset: 0x39D0CF8 VA: 0x39D0CF8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x39D0A30 Offset: 0x39D0A30 VA: 0x39D0A30
	private void ShowBroadcast(UIModelVBadgeBroadcast.VBadgeBroadcastData data) { }

	// RVA: 0x39D0DD8 Offset: 0x39D0DD8 VA: 0x39D0DD8
	private void RefreshLabel(UIModelVBadgeBroadcast.VBadgeBroadcastData data) { }

	// RVA: 0x39D1048 Offset: 0x39D1048 VA: 0x39D1048
	private void RefreshIcon(UIModelVBadgeBroadcast.VBadgeBroadcastData data) { }

	// RVA: 0x39D12BC Offset: 0x39D12BC VA: 0x39D12BC
	private void HideBanner() { }

	// RVA: 0x39D14BC Offset: 0x39D14BC VA: 0x39D14BC
	private void OnBroadcastTimeout() { }

	// RVA: 0x39D1520 Offset: 0x39D1520 VA: 0x39D1520
	private void OnVBadgeLikeCountChange(int count) { }

	// RVA: 0x39D05C8 Offset: 0x39D05C8 VA: 0x39D05C8
	private void UpdateLikeLabel() { }

	// RVA: 0x39D1200 Offset: 0x39D1200 VA: 0x39D1200
	private void CancelHideDelayCall() { }

	// RVA: 0x39D07B0 Offset: 0x39D07B0 VA: 0x39D07B0
	private void CancelAllDelayedCalls() { }

	// RVA: 0x39D16E8 Offset: 0x39D16E8 VA: 0x39D16E8
	public void .ctor() { }

	// RVA: 0x39D1770 Offset: 0x39D1770 VA: 0x39D1770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39D1778 Offset: 0x39D1778 VA: 0x39D1778
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x39D1780 Offset: 0x39D1780 VA: 0x39D1780
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x39D1788 Offset: 0x39D1788 VA: 0x39D1788
	public void <>iFixBaseProxy_OnUIDestory() { }
}
