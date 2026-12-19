// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCRoomListItemController : UIEasyListItemController // TypeDefIndex: 23767
{

	// Fields
	private UIUGCRoomListItemView m_View; // 0xC8
	private RoomBasicInfo m_Data; // 0xD0
	private UIModelCustomRoom m_Model; // 0xD8
	private uint m_DelayCallID; // 0xE0

	// Methods

	// RVA: 0x40FA890 Offset: 0x40FA890 VA: 0x40FA890
	public static ResourceID GetResourceID() { }

	// RVA: 0x40FA93C Offset: 0x40FA93C VA: 0x40FA93C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40FABC8 Offset: 0x40FABC8 VA: 0x40FABC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x40FACB4 Offset: 0x40FACB4 VA: 0x40FACB4
	public RoomBasicInfo GetRoomInfo() { }

	// RVA: 0x40FAD14 Offset: 0x40FAD14 VA: 0x40FAD14
	public void SelectItem() { }

	// RVA: 0x40FAEA8 Offset: 0x40FAEA8 VA: 0x40FAEA8 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x40FAF90 Offset: 0x40FAF90 VA: 0x40FAF90 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x40FB010 Offset: 0x40FB010 VA: 0x40FB010 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x40FB3C8 Offset: 0x40FB3C8 VA: 0x40FB3C8
	public void RefreshCDNMap() { }

	// RVA: 0x40FB900 Offset: 0x40FB900 VA: 0x40FB900
	private void UpdateGroupModeStatus() { }

	// RVA: 0x40FB684 Offset: 0x40FB684 VA: 0x40FB684
	private void UpdateRoomStatus(ERoom.State status) { }

	// RVA: 0x40FB86C Offset: 0x40FB86C VA: 0x40FB86C
	private void HighlightRoomItem(RoomBasicInfo info) { }

	// RVA: 0x40FBB90 Offset: 0x40FBB90 VA: 0x40FBB90
	public void SetWidgetWidth(int width) { }

	// RVA: 0x40FBC0C Offset: 0x40FBC0C VA: 0x40FBC0C
	public void PlayTweenAnim() { }

	// RVA: 0x40FBDCC Offset: 0x40FBDCC VA: 0x40FBDCC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x40FBDD4 Offset: 0x40FBDD4 VA: 0x40FBDD4
	private void <RefreshCDNMap>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x40FBEC8 Offset: 0x40FBEC8 VA: 0x40FBEC8
	private void <PlayTweenAnim>b__17_0() { }

	// RVA: 0x40FBF18 Offset: 0x40FBF18 VA: 0x40FBF18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40FBF20 Offset: 0x40FBF20 VA: 0x40FBF20
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x40FBF28 Offset: 0x40FBF28 VA: 0x40FBF28
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x40FBF30 Offset: 0x40FBF30 VA: 0x40FBF30
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
