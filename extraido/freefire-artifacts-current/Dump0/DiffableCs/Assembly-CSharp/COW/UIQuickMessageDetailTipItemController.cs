// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageDetailTipItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23184
{

	// Fields
	private UIQuickMessageDetailTipItemView m_View; // 0xC8
	private uint m_MsgId; // 0xD0
	private GameObject m_GlowVoice; // 0xD8
	private GameObject m_Icon; // 0xE0
	private Action m_PlayVoiceEndDelegate; // 0xE8
	private uint m_CurPlayingMsgId; // 0xF0
	private int m_CurPlayingTicked; // 0xF4
	private uint m_CurPlayingVoiceDelayCall; // 0xF8
	private bool m_NeedDownload; // 0xFC
	private UINewDownloadInfoController m_DownloadCtrl; // 0x100

	// Methods

	// RVA: 0x3E7A82C Offset: 0x3E7A82C VA: 0x3E7A82C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E7A8D8 Offset: 0x3E7A8D8 VA: 0x3E7A8D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E7ABB0 Offset: 0x3E7ABB0 VA: 0x3E7ABB0 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x3E7B59C Offset: 0x3E7B59C VA: 0x3E7B59C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3E7AC40 Offset: 0x3E7AC40 VA: 0x3E7AC40
	private void RefreshHighLightView(bool isShow) { }

	// RVA: 0x3E7BAC0 Offset: 0x3E7BAC0 VA: 0x3E7BAC0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E7BDC0 Offset: 0x3E7BDC0 VA: 0x3E7BDC0
	private void RefreshDownloadView() { }

	// RVA: 0x3E7AD00 Offset: 0x3E7AD00 VA: 0x3E7AD00
	private void DownloadSecondConfirmWnd() { }

	// RVA: 0x3E7C268 Offset: 0x3E7C268 VA: 0x3E7C268
	private void DownloadRes() { }

	// RVA: 0x3E7C47C Offset: 0x3E7C47C VA: 0x3E7C47C
	private void PlayVoiceEnd() { }

	// RVA: 0x3E7B2D0 Offset: 0x3E7B2D0 VA: 0x3E7B2D0
	private void PlayVoice() { }

	// RVA: 0x3E7B62C Offset: 0x3E7B62C VA: 0x3E7B62C
	private void ShowVoicePlayingVfx(bool value) { }

	// RVA: 0x3E7C804 Offset: 0x3E7C804 VA: 0x3E7C804
	private void RefreshVoicePlayingIconView(bool isShow) { }

	// RVA: 0x3E7BA00 Offset: 0x3E7BA00 VA: 0x3E7BA00
	private void RefreshVoiceIconView(bool isShow) { }

	// RVA: 0x3E7C8C4 Offset: 0x3E7C8C4 VA: 0x3E7C8C4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E7C9B0 Offset: 0x3E7C9B0 VA: 0x3E7C9B0 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E7CA3C Offset: 0x3E7CA3C VA: 0x3E7CA3C
	public void StopVoicePlay() { }

	// RVA: 0x3E7CB48 Offset: 0x3E7CB48 VA: 0x3E7CB48
	public void .ctor() { }

	// RVA: 0x3E7CB50 Offset: 0x3E7CB50 VA: 0x3E7CB50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E7CB58 Offset: 0x3E7CB58 VA: 0x3E7CB58
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x3E7CB60 Offset: 0x3E7CB60 VA: 0x3E7CB60
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
