// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIClanLogoShowController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 13563
{

	// Fields
	private UIClanLogoShowView m_View; // 0xB0
	private UIModelClan m_ModelClan; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private Dictionary<uint, UIBadgeItemController> m_BadgeItemDic; // 0xC8
	private List<UIBadgeItemController> m_BadgeItemList; // 0xD0
	private UIClanEditController.FuntionType m_MyFunctionType; // 0xD8
	private uint m_CurrentSelectBadgeID; // 0xDC
	private uint m_CurrentUsingBadgeID; // 0xE0
	private ClanIconType m_BadgeType; // 0xE4
	private List<ClanBadgeItemInfo> m_BadegeItemInfoList; // 0xE8

	// Properties
	public uint CurrentSelectBadgeID { get; }

	// Methods

	// RVA: 0x606B4C8 Offset: 0x606B4C8 VA: 0x606B4C8
	public uint get_CurrentSelectBadgeID() { }

	// RVA: 0x606B520 Offset: 0x606B520 VA: 0x606B520 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x606BC48 Offset: 0x606BC48 VA: 0x606BC48
	public static ResourceID GetResourceID() { }

	// RVA: 0x606BB3C Offset: 0x606BB3C VA: 0x606BB3C
	private void SetInactiveState() { }

	// RVA: 0x606BCEC Offset: 0x606BCEC VA: 0x606BCEC
	public void SetFunctionType(UIClanEditController.FuntionType type) { }

	// RVA: 0x606BD4C Offset: 0x606BD4C VA: 0x606BD4C
	public void SetViewData(ClanIconType type) { }

	// RVA: 0x606C078 Offset: 0x606C078 VA: 0x606C078
	private void InitBadgeItemGrid() { }

	// RVA: 0x606C588 Offset: 0x606C588 VA: 0x606C588
	public void UpdateIconFrame() { }

	// RVA: 0x606C894 Offset: 0x606C894 VA: 0x606C894
	private void UpdateBadgeInfo(ClanBadgeItemInfo badgeInfo, ClanIconType type) { }

	// RVA: 0x606CD78 Offset: 0x606CD78 VA: 0x606CD78 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x606CDFC Offset: 0x606CDFC VA: 0x606CDFC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x606D2A4 Offset: 0x606D2A4 VA: 0x606D2A4
	public void RefreshBadgeInfo(uint selectBadgeID) { }

	// RVA: 0x606DDE4 Offset: 0x606DDE4 VA: 0x606DDE4
	private void RefreshBadgeInfoWhenCreating(uint badgeId) { }

	// RVA: 0x606DE60 Offset: 0x606DE60 VA: 0x606DE60
	private void OnRequestUpdateClanBadge() { }

	// RVA: 0x606D038 Offset: 0x606D038 VA: 0x606D038
	private void UpdateClanBadgeUsing(uint badgeId) { }

	// RVA: 0x606DF08 Offset: 0x606DF08 VA: 0x606DF08
	private void OnUnlockClanBadge() { }

	// RVA: 0x606D9F8 Offset: 0x606D9F8 VA: 0x606D9F8
	private void RefreshBadgeItemGrid() { }

	// RVA: 0x606BDE8 Offset: 0x606BDE8 VA: 0x606BDE8
	private void ProcessBadgeInfo() { }

	// RVA: 0x606B970 Offset: 0x606B970 VA: 0x606B970
	private string GetDefaultClanFrame() { }

	// RVA: 0x606DFF4 Offset: 0x606DFF4 VA: 0x606DFF4
	public void ResetGridSelect() { }

	// RVA: 0x606E13C Offset: 0x606E13C VA: 0x606E13C
	public void .ctor() { }

	// RVA: 0x606E248 Offset: 0x606E248 VA: 0x606E248
	public void <>iFixBaseProxy_OnUIInit() { }
}
