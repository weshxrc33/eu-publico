// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICommonSettingItemController : UICommonSettingItemBaseController // TypeDefIndex: 20254
{

	// Fields
	protected CommonSettingItemDataToggleBtns m_Data; // 0xB0
	protected UICommonSettingItemView m_View; // 0xB8
	private List<CommonSettingToggleItem> m_Toggles; // 0xC0
	private UINewDownloadInfoController m_downloadController; // 0xC8
	private UIModelOptionalDownload m_modelOptionalDownload; // 0xD0
	private uint m_EHDResType; // 0xD8
	private uint OptionalDownloadId; // 0xDC
	private bool NoTipsState; // 0xE0
	private UITipsNormalController m_tipsController; // 0xE8
	private bool IsConfirmDownload; // 0xF0

	// Methods

	// RVA: 0x2FC2E44 Offset: 0x2FC2E44 VA: 0x2FC2E44
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FC2EF0 Offset: 0x2FC2EF0 VA: 0x2FC2EF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FC316C Offset: 0x2FC316C VA: 0x2FC316C Slot: 59
	protected virtual void OnSelectedBtnClicked() { }

	// RVA: 0x2FC326C Offset: 0x2FC326C VA: 0x2FC326C Slot: 56
	public override void SetViewData(CommonSettingItemDataBase baseData, int type) { }

	// RVA: 0x2FC4E04 Offset: 0x2FC4E04 VA: 0x2FC4E04
	protected void ClearNewLabelPrefKey() { }

	// RVA: 0x2FC496C Offset: 0x2FC496C VA: 0x2FC496C
	private void RefreshDownLoadController(bool show) { }

	// RVA: 0x2FC4EC0 Offset: 0x2FC4EC0 VA: 0x2FC4EC0
	private void OnClickDownLoad() { }

	// RVA: 0x2FC5004 Offset: 0x2FC5004 VA: 0x2FC5004
	private void ShowDownloadWnd() { }

	// RVA: 0x2FC5558 Offset: 0x2FC5558 VA: 0x2FC5558 Slot: 60
	protected virtual void UpdateWidgetBounds() { }

	// RVA: 0x2FC46C8 Offset: 0x2FC46C8 VA: 0x2FC46C8
	public void UpdateToggles() { }

	// RVA: 0x2FC570C Offset: 0x2FC570C VA: 0x2FC570C
	private void SetCommonPrefsValue(int val) { }

	// RVA: 0x2FC5854 Offset: 0x2FC5854 VA: 0x2FC5854
	public int GetSelectBtn() { }

	// RVA: 0x2FC594C Offset: 0x2FC594C VA: 0x2FC594C Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x2FC5BF4 Offset: 0x2FC5BF4 VA: 0x2FC5BF4 Slot: 58
	public override void RefreshTips() { }

	// RVA: 0x2FC44E4 Offset: 0x2FC44E4 VA: 0x2FC44E4
	public void RefreshNewLabel() { }

	// RVA: 0x2FC5D8C Offset: 0x2FC5D8C VA: 0x2FC5D8C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2FC5E84 Offset: 0x2FC5E84 VA: 0x2FC5E84
	private void <RefreshDownLoadController>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x2FC5E8C Offset: 0x2FC5E8C VA: 0x2FC5E8C
	private void <ShowDownloadWnd>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x2FC5E98 Offset: 0x2FC5E98 VA: 0x2FC5E98
	private void <ShowDownloadWnd>b__17_1() { }

	// RVA: 0x2FC5FBC Offset: 0x2FC5FBC VA: 0x2FC5FBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FC5FC4 Offset: 0x2FC5FC4 VA: 0x2FC5FC4
	public void <>iFixBaseProxy_SetViewData(CommonSettingItemDataBase P0, int P1) { }

	// RVA: 0x2FC6040 Offset: 0x2FC6040 VA: 0x2FC6040
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x2FC6094 Offset: 0x2FC6094 VA: 0x2FC6094
	public void <>iFixBaseProxy_RefreshTips() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 20251
{

	// Fields
	public CommonSettingItemDataToggleBtns data; // 0x10
	public UICommonSettingItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x2FC44DC Offset: 0x2FC44DC VA: 0x2FC44DC
	public void .ctor() { }

	// RVA: 0x2FC60F0 Offset: 0x2FC60F0 VA: 0x2FC60F0
	internal void <SetViewData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_1 // TypeDefIndex: 20252
{

	// Fields
	public Action click; // 0x10
	public int index; // 0x18
	public UICommonSettingItemController.<>c__DisplayClass12_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x2FC46B8 Offset: 0x2FC46B8 VA: 0x2FC46B8
	public void .ctor() { }

	// RVA: 0x2FC6120 Offset: 0x2FC6120 VA: 0x2FC6120
	internal void <SetViewData>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_2 // TypeDefIndex: 20253
{

	// Fields
	public int val; // 0x10
	public Action toggleChanged; // 0x18
	public UICommonSettingItemController.<>c__DisplayClass12_0 CS$<>8__locals2; // 0x20

	// Methods

	// RVA: 0x2FC46C0 Offset: 0x2FC46C0 VA: 0x2FC46C0
	public void .ctor() { }

	// RVA: 0x2FC6494 Offset: 0x2FC6494 VA: 0x2FC6494
	internal void <SetViewData>b__2() { }
}
