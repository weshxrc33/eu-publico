// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCGameModeMapPickItemController : UIBaseController // TypeDefIndex: 23699
{

	// Fields
	private UIUGCGameModeMapPickItemView m_View; // 0xB0
	public bool m_Selected; // 0xB8
	public uint Type; // 0xBC
	private bool m_NeedCheckDownload; // 0xC0
	private UIUGCHotIndicatorController m_HeatInfo; // 0xC8
	private UINewDownloadInfoController m_OptionalMapResDownloader; // 0xD0
	private UGCSimpleDownloadTask m_ResDownloadTask; // 0xD8

	// Methods

	// RVA: 0x4098EB8 Offset: 0x4098EB8 VA: 0x4098EB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x4098F64 Offset: 0x4098F64 VA: 0x4098F64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4099140 Offset: 0x4099140 VA: 0x4099140
	public void SetData(int isSelect, bool showNewTagVFX) { }

	// RVA: 0x4099360 Offset: 0x4099360 VA: 0x4099360
	public void SetTypeData(uint typeID, string cdnURL, string label, uint[] maps, string desc, bool needDowunload) { }

	// RVA: 0x4099D34 Offset: 0x4099D34 VA: 0x4099D34
	public void TrySelect() { }

	// RVA: 0x4099F04 Offset: 0x4099F04 VA: 0x4099F04
	public void TryUnselect() { }

	// RVA: 0x40992E0 Offset: 0x40992E0 VA: 0x40992E0
	private void RefreshView() { }

	// RVA: 0x4099700 Offset: 0x4099700 VA: 0x4099700
	public bool RefreshOptionalMapResDownloader(bool showDownloadPop = false) { }

	// RVA: 0x4099DA8 Offset: 0x4099DA8 VA: 0x4099DA8
	private void OnClickBtnPick() { }

	// RVA: 0x409A10C Offset: 0x409A10C VA: 0x409A10C
	public void SetHeat(uint heat) { }

	// RVA: 0x409A2FC Offset: 0x409A2FC VA: 0x409A2FC
	private void TryDownloadMapRes() { }

	// RVA: 0x409A588 Offset: 0x409A588 VA: 0x409A588
	public void .ctor() { }

	// RVA: 0x409A620 Offset: 0x409A620 VA: 0x409A620
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 23698
{

	// Fields
	public string tagdes; // 0x10

	// Methods

	// RVA: 0x40996F8 Offset: 0x40996F8 VA: 0x40996F8
	public void .ctor() { }

	// RVA: 0x409A628 Offset: 0x409A628 VA: 0x409A628
	internal void <SetTypeData>b__0() { }
}
