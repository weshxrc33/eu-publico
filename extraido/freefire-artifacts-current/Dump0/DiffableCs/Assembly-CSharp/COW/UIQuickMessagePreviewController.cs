// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQuickMessagePreviewController : UIBaseController, IEasyList // TypeDefIndex: 23195
{

	// Fields
	private UIQuickMessagePreviewView m_View; // 0xB0
	public UIQuickMessagePreviewController.EPreviewType m_PreviewType; // 0xB8
	public string DetailTipDescription; // 0xC0
	private const float SCROLLVIEW_SCALE = 3.4;
	private VoicePackagePreviewInfo m_VoicePackagePreviewData; // 0xC8
	private ResourceID m_ItemIconRes; // 0xD0
	private UIQuickMessagePreviewItemController m_CurrentPlayingItem; // 0xD8
	private UIQuickMessageDetailTipItemController m_CurrentPlayingDetailTipItem; // 0xE0
	private UIQuickMessageRewardItemController m_CurrentPlayingRewardItem; // 0xE8

	// Methods

	// RVA: 0x3E83E6C Offset: 0x3E83E6C VA: 0x3E83E6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E83F18 Offset: 0x3E83F18 VA: 0x3E83F18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E84144 Offset: 0x3E84144 VA: 0x3E84144
	public void SetVoicDescInfo(VoicePackagePreviewInfo voicePackagePreviewData) { }

	// RVA: 0x3E841AC Offset: 0x3E841AC VA: 0x3E841AC
	public void SetItemIconRes(ResourceID itemIconRes) { }

	// RVA: 0x3E8420C Offset: 0x3E8420C VA: 0x3E8420C
	public void RefreshUI(List<uint> itemIds, UIQuickMessagePreviewController.EPreviewType type, string detailTipDescription = "") { }

	// RVA: 0x3E84CEC Offset: 0x3E84CEC VA: 0x3E84CEC
	public void SetPreviewScale(Vector3 scale) { }

	// RVA: 0x3E84BA4 Offset: 0x3E84BA4 VA: 0x3E84BA4
	private void AdjustPreviewScrollviewPosition(int itemCount) { }

	// RVA: 0x3E84A74 Offset: 0x3E84A74 VA: 0x3E84A74
	private void RefreshRewardItemView(uint customizationItemId) { }

	// RVA: 0x3E84D90 Offset: 0x3E84D90 VA: 0x3E84D90 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E84EBC Offset: 0x3E84EBC VA: 0x3E84EBC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	[IDTag(1)]
	// RVA: 0x3E84F2C Offset: 0x3E84F2C VA: 0x3E84F2C
	public void NotifyVoicePlayStart(UIQuickMessagePreviewItemController newPlayingItem) { }

	[IDTag(1)]
	// RVA: 0x3E85168 Offset: 0x3E85168 VA: 0x3E85168
	public void NotifyVoicePlayStop(UIQuickMessagePreviewItemController stoppedItem) { }

	[IDTag(0)]
	// RVA: 0x3E7C6D4 Offset: 0x3E7C6D4 VA: 0x3E7C6D4
	public void NotifyVoicePlayStart(UIQuickMessageDetailTipItemController newPlayingItem) { }

	[IDTag(0)]
	// RVA: 0x3E7C5E4 Offset: 0x3E7C5E4 VA: 0x3E7C5E4
	public void NotifyVoicePlayStop(UIQuickMessageDetailTipItemController stoppedItem) { }

	[IDTag(2)]
	// RVA: 0x3E85258 Offset: 0x3E85258 VA: 0x3E85258
	public void NotifyVoicePlayStart(UIQuickMessageRewardItemController newPlayingItem) { }

	[IDTag(2)]
	// RVA: 0x3E85494 Offset: 0x3E85494 VA: 0x3E85494
	public void NotifyVoicePlayStop(UIQuickMessageRewardItemController stoppedItem) { }

	// RVA: 0x3E85584 Offset: 0x3E85584 VA: 0x3E85584
	public void AddPreviewPanelDepth(int delta) { }

	// RVA: 0x3E85634 Offset: 0x3E85634 VA: 0x3E85634
	public void .ctor() { }

	// RVA: 0x3E85720 Offset: 0x3E85720 VA: 0x3E85720
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPreviewType // TypeDefIndex: 23194
{

	// Fields
	public int value__; // 0x0
	public const UIQuickMessagePreviewController.EPreviewType None = 0;
	public const UIQuickMessagePreviewController.EPreviewType DetailTip = 1;
	public const UIQuickMessagePreviewController.EPreviewType Reward = 2;
	public const UIQuickMessagePreviewController.EPreviewType Preview = 3;
}
