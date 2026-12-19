// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITakePhotoFilterController : UIBaseController // TypeDefIndex: 23525
{

	// Fields
	private UITakePhotoFilterView m_View; // 0xB0
	private PostEffectManager PostEffectMgr; // 0xB8
	private List<PhotoFilterSettingDesc> PhotoFilterSettingDatas; // 0xC0
	private List<PhotoFilterSettingDesc> m_FilterDatas; // 0xC8
	private List<PhotoFilterSettingDesc> m_AllFxDatas; // 0xD0
	private List<UITakePhotoFilterController.FxSlot> m_FxSlots; // 0xD8
	private List<PhotoFilterSettingDesc> m_FxDatas; // 0xE0
	private List<UITakePhotoFilterItemController> m_FilterItems; // 0xE8
	private List<UITakePhotoFilterItemController> m_FxItems; // 0xF0
	public PhotoFilterSettingDesc CurData; // 0xF8
	public PhotoFilterSettingDesc CurFxData; // 0x100
	private int m_CurFxSlotIndex; // 0x108
	private UIClickMask m_ClickMask; // 0x110
	private UIModelTakePhoto m_ModelTakePhoto; // 0x118
	private UIBaseNavigationController m_NavCtrl; // 0x120
	private Camera m_TargetCamera; // 0x128
	private UIHudCameraInGameController m_InGameCameraController; // 0x130
	private GameObject m_LensFlareGO; // 0x138
	private bool m_savedFlareLayerEnabled; // 0x140
	private FlareLayer m_FlareLayer; // 0x148
	private PhotoFXPlayer m_FxPlayer; // 0x150
	private EPhotoSettingType m_CurTab; // 0x158
	private bool m_closedByUIClose; // 0x15C
	private PostEffectProfile m_ColorGradingBackupProfile; // 0x160
	private bool m_BackupColorGradingEnable; // 0x168
	private int m_BackupUltraMask; // 0x16C
	private int m_BackupLowMask; // 0x170
	private int m_BackupLowestMask; // 0x174

	// Methods

	// RVA: 0x4002ED0 Offset: 0x4002ED0 VA: 0x4002ED0
	public static ResourceID GetResourceID() { }

	// RVA: 0x4002F84 Offset: 0x4002F84 VA: 0x4002F84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4004A6C Offset: 0x4004A6C VA: 0x4004A6C
	public int GetCurFilterId() { }

	// RVA: 0x3FF9F94 Offset: 0x3FF9F94 VA: 0x3FF9F94
	public int GetCurFilterPrimaryId() { }

	// RVA: 0x3FFA004 Offset: 0x3FFA004 VA: 0x3FFA004
	public int GetCurFxPrimaryId() { }

	// RVA: 0x4004C04 Offset: 0x4004C04 VA: 0x4004C04 Slot: 40
	public override void Hide() { }

	// RVA: 0x4004D68 Offset: 0x4004D68 VA: 0x4004D68 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x4004F2C Offset: 0x4004F2C VA: 0x4004F2C Slot: 39
	public override void Show() { }

	// RVA: 0x3FFB6FC Offset: 0x3FFB6FC VA: 0x3FFB6FC
	public void AddMaskRegion(UIWidget region) { }

	// RVA: 0x3FFB5A8 Offset: 0x3FFB5A8 VA: 0x3FFB5A8
	public void SetCamera(Camera targetCamera) { }

	// RVA: 0x4005104 Offset: 0x4005104 VA: 0x4005104
	public void SetInGameCameraController(UIHudCameraInGameController controller) { }

	// RVA: 0x4003330 Offset: 0x4003330 VA: 0x4003330
	private void InitItems() { }

	// RVA: 0x4004ADC Offset: 0x4004ADC VA: 0x4004ADC
	private static bool IsNoneFx(PhotoFilterSettingDesc data) { }

	// RVA: 0x4005580 Offset: 0x4005580 VA: 0x4005580
	private bool HasAvailableFx() { }

	// RVA: 0x40056D8 Offset: 0x40056D8 VA: 0x40056D8
	private int GetFxSlotIndex(PhotoFilterSettingDesc data) { }

	// RVA: 0x4005834 Offset: 0x4005834 VA: 0x4005834
	private PhotoFilterSettingDesc GetFxDataByContext(UITakePhotoFilterController.FxSlot slot) { }

	// RVA: 0x4004B40 Offset: 0x4004B40 VA: 0x4004B40
	private int GetCurrentFxCacheId() { }

	// RVA: 0x40059DC Offset: 0x40059DC VA: 0x40059DC
	private void PlayFx(PhotoFilterSettingDesc data) { }

	// RVA: 0x3FF7FF4 Offset: 0x3FF7FF4 VA: 0x3FF7FF4
	public static string GetFilterTitleLocKey() { }

	// RVA: 0x4004858 Offset: 0x4004858 VA: 0x4004858
	private void RefreshTabBar() { }

	// RVA: 0x4005A80 Offset: 0x4005A80 VA: 0x4005A80
	private void OnTabClick(EPhotoSettingType tab) { }

	// RVA: 0x4005CC8 Offset: 0x4005CC8 VA: 0x4005CC8
	public void OnItemBtnClickExternal(int id) { }

	// RVA: 0x4005DF4 Offset: 0x4005DF4 VA: 0x4005DF4
	public void OnItemBtnClick(PhotoFilterSettingDesc data) { }

	// RVA: 0x4006088 Offset: 0x4006088 VA: 0x4006088
	private void OnFilterItemClick(PhotoFilterSettingDesc data) { }

	// RVA: 0x4006478 Offset: 0x4006478 VA: 0x4006478
	private void ApplyProfileFilter(ColorGrading.FilterType filterType) { }

	// RVA: 0x4006EC0 Offset: 0x4006EC0 VA: 0x4006EC0
	private void RestoreProfileColorGrading() { }

	// RVA: 0x4005EA0 Offset: 0x4005EA0 VA: 0x4005EA0
	private void OnFxItemClick(PhotoFilterSettingDesc data) { }

	// RVA: 0x40065E0 Offset: 0x40065E0 VA: 0x40065E0
	private void UpdateLensFlare(ColorGrading.FilterType filterType) { }

	// RVA: 0x4006C20 Offset: 0x4006C20 VA: 0x4006C20
	private void ChangeFilterIdCache(int id) { }

	// RVA: 0x4006FB4 Offset: 0x4006FB4 VA: 0x4006FB4
	private void ChangeFxIdCache(int id) { }

	// RVA: 0x400724C Offset: 0x400724C VA: 0x400724C
	public void ResetSelectUI() { }

	// RVA: 0x3FFE524 Offset: 0x3FFE524 VA: 0x3FFE524
	public void ClearCurrentFilter() { }

	// RVA: 0x4007458 Offset: 0x4007458 VA: 0x4007458
	public void StopCurrentFx() { }

	// RVA: 0x3FFE9C0 Offset: 0x3FFE9C0 VA: 0x3FFE9C0
	public void ClearCurrentFx() { }

	// RVA: 0x40074B8 Offset: 0x40074B8 VA: 0x40074B8
	public void ResetFxSelectUI() { }

	// RVA: 0x4007670 Offset: 0x4007670 VA: 0x4007670
	public void RefreshCurrentFx() { }

	// RVA: 0x40051EC Offset: 0x40051EC VA: 0x40051EC
	private void RefreshFxGroupByContext() { }

	// RVA: 0x3FF8910 Offset: 0x3FF8910 VA: 0x3FF8910
	public void RecoverCurrentFilter() { }

	// RVA: 0x3FF8B84 Offset: 0x3FF8B84 VA: 0x3FF8B84
	public void RecoverCurrentFx() { }

	// RVA: 0x4007724 Offset: 0x4007724 VA: 0x4007724 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x40077A0 Offset: 0x40077A0 VA: 0x40077A0
	private void OnDestroy() { }

	// RVA: 0x4007830 Offset: 0x4007830 VA: 0x4007830
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4007A6C Offset: 0x4007A6C VA: 0x4007A6C
	private void <OnUIInit>b__30_0() { }

	[CompilerGenerated]
	// RVA: 0x4007B40 Offset: 0x4007B40 VA: 0x4007B40
	private void <OnUIInit>b__30_1() { }

	[CompilerGenerated]
	// RVA: 0x4007B48 Offset: 0x4007B48 VA: 0x4007B48
	private void <OnUIInit>b__30_2() { }

	// RVA: 0x4007B50 Offset: 0x4007B50 VA: 0x4007B50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4007B58 Offset: 0x4007B58 VA: 0x4007B58
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x4007B60 Offset: 0x4007B60 VA: 0x4007B60
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x4007B68 Offset: 0x4007B68 VA: 0x4007B68
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x4007B70 Offset: 0x4007B70 VA: 0x4007B70
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FxSlot // TypeDefIndex: 23522
{

	// Fields
	public int KeyId; // 0x10
	public PhotoFilterSettingDesc DefaultData; // 0x18
	public PhotoFilterSettingDesc VerticalData; // 0x20
	public PhotoFilterSettingDesc Lobby2DData; // 0x28

	// Methods

	// RVA: 0x4007B78 Offset: 0x4007B78 VA: 0x4007B78
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23523
{

	// Fields
	public static readonly UITakePhotoFilterController.<>c <>9; // 0x0
	public static Comparison<PhotoFilterSettingDesc> <>9__40_0; // 0x8
	public static Comparison<PhotoFilterSettingDesc> <>9__40_1; // 0x10
	public static Comparison<PhotoFilterSettingDesc> <>9__40_2; // 0x18

	// Methods

	// RVA: 0x4007B80 Offset: 0x4007B80 VA: 0x4007B80
	private static void .cctor() { }

	// RVA: 0x4007BE4 Offset: 0x4007BE4 VA: 0x4007BE4
	public void .ctor() { }

	// RVA: 0x4007BEC Offset: 0x4007BEC VA: 0x4007BEC
	internal int <InitItems>b__40_0(PhotoFilterSettingDesc a, PhotoFilterSettingDesc b) { }

	// RVA: 0x4007C18 Offset: 0x4007C18 VA: 0x4007C18
	internal int <InitItems>b__40_1(PhotoFilterSettingDesc a, PhotoFilterSettingDesc b) { }

	// RVA: 0x4007C44 Offset: 0x4007C44 VA: 0x4007C44
	internal int <InitItems>b__40_2(PhotoFilterSettingDesc a, PhotoFilterSettingDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 23524
{

	// Fields
	public int id; // 0x10

	// Methods

	// RVA: 0x4007C70 Offset: 0x4007C70 VA: 0x4007C70
	public void .ctor() { }

	// RVA: 0x4007C78 Offset: 0x4007C78 VA: 0x4007C78
	internal bool <OnItemBtnClickExternal>b__0(PhotoFilterSettingDesc x) { }
}
