// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessagePreviewItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23197
{

	// Fields
	private UIQuickMessagePreviewItemView m_View; // 0xC8
	private uint m_MsgId; // 0xD0
	private UIQuickMessagePreviewItemColorInfo m_ColorInfo; // 0xD8
	private GameObject m_GlowVoice; // 0xE0
	private GameObject m_Icon; // 0xE8
	private UIQuickMessagePreviewPlayIconHelper m_PlayIconHelper; // 0xF0
	private UIQuickMessagePreviewPlayVFXHelper m_PlayVFXHelper; // 0xF8
	private Action m_PlayVoiceEndDelegate; // 0x100
	private uint m_CurPlayingMsgId; // 0x108
	private int m_CurPlayingTicked; // 0x10C
	private uint m_CurPlayingVoiceDelayCall; // 0x110
	private bool m_NeedDownload; // 0x114
	private UINewDownloadInfoController m_DownloadCtrl; // 0x118
	private MaterialPropertyBlock m_MaterialPropertyBlock; // 0x120
	private readonly int ColorPropertyID; // 0x128
	private readonly int ColorTexPropertyID; // 0x12C
	private const float GlowVoiceAlpha = 0.19607843;
	private const float LiziAlpha = 0.19607843;
	private const float Layer2Alpha = 0.39215687;
	private const float FrameAlpha = 0.7058824;

	// Methods

	// RVA: 0x3E85728 Offset: 0x3E85728 VA: 0x3E85728
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E857D4 Offset: 0x3E857D4 VA: 0x3E857D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E85AAC Offset: 0x3E85AAC VA: 0x3E85AAC Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x3E865EC Offset: 0x3E865EC VA: 0x3E865EC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3E85B3C Offset: 0x3E85B3C VA: 0x3E85B3C
	private void RefreshHighLightView(bool isShow) { }

	// RVA: 0x3E86B94 Offset: 0x3E86B94 VA: 0x3E86B94 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3E86DA0 Offset: 0x3E86DA0 VA: 0x3E86DA0
	private void RefreshDownloadView() { }

	// RVA: 0x3E85D4C Offset: 0x3E85D4C VA: 0x3E85D4C
	private void DownloadSecondConfirmWnd() { }

	// RVA: 0x3E87248 Offset: 0x3E87248 VA: 0x3E87248
	private void DownloadRes() { }

	// RVA: 0x3E8745C Offset: 0x3E8745C VA: 0x3E8745C
	private void PlayVoiceEnd() { }

	// RVA: 0x3E8631C Offset: 0x3E8631C VA: 0x3E8631C
	private void PlayVoice() { }

	// RVA: 0x3E8667C Offset: 0x3E8667C VA: 0x3E8667C
	private void ShowVoicePlayingVfx(bool value) { }

	// RVA: 0x3E875C4 Offset: 0x3E875C4 VA: 0x3E875C4
	private void RefreshVoicePlayingIconView(bool isShow) { }

	// RVA: 0x3E86AD4 Offset: 0x3E86AD4 VA: 0x3E86AD4
	private void RefreshVoiceIconView(bool isShow) { }

	// RVA: 0x3E88000 Offset: 0x3E88000 VA: 0x3E88000 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E880EC Offset: 0x3E880EC VA: 0x3E880EC Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E87718 Offset: 0x3E87718 VA: 0x3E87718
	private void UpdateVoicePlayingColor() { }

	// RVA: 0x3E879F0 Offset: 0x3E879F0 VA: 0x3E879F0
	private void UpdateVoicePlayingVFXColor() { }

	// RVA: 0x3E8505C Offset: 0x3E8505C VA: 0x3E8505C
	public void StopVoicePlay() { }

	// RVA: 0x3E88178 Offset: 0x3E88178 VA: 0x3E88178
	public void .ctor() { }

	// RVA: 0x3E88200 Offset: 0x3E88200 VA: 0x3E88200
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E88208 Offset: 0x3E88208 VA: 0x3E88208
	public void <>iFixBaseProxy_OnItemBtnClick() { }

	// RVA: 0x3E88210 Offset: 0x3E88210 VA: 0x3E88210
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
