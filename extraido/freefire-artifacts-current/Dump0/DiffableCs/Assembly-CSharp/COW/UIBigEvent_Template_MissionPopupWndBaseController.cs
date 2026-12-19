// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_Template_MissionPopupWndBaseController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14812
{

	// Fields
	protected UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xF0
	protected UIButton BtnClose; // 0xF8
	protected UIEasyList MissionList; // 0x100
	protected UINetworkTexture TextureBg; // 0x108
	protected UISprite SpriteBtnClose; // 0x110
	protected UILabel LabelTitle; // 0x118
	protected UILabel LabelRefreshTime; // 0x120
	protected UIButton AllClaimedBtn; // 0x128
	protected UINetworkTexture TextureBtnClose; // 0x130
	protected UILabel LabelTokenLimit; // 0x138
	protected UILabel LabelTokenBR; // 0x140
	protected UILabel LabelTokenCS; // 0x148
	protected UILabel LabelTokenLW; // 0x150
	protected UINetworkTexture DialogTextureRole; // 0x158
	protected UINetworkTexture DialogTextureBg; // 0x160
	protected UINetworkTexture ObtainTextureTokenIcon; // 0x168
	protected GameObject DialogTips; // 0x170
	public UITable Obtain; // 0x178
	private const int UGCEasyListHeight = 104;
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x180

	// Properties
	protected virtual UICommonRewardWndController.WndStyleEnum WndStyle { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1742954 Offset: 0x1742954 VA: 0x1742954 Slot: 85
	protected virtual UICommonRewardWndController.WndStyleEnum get_WndStyle() { }

	// RVA: 0x173F9C8 Offset: 0x173F9C8 VA: 0x173F9C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1740A50 Offset: 0x1740A50 VA: 0x1740A50 Slot: 69
	protected override void OnSetNavigationController() { }

	// RVA: 0x1740874 Offset: 0x1740874 VA: 0x1740874 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1742828 Offset: 0x1742828 VA: 0x1742828 Slot: 86
	protected virtual UIBigEvent_Template_MissionItemBaseController GenerateMissionItemController(Transform parent) { }

	// RVA: 0x174C0F0 Offset: 0x174C0F0 VA: 0x174C0F0
	private void RefreshView() { }

	// RVA: 0x174CDB8 Offset: 0x174CDB8 VA: 0x174CDB8
	protected void OnClickBtnClose() { }

	// RVA: 0x174226C Offset: 0x174226C VA: 0x174226C Slot: 87
	protected virtual void OnClickAllClaimedBtn() { }

	// RVA: 0x1742A54 Offset: 0x1742A54 VA: 0x1742A54 Slot: 88
	protected virtual void ReloadMissionList() { }

	// RVA: 0x174CE1C Offset: 0x174CE1C VA: 0x174CE1C Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x174CE94 Offset: 0x174CE94 VA: 0x174CE94 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x174CF78 Offset: 0x174CF78 VA: 0x174CF78 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x174D090 Offset: 0x174D090 VA: 0x174D090 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x17429FC Offset: 0x17429FC VA: 0x17429FC Slot: 89
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x174D114 Offset: 0x174D114 VA: 0x174D114 Slot: 82
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x174D11C Offset: 0x174D11C VA: 0x174D11C
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x174B9A4 Offset: 0x174B9A4 VA: 0x174B9A4 Slot: 84
	public void OnTemplateUIInit() { }

	// RVA: 0x174C164 Offset: 0x174C164 VA: 0x174C164
	private void FreshTokenInGame() { }

	// RVA: 0x17421B0 Offset: 0x17421B0 VA: 0x17421B0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x174D124 Offset: 0x174D124 VA: 0x174D124
	private void <OnTemplateUIInit>b__38_0() { }

	// RVA: 0x174D1BC Offset: 0x174D1BC VA: 0x174D1BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x174D1C4 Offset: 0x174D1C4 VA: 0x174D1C4
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x174D1CC Offset: 0x174D1CC VA: 0x174D1CC
	public void <>iFixBaseProxy_OnSetNavigationController() { }
}
