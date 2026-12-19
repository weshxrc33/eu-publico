// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGCChatFastMessagePanelController : UIBaseController, IEasyList // TypeDefIndex: 19519
{

	// Fields
	private UIChatFastMessagePanelView m_View; // 0xB0
	private UIModelChat m_ModelChat; // 0xB8
	private readonly List<UGCChatFastMessageData> m_CurrentDataList; // 0xC0
	private readonly List<UGCChatFastMessageData> m_CustomDataList; // 0xC8
	private bool m_ShowDefaultFastMessages; // 0xD0

	// Methods

	// RVA: 0x2C0D728 Offset: 0x2C0D728 VA: 0x2C0D728
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C0D7D4 Offset: 0x2C0D7D4 VA: 0x2C0D7D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C0DA88 Offset: 0x2C0DA88 VA: 0x2C0DA88
	public void RefreshViewData() { }

	// RVA: 0x2C0E1AC Offset: 0x2C0E1AC VA: 0x2C0E1AC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2C0E28C Offset: 0x2C0E28C VA: 0x2C0E28C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2C0E378 Offset: 0x2C0E378 VA: 0x2C0E378
	public void UpdatePanelDepth(int depth) { }

	// RVA: 0x2C0D538 Offset: 0x2C0D538 VA: 0x2C0D538
	public void SendFastMessage(UGCChatFastMessageData data) { }

	// RVA: 0x2C0D2AC Offset: 0x2C0D2AC VA: 0x2C0D2AC
	public string GetDisplayMessage(UGCChatFastMessageData data) { }

	// RVA: 0x2C0DB70 Offset: 0x2C0DB70 VA: 0x2C0DB70
	private void ReadSettingsFromSocialModule() { }

	// RVA: 0x2C0DF40 Offset: 0x2C0DF40 VA: 0x2C0DF40
	private void BuildCurrentDataList() { }

	// RVA: 0x2C0E410 Offset: 0x2C0E410 VA: 0x2C0E410
	private bool HasCustomData(uint id) { }

	// RVA: 0x2C0E538 Offset: 0x2C0E538 VA: 0x2C0E538
	public void .ctor() { }

	// RVA: 0x2C0E620 Offset: 0x2C0E620 VA: 0x2C0E620
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 19518
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x2C0E530 Offset: 0x2C0E530 VA: 0x2C0E530
	public void .ctor() { }

	// RVA: 0x2C0E628 Offset: 0x2C0E628 VA: 0x2C0E628
	internal bool <HasCustomData>b__0(UGCChatFastMessageData data) { }
}
