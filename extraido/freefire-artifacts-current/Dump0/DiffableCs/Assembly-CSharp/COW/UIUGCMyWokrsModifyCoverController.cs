// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCMyWokrsModifyCoverController : UIPopupWindowController // TypeDefIndex: 23726
{

	// Fields
	public Action OnCoverChanged; // 0xF0
	public Action OnScenePhoto; // 0xF8
	private UIUGCMyWokrsModifyCoverView m_View; // 0x100
	private SceneEditSlotInfo m_Info; // 0x108
	private UIWorkshopMapItemController m_MapItemController; // 0x110
	private UIModelSceneEdit m_ModelSceneEdit; // 0x118
	private bool m_EnableEditLocal; // 0x120
	private bool m_EnableScreenShot; // 0x121

	// Methods

	// RVA: 0x40C478C Offset: 0x40C478C VA: 0x40C478C
	public static ResourceID GetResourceID() { }

	// RVA: 0x40C4838 Offset: 0x40C4838 VA: 0x40C4838 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40C4B74 Offset: 0x40C4B74 VA: 0x40C4B74
	public void SetData(SceneEditSlotInfo slotInfo, bool enableEditLocal, bool enableScreenShot) { }

	// RVA: 0x40C4FCC Offset: 0x40C4FCC VA: 0x40C4FCC
	private void OnBtnScenePhoto() { }

	// RVA: 0x40C5064 Offset: 0x40C5064 VA: 0x40C5064
	private void OnBtnUploadLocal() { }

	// RVA: 0x40C51B4 Offset: 0x40C51B4 VA: 0x40C51B4
	private void SelectImageFromAlbum() { }

	// RVA: 0x40C52A4 Offset: 0x40C52A4 VA: 0x40C52A4
	private void DeleteCustomCover() { }

	// RVA: 0x40C54E8 Offset: 0x40C54E8 VA: 0x40C54E8
	private void OnBtnDel() { }

	// RVA: 0x40C4C10 Offset: 0x40C4C10 VA: 0x40C4C10
	private void Refresh() { }

	// RVA: 0x40C5620 Offset: 0x40C5620 VA: 0x40C5620
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40C5628 Offset: 0x40C5628 VA: 0x40C5628
	private void <OnBtnUploadLocal>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x40C562C Offset: 0x40C562C VA: 0x40C562C
	private void <SelectImageFromAlbum>b__13_0(string path) { }

	[CompilerGenerated]
	// RVA: 0x40C5950 Offset: 0x40C5950 VA: 0x40C5950
	private void <SelectImageFromAlbum>b__13_1() { }

	[CompilerGenerated]
	// RVA: 0x40C5990 Offset: 0x40C5990 VA: 0x40C5990
	private void <DeleteCustomCover>b__14_0() { }

	// RVA: 0x40C5B88 Offset: 0x40C5B88 VA: 0x40C5B88
	public void <>iFixBaseProxy_OnUIInit() { }
}
