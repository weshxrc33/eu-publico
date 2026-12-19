// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessageRewardItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23200
{

	// Fields
	private UIQuickMessageRewardItemView m_View; // 0xC8
	private uint m_MsgId; // 0xD0
	private GameObject m_GlowVoice; // 0xD8
	private GameObject m_Icon; // 0xE0
	private Action m_PlayVoiceEndDelegate; // 0xE8
	private uint m_CurPlayingMsgId; // 0xF0
	private int m_CurPlayingTicked; // 0xF4
	private uint m_CurPlayingVoiceDelayCall; // 0xF8
	private bool m_NeedDownload; // 0xFC

	// Methods

	// RVA: 0x3E88228 Offset: 0x3E88228 VA: 0x3E88228
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E882D4 Offset: 0x3E882D4 VA: 0x3E882D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E885AC Offset: 0x3E885AC VA: 0x3E885AC Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x3E88A54 Offset: 0x3E88A54 VA: 0x3E88A54 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3E886C8 Offset: 0x3E886C8 VA: 0x3E886C8
	private void RefreshHighLightView(bool isShow) { }

	// RVA: 0x3E88F78 Offset: 0x3E88F78 VA: 0x3E88F78 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E89120 Offset: 0x3E89120 VA: 0x3E89120
	private void RefreshDownloadView() { }

	// RVA: 0x3E89294 Offset: 0x3E89294 VA: 0x3E89294
	private void PlayVoiceEnd() { }

	// RVA: 0x3E88788 Offset: 0x3E88788 VA: 0x3E88788
	private void PlayVoice() { }

	// RVA: 0x3E88AE4 Offset: 0x3E88AE4 VA: 0x3E88AE4
	private void ShowVoicePlayingVfx(bool value) { }

	// RVA: 0x3E893FC Offset: 0x3E893FC VA: 0x3E893FC
	private void RefreshVoicePlayingIconView(bool isShow) { }

	// RVA: 0x3E88EB8 Offset: 0x3E88EB8 VA: 0x3E88EB8
	private void RefreshVoiceIconView(bool isShow) { }

	// RVA: 0x3E894BC Offset: 0x3E894BC VA: 0x3E894BC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E895A8 Offset: 0x3E895A8 VA: 0x3E895A8 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E85388 Offset: 0x3E85388 VA: 0x3E85388
	public void StopVoicePlay() { }

	// RVA: 0x3E89634 Offset: 0x3E89634 VA: 0x3E89634
	public void .ctor() { }

	// RVA: 0x3E8963C Offset: 0x3E8963C VA: 0x3E8963C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E89644 Offset: 0x3E89644 VA: 0x3E89644
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x3E8964C Offset: 0x3E8964C VA: 0x3E8964C
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
