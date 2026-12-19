// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMVPIngameSignShowController : UIBaseController, IEasyList // TypeDefIndex: 22780
{

	// Fields
	private UIMVPIngameSignShowView m_View; // 0xB0
	private readonly List<BaseItemInfo> m_ItemList; // 0xB8
	private BaseItemInfo m_SelectedItem; // 0xC0
	private const string FallbackDefaultHeadSignDescKey = "T_55_Y_HEADSIGN_D";
	private const uint FallbackDefaultHeadSignItemId = 282593166;
	private BaseItemInfo m_DefaultHeadSignItem; // 0xC8

	// Methods

	// RVA: 0x3C55B08 Offset: 0x3C55B08 VA: 0x3C55B08
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C55BBC Offset: 0x3C55BBC VA: 0x3C55BBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C562D4 Offset: 0x3C562D4 VA: 0x3C562D4
	private void OnCollectionUpdate() { }

	// RVA: 0x3C5635C Offset: 0x3C5635C VA: 0x3C5635C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C55E7C Offset: 0x3C55E7C VA: 0x3C55E7C
	public void RefreshList() { }

	// RVA: 0x3C567A4 Offset: 0x3C567A4 VA: 0x3C567A4
	private BaseItemInfo FindItemToSelect(uint previousSelectedId) { }

	// RVA: 0x3C56920 Offset: 0x3C56920 VA: 0x3C56920
	private BaseItemInfo FindItemById(uint itemId) { }

	// RVA: 0x3C564D8 Offset: 0x3C564D8 VA: 0x3C564D8
	private void WireItemButtons() { }

	// RVA: 0x3C56A2C Offset: 0x3C56A2C VA: 0x3C56A2C
	private static void SetHeadSignItemData(UIStandardItemMAXBController ctrl, uint itemId) { }

	// RVA: 0x3C568A4 Offset: 0x3C568A4 VA: 0x3C568A4
	private void SelectItem(BaseItemInfo item) { }

	// RVA: 0x3C56E34 Offset: 0x3C56E34 VA: 0x3C56E34
	private void RefreshItemStates() { }

	// RVA: 0x3C573B0 Offset: 0x3C573B0 VA: 0x3C573B0
	private uint GetEquippedItemId() { }

	// RVA: 0x3C57010 Offset: 0x3C57010 VA: 0x3C57010
	private void RefreshInfoPanel(BaseItemInfo item) { }

	// RVA: 0x3C56CE0 Offset: 0x3C56CE0 VA: 0x3C56CE0
	private uint GetLeftExpireTime(BaseItemInfo item) { }

	// RVA: 0x3C575F4 Offset: 0x3C575F4 VA: 0x3C575F4
	private bool IsDefaultHeadSign(BaseItemInfo item) { }

	// RVA: 0x3C563C0 Offset: 0x3C563C0 VA: 0x3C563C0
	private BaseItemInfo CreateDefaultHeadSignItem(UIModelCollection collectionModel) { }

	// RVA: 0x3C574AC Offset: 0x3C574AC VA: 0x3C574AC
	private void RefreshDisplayState(BaseItemInfo item) { }

	// RVA: 0x3C5767C Offset: 0x3C5767C VA: 0x3C5767C
	private void OnDisplayBtnClick() { }

	// RVA: 0x3C577AC Offset: 0x3C577AC VA: 0x3C577AC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3C5788C Offset: 0x3C5788C VA: 0x3C5788C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3C578FC Offset: 0x3C578FC VA: 0x3C578FC
	public void .ctor() { }

	// RVA: 0x3C579B4 Offset: 0x3C579B4 VA: 0x3C579B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C579BC Offset: 0x3C579BC VA: 0x3C579BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 22778
{

	// Fields
	public BaseItemInfo item; // 0x10
	public UIMVPIngameSignShowController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C56A24 Offset: 0x3C56A24 VA: 0x3C56A24
	public void .ctor() { }

	// RVA: 0x3C579C4 Offset: 0x3C579C4 VA: 0x3C579C4
	internal void <WireItemButtons>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 22779
{

	// Fields
	public BaseItemView2 itemView; // 0x10
	public UISprite itemIcon; // 0x18

	// Methods

	// RVA: 0x3C56E2C Offset: 0x3C56E2C VA: 0x3C56E2C
	public void .ctor() { }

	// RVA: 0x3C579E4 Offset: 0x3C579E4 VA: 0x3C579E4
	internal void <SetHeadSignItemData>b__0() { }
}
