// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanPrivilegeClaimWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 13565
{

	// Fields
	private UIClanPrivilegeClaimWindowView m_View; // 0xF0
	private UIClanPrivilegeSharePreviewController m_SharePreviewCtrl; // 0xF8
	private UIBaseProfileInfoController m_BaseProfile; // 0x100
	private UIModelClan m_ModelClan; // 0x108
	private UIModelClanTrend m_ModelClanTrend; // 0x110
	private UIModelCollection m_ModelCollection; // 0x118
	private ulong m_SponsorId; // 0x120
	private float m_UpPos; // 0x128
	private float m_CenterPos; // 0x12C
	private bool m_IsTodayNotShowBtnSelected; // 0x130

	// Methods

	// RVA: 0x619D27C Offset: 0x619D27C VA: 0x619D27C
	public static ResourceID GetResourceID() { }

	// RVA: 0x619D320 Offset: 0x619D320 VA: 0x619D320 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x619D8C8 Offset: 0x619D8C8 VA: 0x619D8C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x619D9B4 Offset: 0x619D9B4 VA: 0x619D9B4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x619DB18 Offset: 0x619DB18 VA: 0x619DB18 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x619DB6C Offset: 0x619DB6C VA: 0x619DB6C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x619DC50 Offset: 0x619DC50 VA: 0x619DC50 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x619DF24 Offset: 0x619DF24 VA: 0x619DF24 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x619DFA8 Offset: 0x619DFA8 VA: 0x619DFA8
	private void OnShareBtnClick() { }

	// RVA: 0x619E204 Offset: 0x619E204 VA: 0x619E204
	private void OnShare() { }

	// RVA: 0x619E358 Offset: 0x619E358 VA: 0x619E358
	private void OnEquipBtnClick() { }

	// RVA: 0x619E3B8 Offset: 0x619E3B8 VA: 0x619E3B8
	private void OnClaimBtnClick() { }

	// RVA: 0x619E5A4 Offset: 0x619E5A4 VA: 0x619E5A4
	private void OnDontShowBtnClick() { }

	// RVA: 0x619DE38 Offset: 0x619DE38 VA: 0x619DE38
	private void InitView() { }

	// RVA: 0x619ED98 Offset: 0x619ED98 VA: 0x619ED98
	private void RefreshSponsorContainer() { }

	// RVA: 0x619E614 Offset: 0x619E614 VA: 0x619E614
	private void PreLoadShareCDN() { }

	// RVA: 0x619E720 Offset: 0x619E720 VA: 0x619E720
	private void RefreshCDN() { }

	// RVA: 0x619DDD0 Offset: 0x619DDD0 VA: 0x619DDD0
	private void RefreshButtonView(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x619EEC4 Offset: 0x619EEC4 VA: 0x619EEC4
	private void RefreshClaimedBtn() { }

	// RVA: 0x619F15C Offset: 0x619F15C VA: 0x619F15C
	private void RefreshEquipmentBtn() { }

	// RVA: 0x619E7F4 Offset: 0x619E7F4 VA: 0x619E7F4
	private void RefreshClanName() { }

	// RVA: 0x619E898 Offset: 0x619E898 VA: 0x619E898
	private void RefreshBaseProfileInfo() { }

	// RVA: 0x619F45C Offset: 0x619F45C VA: 0x619F45C
	private void OnHeadClick() { }

	// RVA: 0x619F274 Offset: 0x619F274 VA: 0x619F274
	private void RefreshRoleTag(ClanMember memberInfo) { }

	// RVA: 0x619EAF4 Offset: 0x619EAF4 VA: 0x619EAF4
	private void RefreshHighLightTag() { }

	// RVA: 0x619F67C Offset: 0x619F67C VA: 0x619F67C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x619F690 Offset: 0x619F690 VA: 0x619F690
	private bool <RefreshHighLightTag>b__34_0(ClanHighLightInfo x) { }

	// RVA: 0x619F6B4 Offset: 0x619F6B4 VA: 0x619F6B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x619F6BC Offset: 0x619F6BC VA: 0x619F6BC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x619F6C4 Offset: 0x619F6C4 VA: 0x619F6C4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x619F6CC Offset: 0x619F6CC VA: 0x619F6CC
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x619F6D4 Offset: 0x619F6D4 VA: 0x619F6D4
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
