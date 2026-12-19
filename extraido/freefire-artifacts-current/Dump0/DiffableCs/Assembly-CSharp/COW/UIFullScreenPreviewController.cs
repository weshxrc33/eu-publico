// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIFullScreenPreviewController : UIPreviewPopUpWindowController // TypeDefIndex: 20523
{

	// Fields
	private UIFullScreenPreviewView m_View; // 0x118
	private uint m_ItemID; // 0x120
	private BaseItemInfo m_ItemInfo; // 0x128
	private UIModelCDNAd m_ModelCDNAd; // 0x130
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0x138
	private List<AdvertDesc> adList; // 0x140
	private const int DEFAULT = 1;
	private const int PET = 2;
	private const int WEAPON = 3;
	private GameObject m_BGEffectForEvoGunVer1; // 0x148
	private GameObject m_BGEffectForEvoGunVer2; // 0x150
	private GameObject m_BGEffectForItemConfig; // 0x158
	private UIPopupWindowTopBtnController m_PopClose; // 0x160

	// Methods

	// RVA: 0x30F3988 Offset: 0x30F3988 VA: 0x30F3988
	public static ResourceID GetResourceID() { }

	// RVA: 0x30F3A34 Offset: 0x30F3A34 VA: 0x30F3A34 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x30F3A94 Offset: 0x30F3A94 VA: 0x30F3A94 Slot: 94
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x30F3AFC Offset: 0x30F3AFC VA: 0x30F3AFC Slot: 97
	protected override bool NeedForceBGBlur() { }

	// RVA: 0x30F3B5C Offset: 0x30F3B5C VA: 0x30F3B5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30F4024 Offset: 0x30F4024 VA: 0x30F4024 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x30F40F4 Offset: 0x30F40F4 VA: 0x30F40F4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x30F43C8 Offset: 0x30F43C8 VA: 0x30F43C8 Slot: 76
	public override void OnNavigationClosed() { }

	// RVA: 0x30F4438 Offset: 0x30F4438 VA: 0x30F4438
	private void RefreshBgDuringWeaponAnim(bool show) { }

	// RVA: 0x30F44DC Offset: 0x30F44DC VA: 0x30F44DC
	private void RefreshBG() { }

	// RVA: 0x30F4DA8 Offset: 0x30F4DA8 VA: 0x30F4DA8
	private void DestroyBgEffect() { }

	// RVA: 0x30F5108 Offset: 0x30F5108 VA: 0x30F5108 Slot: 113
	public virtual void SetPreviewInfo(uint itemID, BaseItemInfo itemInfo, bool needAddLobbyCloth = false) { }

	// RVA: 0x30F5458 Offset: 0x30F5458 VA: 0x30F5458
	private void OnShareBtnClick() { }

	// RVA: 0x30F55E4 Offset: 0x30F55E4 VA: 0x30F55E4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x30F5710 Offset: 0x30F5710 VA: 0x30F5710 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x30F525C Offset: 0x30F525C VA: 0x30F525C
	private void TryPreDownloadNB2Bg() { }

	// RVA: 0x30F57E4 Offset: 0x30F57E4 VA: 0x30F57E4
	public void SetPreviewVideoInfo(uint itemID) { }

	// RVA: 0x30F5B40 Offset: 0x30F5B40 VA: 0x30F5B40
	public void SetNewBieStoreGotoBtnState(bool isActive) { }

	// RVA: 0x30F5C5C Offset: 0x30F5C5C VA: 0x30F5C5C
	public void SetBundleSelect(int index) { }

	// RVA: 0x30F5D40 Offset: 0x30F5D40 VA: 0x30F5D40 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x30F4FB0 Offset: 0x30F4FB0 VA: 0x30F4FB0
	private string GetCDNBgURLByType(uint itemID, out uint endTime) { }

	// RVA: 0x30F5E0C Offset: 0x30F5E0C VA: 0x30F5E0C
	private AdvertDesc GetAdvertDescByType(int type) { }

	// RVA: 0x30F5F58 Offset: 0x30F5F58 VA: 0x30F5F58 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x30F5FB8 Offset: 0x30F5FB8 VA: 0x30F5FB8 Slot: 111
	protected override void OnPopupWindowListChanged(bool isShow) { }

	// RVA: 0x30F60E0 Offset: 0x30F60E0 VA: 0x30F60E0
	public void .ctor() { }

	// RVA: 0x30F60E8 Offset: 0x30F60E8 VA: 0x30F60E8
	public bool <>iFixBaseProxy_NeedForceBGBlur() { }

	// RVA: 0x30F60F0 Offset: 0x30F60F0 VA: 0x30F60F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30F60F8 Offset: 0x30F60F8 VA: 0x30F60F8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x30F6100 Offset: 0x30F6100 VA: 0x30F6100
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x30F6108 Offset: 0x30F6108 VA: 0x30F6108
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x30F6110 Offset: 0x30F6110 VA: 0x30F6110
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x30F6118 Offset: 0x30F6118 VA: 0x30F6118
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x30F6120 Offset: 0x30F6120 VA: 0x30F6120
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x30F6128 Offset: 0x30F6128 VA: 0x30F6128
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x30F6130 Offset: 0x30F6130 VA: 0x30F6130
	public void <>iFixBaseProxy_OnPopupWindowListChanged(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 20522
{

	// Fields
	public int type; // 0x10

	// Methods

	// RVA: 0x30F5F50 Offset: 0x30F5F50 VA: 0x30F5F50
	public void .ctor() { }

	// RVA: 0x30F6138 Offset: 0x30F6138 VA: 0x30F6138
	internal bool <GetAdvertDescByType>b__0(AdvertDesc ad) { }
}
