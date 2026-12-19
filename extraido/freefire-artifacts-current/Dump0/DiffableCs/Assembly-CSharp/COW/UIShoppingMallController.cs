// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIShoppingMallController : UICGPlayableNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 23477
{

	// Fields
	private UIShoppingMallView m_View; // 0x150
	private UIModelShoppingMall m_ModelShoppingMall; // 0x158
	private ShoppingMallScreenDesc m_ShoppingMallMainPageItem; // 0x160
	private UINewDownloadInfoController m_AnimDownloadCtrl; // 0x168
	private ResourceID m_AnimRes; // 0x170
	private bool m_CGReady; // 0x174
	private bool m_HasShow; // 0x175
	private bool m_PlayCGToVoidPreview; // 0x176
	private bool m_NeedResetTimer; // 0x177
	private bool m_IsLowestQuality; // 0x178
	private bool m_HadPlayCG; // 0x179
	public const string SHOW_ANIM_KEY = "ShowAnim_ShoppingMall_";

	// Methods

	// RVA: 0x3FDB81C Offset: 0x3FDB81C VA: 0x3FDB81C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FDB8C8 Offset: 0x3FDB8C8 VA: 0x3FDB8C8 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3FDB930 Offset: 0x3FDB930 VA: 0x3FDB930 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3FDB990 Offset: 0x3FDB990 VA: 0x3FDB990 Slot: 119
	protected override uint GetUINavigationPageType() { }

	// RVA: 0x3FDB9F0 Offset: 0x3FDB9F0 VA: 0x3FDB9F0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FDC3B0 Offset: 0x3FDC3B0 VA: 0x3FDC3B0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FDC414 Offset: 0x3FDC414 VA: 0x3FDC414 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3FDCE64 Offset: 0x3FDCE64 VA: 0x3FDCE64 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3FDC00C Offset: 0x3FDC00C VA: 0x3FDC00C
	private void RefreshShoppingMallItem() { }

	// RVA: 0x3FDCA34 Offset: 0x3FDCA34 VA: 0x3FDCA34
	private void RefreshMainPageView() { }

	// RVA: 0x3FDD6AC Offset: 0x3FDD6AC VA: 0x3FDD6AC Slot: 108
	protected override bool DelayPreview() { }

	// RVA: 0x3FDC684 Offset: 0x3FDC684 VA: 0x3FDC684
	private void InitIsLowestQuality() { }

	// RVA: 0x3FDC5B4 Offset: 0x3FDC5B4 VA: 0x3FDC5B4
	private void HideAllItem() { }

	// RVA: 0x3FDCEE4 Offset: 0x3FDCEE4 VA: 0x3FDCEE4
	private void ShowAvatarPerview(uint ItemId) { }

	// RVA: 0x3FDD01C Offset: 0x3FDD01C VA: 0x3FDD01C
	private void ShowChannelIcon(uint ChannelType) { }

	// RVA: 0x3FDD170 Offset: 0x3FDD170 VA: 0x3FDD170
	private void ShowTag(uint TagType, uint Discount) { }

	// RVA: 0x3FDD72C Offset: 0x3FDD72C VA: 0x3FDD72C
	private void TagClear() { }

	// RVA: 0x3FDD31C Offset: 0x3FDD31C VA: 0x3FDD31C
	private void ShowRareIcon(uint id, bool isShow) { }

	// RVA: 0x3FDD810 Offset: 0x3FDD810 VA: 0x3FDD810
	private void OnRightClickBtnClick() { }

	// RVA: 0x3FDD870 Offset: 0x3FDD870 VA: 0x3FDD870
	private void OnChannelBtnClick() { }

	// RVA: 0x3FDDB84 Offset: 0x3FDDB84 VA: 0x3FDDB84 Slot: 122
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3FDE170 Offset: 0x3FDE170 VA: 0x3FDE170 Slot: 123
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3FDBE84 Offset: 0x3FDBE84 VA: 0x3FDBE84
	private void InitShoppingMallItemTemplate() { }

	// RVA: 0x3FDE22C Offset: 0x3FDE22C VA: 0x3FDE22C
	private UIShoppingMallItemMaxController OpenShoppingMallItemMax() { }

	// RVA: 0x3FDE320 Offset: 0x3FDE320 VA: 0x3FDE320
	private UIShoppingMallItemNormalController OpenShoppingMallItemNormal() { }

	// RVA: 0x3FDE414 Offset: 0x3FDE414 VA: 0x3FDE414
	private UIShoppingMallItemMinController OpenShoppingMallItemMin() { }

	// RVA: 0x3FDC738 Offset: 0x3FDC738 VA: 0x3FDC738
	private void RefreshPlayCG() { }

	// RVA: 0x3FDE508 Offset: 0x3FDE508 VA: 0x3FDE508
	private void CGPlayAndHideUI() { }

	// RVA: 0x3FDE744 Offset: 0x3FDE744 VA: 0x3FDE744
	private void SetUIState(bool state) { }

	// RVA: 0x3FDE804 Offset: 0x3FDE804 VA: 0x3FDE804
	private void SetTopBarState(bool state) { }

	// RVA: 0x3FDE880 Offset: 0x3FDE880 VA: 0x3FDE880
	private void HidePreview() { }

	// RVA: 0x3FDE8F0 Offset: 0x3FDE8F0 VA: 0x3FDE8F0
	private void OnInterfaceMaskClick() { }

	// RVA: 0x3FDE950 Offset: 0x3FDE950 VA: 0x3FDE950
	private void CGFinishAndShowUI() { }

	// RVA: 0x3FDEADC Offset: 0x3FDEADC VA: 0x3FDEADC
	private void OnAnimOver() { }

	// RVA: 0x3FDDCBC Offset: 0x3FDDCBC VA: 0x3FDDCBC
	private void RefreshAnimPlayBtnView() { }

	// RVA: 0x3FDEB44 Offset: 0x3FDEB44 VA: 0x3FDEB44
	private void OnAnimPlayBtnClick() { }

	// RVA: 0x3FDEBC0 Offset: 0x3FDEBC0 VA: 0x3FDEBC0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3FDEBD0 Offset: 0x3FDEBD0 VA: 0x3FDEBD0
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x3FDEBD4 Offset: 0x3FDEBD4 VA: 0x3FDEBD4
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__35_1() { }

	[CompilerGenerated]
	// RVA: 0x3FDEBD8 Offset: 0x3FDEBD8 VA: 0x3FDEBD8
	private UITable2.IUITable2Item <InitShoppingMallItemTemplate>b__35_2() { }

	// RVA: 0x3FDEBDC Offset: 0x3FDEBDC VA: 0x3FDEBDC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FDEBE4 Offset: 0x3FDEBE4 VA: 0x3FDEBE4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3FDEBEC Offset: 0x3FDEBEC VA: 0x3FDEBEC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3FDEBF4 Offset: 0x3FDEBF4 VA: 0x3FDEBF4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3FDEBFC Offset: 0x3FDEBFC VA: 0x3FDEBFC
	public bool <>iFixBaseProxy_DelayPreview() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ShoppingMallItemTemplateType // TypeDefIndex: 23475
{

	// Fields
	public int value__; // 0x0
	public const UIShoppingMallController.ShoppingMallItemTemplateType ShoppingMallItemMax = 1;
	public const UIShoppingMallController.ShoppingMallItemTemplateType ShoppingMallItemNormal = 2;
	public const UIShoppingMallController.ShoppingMallItemTemplateType ShoppingMallItemMin = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 23476
{

	// Fields
	public UIShoppingMallController <>4__this; // 0x10
	public List<ResourceID> resList; // 0x18

	// Methods

	// RVA: 0x3FDEB3C Offset: 0x3FDEB3C VA: 0x3FDEB3C
	public void .ctor() { }

	// RVA: 0x3FDEC04 Offset: 0x3FDEC04 VA: 0x3FDEC04
	internal void <RefreshAnimPlayBtnView>b__0() { }
}
