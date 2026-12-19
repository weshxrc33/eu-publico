// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopTabItemController : UIBaseController // TypeDefIndex: 16545
{

	// Fields
	private UIDrawShopTabItemView m_View; // 0xB0
	private UIModelDrawShop m_ModelDrawShop; // 0xB8
	private UIModelDrawShop.DrawShopContentDataBase m_ContentData; // 0xC0
	private int m_TabIndex; // 0xC8
	private bool m_IsSelected; // 0xCC
	private bool m_HasSelectedCDN; // 0xCD
	private string m_SelectedCDNUrl; // 0xD0
	private GameObject m_HighlightVFX; // 0xD8
	private GameObject m_SpecialVFX; // 0xE0
	[HideInInspector]
	public ulong startTime; // 0xE8
	[HideInInspector]
	public int pageDetentionTime; // 0xF0

	// Methods

	// RVA: 0x1E144E4 Offset: 0x1E144E4 VA: 0x1E144E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E14590 Offset: 0x1E14590 VA: 0x1E14590 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E14814 Offset: 0x1E14814 VA: 0x1E14814 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E149F8 Offset: 0x1E149F8 VA: 0x1E149F8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1E14CE4 Offset: 0x1E14CE4 VA: 0x1E14CE4
	public void SetViewData(int tabIndex, UIModelDrawShop.DrawShopContentDataBase contentData) { }

	// RVA: 0x1E15A6C Offset: 0x1E15A6C VA: 0x1E15A6C
	public void SetSelectedState(bool isSelected, bool forceRefresh = false) { }

	// RVA: 0x1E15F64 Offset: 0x1E15F64 VA: 0x1E15F64
	public void RefreshUI() { }

	// RVA: 0x1E15FCC Offset: 0x1E15FCC VA: 0x1E15FCC
	public void OnDrawShopShow() { }

	// RVA: 0x1E16070 Offset: 0x1E16070 VA: 0x1E16070
	public void OnDrawShopHide() { }

	// RVA: 0x1E16170 Offset: 0x1E16170 VA: 0x1E16170
	public void EnableHighlightVFX() { }

	// RVA: 0x1E161E8 Offset: 0x1E161E8 VA: 0x1E161E8
	public uint GetChestId() { }

	// RVA: 0x1E16258 Offset: 0x1E16258 VA: 0x1E16258
	public int GetTabIndex() { }

	// RVA: 0x1E14DD8 Offset: 0x1E14DD8 VA: 0x1E14DD8
	private void InitCDNTex() { }

	// RVA: 0x1E15054 Offset: 0x1E15054 VA: 0x1E15054
	private void InitSelectedTex() { }

	// RVA: 0x1E15468 Offset: 0x1E15468 VA: 0x1E15468
	private void RefreshPrimeState() { }

	// RVA: 0x1E157E8 Offset: 0x1E157E8 VA: 0x1E157E8
	private void UpdateSelectedVisuals() { }

	// RVA: 0x1E15D24 Offset: 0x1E15D24 VA: 0x1E15D24
	private void UpdateSelectedTexVisuals() { }

	// RVA: 0x1E15BD8 Offset: 0x1E15BD8 VA: 0x1E15BD8
	private void PlaySelectionAnimation(bool isSelected) { }

	// RVA: 0x1E156D4 Offset: 0x1E156D4 VA: 0x1E156D4
	private void RefreshNewIndicator() { }

	// RVA: 0x1E155E4 Offset: 0x1E155E4 VA: 0x1E155E4
	private void RefreshDiscountTag() { }

	// RVA: 0x1E162B8 Offset: 0x1E162B8 VA: 0x1E162B8
	private void OnTabButtonClick() { }

	// RVA: 0x1E14B64 Offset: 0x1E14B64 VA: 0x1E14B64
	private void DestroyVFX() { }

	// RVA: 0x1E163E4 Offset: 0x1E163E4 VA: 0x1E163E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E1646C Offset: 0x1E1646C VA: 0x1E1646C
	private void <InitCDNTex>b__23_0() { }

	// RVA: 0x1E16504 Offset: 0x1E16504 VA: 0x1E16504
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E1650C Offset: 0x1E1650C VA: 0x1E1650C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1E16514 Offset: 0x1E16514 VA: 0x1E16514
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 16544
{

	// Fields
	public UIDrawShopTabItemController <>4__this; // 0x10
	public string cdnUrl; // 0x18

	// Methods

	// RVA: 0x1E162B0 Offset: 0x1E162B0 VA: 0x1E162B0
	public void .ctor() { }

	// RVA: 0x1E1651C Offset: 0x1E1651C VA: 0x1E1651C
	internal void <InitSelectedTex>b__0() { }
}
