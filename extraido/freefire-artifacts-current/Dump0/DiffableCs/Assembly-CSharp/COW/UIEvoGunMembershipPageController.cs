// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunMembershipPageController : UIPaymentController.PaymentTabContentController, IUIModelDataChangeObserver // TypeDefIndex: 20443
{

	// Fields
	private UIEvoGunMembershipPageView m_View; // 0xB0
	private Vector3 PrivilegeItemSize; // 0xB8
	private UITable2.Margin PrivilegeItemOddMargin; // 0xC8
	private UITable2.Margin PrivilegeItemEvenMargin; // 0xD0
	private EVipCard.MembershipRebateType m_CurrentEvoPassType; // 0xD8
	private ClientEvoPassData m_CurrentEvoPassData; // 0xE0
	private UIModelEvoPass m_ModelEvoPass; // 0xE8
	private Dictionary<uint, Transform> m_EvoPassType2TransDic; // 0xF0
	private Dictionary<uint, UIEvoPassTypeBtnController> m_EvoPassType2BtnDic; // 0xF8
	private UIEvoGunMembershipPagePrivilegeGunItemController m_BigAwardItem; // 0x100
	public bool ChooseSubscription; // 0x108
	private EVipCard.MembershipRebateType m_SubscribeType; // 0x10C
	private bool m_HasInitToggleBtn; // 0x110

	// Methods

	// RVA: 0x309A248 Offset: 0x309A248 VA: 0x309A248
	public static ResourceID GetResourceID() { }

	// RVA: 0x309A2F4 Offset: 0x309A2F4 VA: 0x309A2F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x309AA34 Offset: 0x309AA34 VA: 0x309AA34
	private void ApplyOutOfServiceLockdown() { }

	// RVA: 0x309ABC4 Offset: 0x309ABC4 VA: 0x309ABC4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x309AC5C Offset: 0x309AC5C VA: 0x309AC5C
	private void OnSubscribeCheckBoxBtnClick() { }

	// RVA: 0x309B058 Offset: 0x309B058 VA: 0x309B058
	private void OnEvoPassRuleBtnClick() { }

	// RVA: 0x309B190 Offset: 0x309B190 VA: 0x309B190
	private void OnSubscibeRuleBtnClick() { }

	// RVA: 0x309B500 Offset: 0x309B500 VA: 0x309B500
	private void OnPurchaseBtnClick() { }

	// RVA: 0x309BAEC Offset: 0x309BAEC VA: 0x309BAEC
	private void OnPurchaseWndOpen() { }

	// RVA: 0x309BD84 Offset: 0x309BD84 VA: 0x309BD84
	private void OnChooseEvoPassType(uint type) { }

	// RVA: 0x309A988 Offset: 0x309A988 VA: 0x309A988
	private void RequestData() { }

	// RVA: 0x309A7A4 Offset: 0x309A7A4 VA: 0x309A7A4
	private void InitView() { }

	// RVA: 0x309A8A8 Offset: 0x309A8A8 VA: 0x309A8A8
	private void InitTemplate() { }

	// RVA: 0x309C5DC Offset: 0x309C5DC VA: 0x309C5DC
	private void RefreshEvoPassAwardList() { }

	// RVA: 0x309C874 Offset: 0x309C874 VA: 0x309C874
	private void OnPurchaseSuccess() { }

	// RVA: 0x309B988 Offset: 0x309B988 VA: 0x309B988
	private void GotoSubscription() { }

	// RVA: 0x309C994 Offset: 0x309C994 VA: 0x309C994
	private void RefreshEvoPassTypeBtn() { }

	// RVA: 0x309BE28 Offset: 0x309BE28 VA: 0x309BE28
	private void RefreshSelectedEvoPassType() { }

	// RVA: 0x309AE70 Offset: 0x309AE70 VA: 0x309AE70
	private void RefreshFirstSubscribeBonus() { }

	// RVA: 0x309CD68 Offset: 0x309CD68 VA: 0x309CD68
	private void ClearAllPurchaseState() { }

	// RVA: 0x309CE80 Offset: 0x309CE80 VA: 0x309CE80 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x309D084 Offset: 0x309D084 VA: 0x309D084 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x309D378 Offset: 0x309D378 VA: 0x309D378 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x309D404 Offset: 0x309D404 VA: 0x309D404
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x309D588 Offset: 0x309D588 VA: 0x309D588
	private UITable2.IUITable2Item <InitTemplate>b__25_0() { }

	// RVA: 0x309D63C Offset: 0x309D63C VA: 0x309D63C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x309D644 Offset: 0x309D644 VA: 0x309D644
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x309D64C Offset: 0x309D64C VA: 0x309D64C
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EvoGunMembershipPagePrivilegeType // TypeDefIndex: 20442
{

	// Fields
	public int value__; // 0x0
	public const UIEvoGunMembershipPageController.EvoGunMembershipPagePrivilegeType None = 0;
	public const UIEvoGunMembershipPageController.EvoGunMembershipPagePrivilegeType Gun = 1;
	public const UIEvoGunMembershipPageController.EvoGunMembershipPagePrivilegeType Normal = 2;
}
