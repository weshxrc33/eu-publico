// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIIPCollabBottomTabItemController : UIBaseController // TypeDefIndex: 17199
{

	// Fields
	private uint m_IPCollabID; // 0xAC
	private int m_OwnNumber; // 0xB0
	private int m_TotalNumber; // 0xB4
	private EIPCollabItemType m_ItemType; // 0xB8
	private CollabDesc m_CollabDesc; // 0xC0
	private UIIPCollabBottomTabItemView m_View; // 0xC8
	private UIModelInventory m_UIModelInventory; // 0xD0
	private GameObject m_AllOwnVFX; // 0xD8
	private string m_AllOwnVFXName; // 0xE0
	private GameObject m_SelectVFX; // 0xE8
	private string m_SelectVFXName; // 0xF0
	private static Color32 m_SelectColor; // 0x0
	private static Color32 m_UnSelectColor; // 0x4
	private static Color32 m_DefaultLineColor; // 0x8

	// Methods

	// RVA: 0x21340C8 Offset: 0x21340C8 VA: 0x21340C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x213417C Offset: 0x213417C VA: 0x213417C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2134408 Offset: 0x2134408 VA: 0x2134408
	public void SetItemType(EIPCollabItemType itemType) { }

	// RVA: 0x2134470 Offset: 0x2134470 VA: 0x2134470
	public bool SetDataAndCheckShowState(uint IPCollabID) { }

	// RVA: 0x2134860 Offset: 0x2134860 VA: 0x2134860
	private void RefreshLabel(int ownNumber, int totalNumber) { }

	// RVA: 0x2134AA0 Offset: 0x2134AA0 VA: 0x2134AA0
	private void RefreshBg(bool isAllOwn) { }

	// RVA: 0x21352F0 Offset: 0x21352F0 VA: 0x21352F0
	private void RefreshLineColor() { }

	// RVA: 0x2135498 Offset: 0x2135498 VA: 0x2135498
	private void OnClickBtn() { }

	// RVA: 0x2135858 Offset: 0x2135858 VA: 0x2135858
	public void RefreshSelect(bool isSelect) { }

	// RVA: 0x21350EC Offset: 0x21350EC VA: 0x21350EC
	private void RefreshRedPoint() { }

	// RVA: 0x2135F60 Offset: 0x2135F60 VA: 0x2135F60 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2135FC4 Offset: 0x2135FC4 VA: 0x2135FC4
	public void .ctor() { }

	// RVA: 0x213608C Offset: 0x213608C VA: 0x213608C
	private static void .cctor() { }

	// RVA: 0x2136104 Offset: 0x2136104 VA: 0x2136104
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x213610C Offset: 0x213610C VA: 0x213610C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
