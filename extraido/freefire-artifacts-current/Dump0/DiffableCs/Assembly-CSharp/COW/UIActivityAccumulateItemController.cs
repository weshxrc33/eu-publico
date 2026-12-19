// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityAccumulateItemController : UIBaseController // TypeDefIndex: 15278
{

	// Fields
	private UIModelActivity m_Model; // 0xB0
	private UIActivityAccumulateItemView m_View; // 0xB8
	public ClientActivityDesc m_Desc; // 0xC0
	private ActivityClientInfo m_Info; // 0xC8
	private UIStandardItemMiniController m_ItemController; // 0xD0
	private GameObject m_RewardGetEffect; // 0xD8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0xE0

	// Properties
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x191B8A0 Offset: 0x191B8A0 VA: 0x191B8A0
	public bool get_ShowModel() { }

	[CompilerGenerated]
	// RVA: 0x191B8A8 Offset: 0x191B8A8 VA: 0x191B8A8
	public void set_ShowModel(bool value) { }

	// RVA: 0x191B8B0 Offset: 0x191B8B0 VA: 0x191B8B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x191B954 Offset: 0x191B954 VA: 0x191B954 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x191BB44 Offset: 0x191BB44 VA: 0x191BB44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x191AA18 Offset: 0x191AA18 VA: 0x191AA18
	public void RefreshDataInfo() { }

	// RVA: 0x1919FF4 Offset: 0x1919FF4 VA: 0x1919FF4
	public void SetViewData(ClientActivityDesc desc, bool isLast = false) { }

	// RVA: 0x191AE30 Offset: 0x191AE30 VA: 0x191AE30
	public void RefreshItemState() { }

	// RVA: 0x191BCA0 Offset: 0x191BCA0 VA: 0x191BCA0
	private void OnClickItem() { }

	// RVA: 0x191AD10 Offset: 0x191AD10 VA: 0x191AD10
	public void SetWidth(int width) { }

	// RVA: 0x191AAAC Offset: 0x191AAAC VA: 0x191AAAC
	public uint GetCdtValue() { }

	// RVA: 0x191ACA0 Offset: 0x191ACA0 VA: 0x191ACA0
	public uint GetTaskData() { }

	// RVA: 0x191B58C Offset: 0x191B58C VA: 0x191B58C
	public EActivity.State GetState() { }

	// RVA: 0x191AB1C Offset: 0x191AB1C VA: 0x191AB1C
	public void CalculateProgressValue(uint lastcdtValue) { }

	// RVA: 0x191BEBC Offset: 0x191BEBC VA: 0x191BEBC
	public void .ctor() { }

	// RVA: 0x191BF44 Offset: 0x191BF44 VA: 0x191BF44
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x191BF4C Offset: 0x191BF4C VA: 0x191BF4C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
