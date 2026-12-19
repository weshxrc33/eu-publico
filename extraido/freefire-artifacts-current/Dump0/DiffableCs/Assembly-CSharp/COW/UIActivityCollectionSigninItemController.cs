// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityCollectionSigninItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15308
{

	// Fields
	private UIActivityCollectionSigninItemView m_View; // 0xB0
	private uint m_ID; // 0xB8
	private FestivalAttendanceItem m_Info; // 0xC0
	private UIModelActivity m_Model; // 0xC8
	private const uint GREY_COLOR = 285179518;
	private const uint YELLOW_COLOR = 285156250;
	private int m_NowDay; // 0xD0
	private UIStandardItemMAXBController m_AwardUI; // 0xD8

	// Methods

	// RVA: 0x192FBD0 Offset: 0x192FBD0 VA: 0x192FBD0
	public bool IsSignButNotClaimed() { }

	// RVA: 0x1930790 Offset: 0x1930790 VA: 0x1930790
	public bool IsNowDay() { }

	// RVA: 0x19308FC Offset: 0x19308FC VA: 0x19308FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x19309A0 Offset: 0x19309A0 VA: 0x19309A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1930C38 Offset: 0x1930C38 VA: 0x1930C38 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1930CA8 Offset: 0x1930CA8 VA: 0x1930CA8
	public void OnClickClaimed() { }

	// RVA: 0x192FE68 Offset: 0x192FE68 VA: 0x192FE68
	public void SetData(FestivalAttendanceItem info) { }

	// RVA: 0x1930D0C Offset: 0x1930D0C VA: 0x1930D0C
	private void UpdateView() { }

	// RVA: 0x1930F64 Offset: 0x1930F64 VA: 0x1930F64 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19310A8 Offset: 0x19310A8 VA: 0x19310A8 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x193112C Offset: 0x193112C VA: 0x193112C
	public void .ctor() { }

	// RVA: 0x19311B4 Offset: 0x19311B4 VA: 0x19311B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19311BC Offset: 0x19311BC VA: 0x19311BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
