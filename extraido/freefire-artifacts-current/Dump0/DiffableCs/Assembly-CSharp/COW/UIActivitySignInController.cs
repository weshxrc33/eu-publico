// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivitySignInController : UIActivityBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15417
{

	// Fields
	private UIActivitySignInView m_View; // 0xB0
	private const int MaxItemPerLine = 6;
	private const int BigAwardDayIndex = 4;
	private List<UIAnnouncementRewardItemController> m_ItemList; // 0xB8
	private int m_lastSignedIndex; // 0xC0
	private Transform[] m_ItemContainerList; // 0xC8
	private UITaskController m_ParentCtrl; // 0xD0

	// Methods

	// RVA: 0x1995DCC Offset: 0x1995DCC VA: 0x1995DCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1995E70 Offset: 0x1995E70 VA: 0x1995E70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1996424 Offset: 0x1996424 VA: 0x1996424 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1996674 Offset: 0x1996674 VA: 0x1996674 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1996730 Offset: 0x1996730 VA: 0x1996730
	private void ClearItem() { }

	// RVA: 0x1996920 Offset: 0x1996920 VA: 0x1996920
	private void RefreshList() { }

	// RVA: 0x1996C64 Offset: 0x1996C64 VA: 0x1996C64
	private void RefreshSignDesc() { }

	// RVA: 0x1996EFC Offset: 0x1996EFC VA: 0x1996EFC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1996FC4 Offset: 0x1996FC4 VA: 0x1996FC4
	private void AutoSignIn() { }

	// RVA: 0x19971A4 Offset: 0x19971A4 VA: 0x19971A4
	private void OnMembershipSignInBtnClick() { }

	// RVA: 0x199731C Offset: 0x199731C VA: 0x199731C Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19973A0 Offset: 0x19973A0 VA: 0x19973A0
	public void .ctor() { }

	// RVA: 0x1997434 Offset: 0x1997434 VA: 0x1997434
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x199743C Offset: 0x199743C VA: 0x199743C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1997444 Offset: 0x1997444 VA: 0x1997444
	public void <>iFixBaseProxy_OnUIDestory() { }
}
