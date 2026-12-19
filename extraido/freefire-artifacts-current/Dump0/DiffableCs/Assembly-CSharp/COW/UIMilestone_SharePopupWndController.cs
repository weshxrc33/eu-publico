// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMilestone_SharePopupWndController : UIPopupWindowController, IBigEventTemplateIdentifier, IUIModelDataChangeObserver // TypeDefIndex: 15002
{

	// Fields
	private UIMilestone_SharePopupWndView m_View; // 0xF0
	private UIModelBigEvent_Milestone m_ModelMilestone; // 0xF8
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x100
	private CustomMilestoneShareDesc m_ShareDesc; // 0x108
	private int m_DownCount; // 0x110
	private UIMilestone_ShareTitleItemController m_ShareTitleItemController; // 0x118
	private UINetworkTextureExt[] m_TabTitleTextures; // 0x120
	private GameObject[] m_TabGos; // 0x128
	private Vector3 m_TitlePosition; // 0x130
	private int m_CurrentSelectedIndex; // 0x13C
	private uint m_ShareStatus; // 0x140
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x144

	// Properties
	public bool isReady { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x18097C8 Offset: 0x18097C8 VA: 0x18097C8
	public bool get_isReady() { }

	// RVA: 0x1809828 Offset: 0x1809828 VA: 0x1809828
	public static ResourceID GetResourceID() { }

	// RVA: 0x18098D4 Offset: 0x18098D4 VA: 0x18098D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x180A0B8 Offset: 0x180A0B8 VA: 0x180A0B8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x180A124 Offset: 0x180A124 VA: 0x180A124 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x180AC50 Offset: 0x180AC50 VA: 0x180AC50
	public void SetShareData(CustomMilestoneShareDesc desc) { }

	// RVA: 0x180B044 Offset: 0x180B044 VA: 0x180B044
	public void OnNetworkTextureDown() { }

	// RVA: 0x180B0D8 Offset: 0x180B0D8 VA: 0x180B0D8
	public void AddNetworkTextureDown() { }

	// RVA: 0x180B138 Offset: 0x180B138 VA: 0x180B138
	public void WriteTitlePosition(Vector3 localPosition) { }

	// RVA: 0x180B1C8 Offset: 0x180B1C8 VA: 0x180B1C8
	private void OnClickCloseBtn() { }

	// RVA: 0x180B3C4 Offset: 0x180B3C4 VA: 0x180B3C4
	private void OnClickShareBtn() { }

	// RVA: 0x180B65C Offset: 0x180B65C VA: 0x180B65C
	private void OnClickTab1() { }

	// RVA: 0x180B944 Offset: 0x180B944 VA: 0x180B944
	private void OnClickTab2() { }

	// RVA: 0x180B9B0 Offset: 0x180B9B0 VA: 0x180B9B0
	private void OnClickTab3() { }

	// RVA: 0x180B6C4 Offset: 0x180B6C4 VA: 0x180B6C4
	private void RefershShareView() { }

	// RVA: 0x180BC44 Offset: 0x180BC44 VA: 0x180BC44 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x180BDB0 Offset: 0x180BDB0 VA: 0x180BDB0 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x180BEA8 Offset: 0x180BEA8 VA: 0x180BEA8 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x180C074 Offset: 0x180C074 VA: 0x180C074 Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x180C0E4 Offset: 0x180C0E4 VA: 0x180C0E4 Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x180BF30 Offset: 0x180BF30 VA: 0x180BF30
	private void SubmitShareActivity() { }

	// RVA: 0x180AF44 Offset: 0x180AF44 VA: 0x180AF44
	private void RefershShareGiftGo() { }

	// RVA: 0x180B36C Offset: 0x180B36C VA: 0x180B36C Slot: 79
	public EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x180C154 Offset: 0x180C154 VA: 0x180C154 Slot: 78
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x180C15C Offset: 0x180C15C VA: 0x180C15C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x180A23C Offset: 0x180A23C VA: 0x180A23C Slot: 80
	public void OnTemplateUIInit() { }

	// RVA: 0x180C164 Offset: 0x180C164 VA: 0x180C164 Slot: 81
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x180C254 Offset: 0x180C254 VA: 0x180C254 Slot: 82
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x180C2D8 Offset: 0x180C2D8 VA: 0x180C2D8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x180C378 Offset: 0x180C378 VA: 0x180C378
	private void <OnClickShareBtn>b__23_0() { }

	// RVA: 0x180C544 Offset: 0x180C544 VA: 0x180C544
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x180C54C Offset: 0x180C54C VA: 0x180C54C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x180C554 Offset: 0x180C554 VA: 0x180C554
	public void <>iFixBaseProxy_OnSetNavigationController() { }

	// RVA: 0x180C55C Offset: 0x180C55C VA: 0x180C55C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x180C564 Offset: 0x180C564 VA: 0x180C564
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x180C56C Offset: 0x180C56C VA: 0x180C56C
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x180C574 Offset: 0x180C574 VA: 0x180C574
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x180C57C Offset: 0x180C57C VA: 0x180C57C
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShareStatus // TypeDefIndex: 15001
{

	// Fields
	public int value__; // 0x0
	public const UIMilestone_SharePopupWndController.ShareStatus Sharing = 1;
	public const UIMilestone_SharePopupWndController.ShareStatus Submit = 2;
	public const UIMilestone_SharePopupWndController.ShareStatus Receive = 4;
}
