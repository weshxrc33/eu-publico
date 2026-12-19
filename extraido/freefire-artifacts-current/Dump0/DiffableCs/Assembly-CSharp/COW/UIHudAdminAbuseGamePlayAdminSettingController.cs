// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayAdminSettingController : UIHudAdminAbuseGamePlaySubPanelBase // TypeDefIndex: 15713
{

	// Fields
	private UIHudAdminAbuseGamePlayAdminSettingView m_View; // 0xB0
	private UIPopMenuSmallControler m_POISelectCtrl; // 0xB8
	private UIHudAdminAbuseGamePlayTargetSelectionController m_TargetSelectionCtrl; // 0xC0
	private List<JFABLAPKOBD> m_POISelectDataList; // 0xC8
	private List<IACLGAEILIF> m_PlaceNameDataList; // 0xD0
	private UIHudAdminAbuseGamePlayAdminSettingController.EAdminAbuseAppearStyle m_AppearStyle; // 0xD8
	private uint m_SelectedHotZoneID; // 0xDC
	private HMGPJFPFGNN m_SelectedPlayerID; // 0xE0
	private bool m_SelectionInitialized; // 0xF8

	// Properties
	public bool CanExecute { get; }

	// Methods

	// RVA: 0x1A6CF4C Offset: 0x1A6CF4C VA: 0x1A6CF4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1A6CFF8 Offset: 0x1A6CFF8 VA: 0x1A6CFF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1A6DB78 Offset: 0x1A6DB78 VA: 0x1A6DB78 Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1A6DE10 Offset: 0x1A6DE10 VA: 0x1A6DE10 Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1A6DF68 Offset: 0x1A6DF68 VA: 0x1A6DF68
	private void OnPOISelectBtnClick() { }

	// RVA: 0x1A6E170 Offset: 0x1A6E170 VA: 0x1A6E170
	private void OnHotzoneSelected(uint hotzoneID) { }

	// RVA: 0x1A6E2B4 Offset: 0x1A6E2B4 VA: 0x1A6E2B4
	private void OnTargetButtonClick() { }

	// RVA: 0x1A6E30C Offset: 0x1A6E30C VA: 0x1A6E30C
	private void ShowTargetSelection() { }

	// RVA: 0x1A6DE74 Offset: 0x1A6DE74 VA: 0x1A6DE74
	private void HideTargetSelection() { }

	// RVA: 0x1A6E6B4 Offset: 0x1A6E6B4 VA: 0x1A6E6B4
	private void OnTargetPlayerConfirmed(TargetSelectionPlayerData playerData) { }

	// RVA: 0x1A6E7F0 Offset: 0x1A6E7F0 VA: 0x1A6E7F0
	private void OnObserverBtnClick() { }

	// RVA: 0x1A6E8B0 Offset: 0x1A6E8B0 VA: 0x1A6E8B0
	private void OnPlayerBtnClick() { }

	// RVA: 0x1A6E968 Offset: 0x1A6E968 VA: 0x1A6E968
	private void OnAppearPOIBtnClick() { }

	// RVA: 0x1A6E9C8 Offset: 0x1A6E9C8 VA: 0x1A6E9C8
	private void OnAppearPlayerBtnClick() { }

	// RVA: 0x1A6EA28 Offset: 0x1A6EA28 VA: 0x1A6EA28
	private void OnAppearRandomBtnClick() { }

	// RVA: 0x1A6DCA8 Offset: 0x1A6DCA8 VA: 0x1A6DCA8
	private void RefreshSelectionVisibility() { }

	// RVA: 0x1A6EA88 Offset: 0x1A6EA88 VA: 0x1A6EA88
	private void GeneratePOISelectData() { }

	// RVA: 0x1A6D814 Offset: 0x1A6D814 VA: 0x1A6D814
	private List<JFABLAPKOBD> GetPOISelectDataList() { }

	// RVA: 0x1A6D8B0 Offset: 0x1A6D8B0 VA: 0x1A6D8B0
	private List<IACLGAEILIF> GetPlaceNameDataList() { }

	// RVA: 0x1A6DA60 Offset: 0x1A6DA60 VA: 0x1A6DA60
	private IACLGAEILIF GetPlaceNameData(uint hotzoneID) { }

	// RVA: 0x1A6EEC0 Offset: 0x1A6EEC0 VA: 0x1A6EEC0
	private void OnPOISelect(object data) { }

	// RVA: 0x1A6DDA8 Offset: 0x1A6DDA8 VA: 0x1A6DDA8
	private void RefreshPlayStyle() { }

	// RVA: 0x1A6EF80 Offset: 0x1A6EF80 VA: 0x1A6EF80
	public bool get_CanExecute() { }

	// RVA: 0x1A6F078 Offset: 0x1A6F078 VA: 0x1A6F078 Slot: 58
	public override bool OnConfirmExecute() { }

	// RVA: 0x1A6F4D0 Offset: 0x1A6F4D0 VA: 0x1A6F4D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1A6F54C Offset: 0x1A6F54C VA: 0x1A6F54C
	private bool <OnUIInit>b__11_0(JFABLAPKOBD data) { }

	// RVA: 0x1A6F584 Offset: 0x1A6F584 VA: 0x1A6F584
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1A6F58C Offset: 0x1A6F58C VA: 0x1A6F58C
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1A6F594 Offset: 0x1A6F594 VA: 0x1A6F594
	public void <>iFixBaseProxy_OnPanelHide() { }

	// RVA: 0x1A6F59C Offset: 0x1A6F59C VA: 0x1A6F59C
	public bool <>iFixBaseProxy_OnConfirmExecute() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EAdminAbuseAppearStyle // TypeDefIndex: 15710
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbuseGamePlayAdminSettingController.EAdminAbuseAppearStyle None = 0;
	public const UIHudAdminAbuseGamePlayAdminSettingController.EAdminAbuseAppearStyle POI = 1;
	public const UIHudAdminAbuseGamePlayAdminSettingController.EAdminAbuseAppearStyle Player = 2;
	public const UIHudAdminAbuseGamePlayAdminSettingController.EAdminAbuseAppearStyle Random = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 15711
{

	// Fields
	public uint hotzoneID; // 0x10

	// Methods

	// RVA: 0x1A6EEB8 Offset: 0x1A6EEB8 VA: 0x1A6EEB8
	public void .ctor() { }

	// RVA: 0x1A6F5A4 Offset: 0x1A6F5A4 VA: 0x1A6F5A4
	internal bool <GetPlaceNameData>b__0(IACLGAEILIF data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 15712
{

	// Fields
	public UIHudAdminAbuseGamePlayAdminSettingController <>4__this; // 0x10
	public IAJGDIEOLJG req; // 0x18

	// Methods

	// RVA: 0x1A6F4C8 Offset: 0x1A6F4C8 VA: 0x1A6F4C8
	public void .ctor() { }

	// RVA: 0x1A6F5C8 Offset: 0x1A6F5C8 VA: 0x1A6F5C8
	internal GDCEBPEOFIK <OnConfirmExecute>b__0() { }
}
