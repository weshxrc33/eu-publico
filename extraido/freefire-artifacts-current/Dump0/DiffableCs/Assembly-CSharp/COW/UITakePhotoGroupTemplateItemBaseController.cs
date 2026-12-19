// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UITakePhotoGroupTemplateItemBaseController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23555
{

	// Fields
	protected UIButton SelectBtn; // 0xC8
	protected GameObject Selected; // 0xD0
	protected GameObject SelectedTri; // 0xD8
	protected GameObject NotOwnedContainer; // 0xE0
	protected GameObject LeftTimeContainer; // 0xE8
	protected UILabel LeftTimeLabel; // 0xF0
	protected UIButton GotoBtn; // 0xF8
	protected GameObject NameContainer; // 0x100
	protected UILabel MemberCount; // 0x108
	protected UILabel Name; // 0x110
	protected UILabel NotOwnedName; // 0x118
	protected UINewDownloadInfoController m_DownLoadCtrl; // 0x120
	protected GameObject DownLoadPos; // 0x128
	protected UINetworkTexture TextureCDN; // 0x130
	protected UISprite EditBackGroundPreviewCDN; // 0x138
	protected Transform NewTipsContainer; // 0x140
	public UIModelOptionalDownload m_ModelDownload; // 0x148
	public UIModelInventory m_ModelInventory; // 0x150
	protected UITipsNormalController m_NewTipsCtrl; // 0x158
	private GroupPhotoTemplateData m_Data; // 0x160
	private PhotoEditBackgroundData m_EditBackGroundData; // 0x168
	private bool m_EditBackGroundSelected; // 0x170
	private bool m_IsPhotoGroupSelected; // 0x171
	private UITakePhotoGroupBaseController m_Parent; // 0x178
	private List<ResourceID> m_NeedDownloadResIdsCache; // 0x180

	// Properties
	public bool EditBackGroundSelected { get; }
	private UITakePhotoGroupBaseController Parent { get; }

	// Methods

	// RVA: 0x4029918 Offset: 0x4029918 VA: 0x4029918
	public bool get_EditBackGroundSelected() { }

	// RVA: 0x4029978 Offset: 0x4029978 VA: 0x4029978
	private UITakePhotoGroupBaseController get_Parent() { }

	// RVA: 0x4029B4C Offset: 0x4029B4C VA: 0x4029B4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4029F64 Offset: 0x4029F64 VA: 0x4029F64
	private void OnGotoBtnClick() { }

	//  Slot: 66
	protected abstract void InitView();

	// RVA: 0x402A0BC Offset: 0x402A0BC VA: 0x402A0BC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x402ACF4 Offset: 0x402ACF4 VA: 0x402ACF4 Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x40236CC Offset: 0x40236CC VA: 0x40236CC
	public void RefreshSelected(uint templateId) { }

	// RVA: 0x402AB5C Offset: 0x402AB5C VA: 0x402AB5C
	private void RefreshOwnedStatus(bool isOwned) { }

	// RVA: 0x40239D4 Offset: 0x40239D4 VA: 0x40239D4
	public void RefreshSelectedEditBackGround(uint backGroundId) { }

	// RVA: 0x4023EC8 Offset: 0x4023EC8 VA: 0x4023EC8
	public void RefreshDeleteEditBackGround(uint backGroundId) { }

	// RVA: 0x4024130 Offset: 0x4024130 VA: 0x4024130
	public void DeleteEditBackGround() { }

	// RVA: 0x402A7C0 Offset: 0x402A7C0 VA: 0x402A7C0
	public void RefreshDownload() { }

	// RVA: 0x402B2E4 Offset: 0x402B2E4 VA: 0x402B2E4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x402B500 Offset: 0x402B500 VA: 0x402B500 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x402B5BC Offset: 0x402B5BC VA: 0x402B5BC Slot: 67
	protected virtual void RefreshNewStatus() { }

	// RVA: 0x402B72C Offset: 0x402B72C VA: 0x402B72C Slot: 68
	protected virtual void RefreshGoposButtonVisibility() { }

	// RVA: 0x402B860 Offset: 0x402B860 VA: 0x402B860
	protected void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x402B8EC Offset: 0x402B8EC VA: 0x402B8EC
	private void <OnUIInit>b__28_0() { }

	[CompilerGenerated]
	// RVA: 0x402BB84 Offset: 0x402BB84 VA: 0x402BB84
	private void <RefreshDownload>b__39_0() { }

	// RVA: 0x402BEE4 Offset: 0x402BEE4 VA: 0x402BEE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x402BEEC Offset: 0x402BEEC VA: 0x402BEEC
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
