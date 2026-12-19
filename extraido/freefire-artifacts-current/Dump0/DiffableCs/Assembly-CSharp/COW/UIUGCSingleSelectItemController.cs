// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCSingleSelectItemController : UIBaseController // TypeDefIndex: 23773
{

	// Fields
	private UIUGCSingleSelectItemView m_View; // 0xB0
	private UGCFeedBackConfigData m_Data; // 0xB8
	private bool m_IsSelected; // 0xC0

	// Properties
	public UGCFeedBackConfigData Data { get; }

	// Methods

	// RVA: 0x40FF630 Offset: 0x40FF630 VA: 0x40FF630
	public UGCFeedBackConfigData get_Data() { }

	// RVA: 0x40FF690 Offset: 0x40FF690 VA: 0x40FF690
	public static ResourceID GetResourceID() { }

	// RVA: 0x40FF73C Offset: 0x40FF73C VA: 0x40FF73C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40FF970 Offset: 0x40FF970 VA: 0x40FF970
	public void SetViewData(UGCFeedBackConfigData data) { }

	// RVA: 0x40FFAA8 Offset: 0x40FFAA8 VA: 0x40FFAA8
	public void OnItemBtnClick() { }

	// RVA: 0x40FFD0C Offset: 0x40FFD0C VA: 0x40FFD0C
	public void OnItemBtnSelect() { }

	// RVA: 0x40FFB20 Offset: 0x40FFB20 VA: 0x40FFB20
	public void OnItemBtnUnSelect() { }

	// RVA: 0x40FFEFC Offset: 0x40FFEFC VA: 0x40FFEFC
	public void .ctor() { }

	// RVA: 0x40FFF84 Offset: 0x40FFF84 VA: 0x40FFF84
	public void <>iFixBaseProxy_OnUIInit() { }
}
