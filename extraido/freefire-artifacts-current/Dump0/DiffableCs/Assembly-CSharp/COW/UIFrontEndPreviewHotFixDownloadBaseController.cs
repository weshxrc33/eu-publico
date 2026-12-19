// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIFrontEndPreviewHotFixDownloadBaseController : UIFrontEndPreviewUIComponentTemplateBaseController<UIFrontEndPreviewHotFixDownloadBaseView> // TypeDefIndex: 24250
{

	// Fields
	protected DownloadInfoSpecific m_DownloadInfoSpecific; // 0xD8
	protected UINewDownloadInfoController m_DownloadCtrl; // 0xE0
	protected ResDownloadType m_DownloadAllType; // 0xE8

	// Methods

	// RVA: 0x4322A34 Offset: 0x4322A34 VA: 0x4322A34 Slot: 57
	protected override void InitView() { }

	// RVA: 0x4322BD0 Offset: 0x4322BD0 VA: 0x4322BD0 Slot: 58
	protected override void OnSetFrontEndPreviewUIConfigData() { }

	// RVA: 0x4322CF4 Offset: 0x4322CF4 VA: 0x4322CF4
	public void SetDownloadAllInfo(bool NeedShowDownloadAllBtn, ResDownloadType temptype = 0, string downlownadllstr = "") { }

	// RVA: 0x4322ECC Offset: 0x4322ECC VA: 0x4322ECC Slot: 62
	protected virtual void OnClickAll() { }

	// RVA: 0x4322F28 Offset: 0x4322F28 VA: 0x4322F28
	public Vector2 GetItemDownloadBtnPos() { }

	// RVA: 0x4322FD4 Offset: 0x4322FD4 VA: 0x4322FD4
	public bool GetHotFixShow() { }

	// RVA: 0x432303C Offset: 0x432303C VA: 0x432303C Slot: 63
	public virtual void SetOptionalDownloadShow(bool show, DownloadInfoSpecific downloadInfo, bool isAvatar = false) { }

	// RVA: 0x4323820 Offset: 0x4323820 VA: 0x4323820
	private static void AddLaunchTagDownloadRes(CSSharedItemData itemData, List<ResourceID> resList) { }

	// RVA: 0x4323BBC Offset: 0x4323BBC VA: 0x4323BBC
	public void Download() { }

	// RVA: 0x4323C8C Offset: 0x4323C8C VA: 0x4323C8C
	protected void .ctor() { }

	// RVA: 0x4323CE4 Offset: 0x4323CE4 VA: 0x4323CE4
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x4323CEC Offset: 0x4323CEC VA: 0x4323CEC
	public void <>iFixBaseProxy_OnSetFrontEndPreviewUIConfigData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 24249
{

	// Fields
	public UIFrontEndPreviewHotFixDownloadBaseController <>4__this; // 0x10
	public List<ResourceID> res_list; // 0x18
	public string tempname; // 0x20

	// Methods

	// RVA: 0x4323818 Offset: 0x4323818 VA: 0x4323818
	public void .ctor() { }

	// RVA: 0x4323CF4 Offset: 0x4323CF4 VA: 0x4323CF4
	internal void <SetOptionalDownloadShow>b__0() { }
}
