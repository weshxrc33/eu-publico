// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIGachaDoubleWheelCommonRewardItemController : UIBaseController // TypeDefIndex: 20587
{

	// Fields
	private uint m_GachaID; // 0xAC
	private UIGachaDoubleWheelCommonRewardItemView m_View; // 0xB0
	private UIModelGacha m_ModelGacha; // 0xB8
	private GachaShowItem m_GachaShowItem; // 0xC0
	private BaseItemInfo m_Info; // 0xC8
	private bool m_IsLeft; // 0xD0

	// Methods

	// RVA: 0x31526A4 Offset: 0x31526A4 VA: 0x31526A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3152750 Offset: 0x3152750 VA: 0x3152750 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3152A78 Offset: 0x3152A78 VA: 0x3152A78
	private void OnButtonClick() { }

	// RVA: 0x3152BB4 Offset: 0x3152BB4 VA: 0x3152BB4
	public GachaShowItem GetGachaShowItem() { }

	// RVA: 0x3152C14 Offset: 0x3152C14 VA: 0x3152C14
	public void SetViewData(uint gachaID, GachaShowItem info, bool isLeft) { }

	// RVA: 0x3152FD4 Offset: 0x3152FD4 VA: 0x3152FD4
	public bool IsFinished() { }

	// RVA: 0x3152E9C Offset: 0x3152E9C VA: 0x3152E9C
	private void ResetHighlight() { }

	// RVA: 0x3152F44 Offset: 0x3152F44 VA: 0x3152F44
	private void ResetVFX() { }

	// RVA: 0x315305C Offset: 0x315305C VA: 0x315305C
	public void SetHighlight(bool highlight, bool final = false) { }

	// RVA: 0x31531AC Offset: 0x31531AC VA: 0x31531AC
	public void ShowRefreshVFX() { }

	// RVA: 0x315323C Offset: 0x315323C VA: 0x315323C
	public void SetFinished(bool finished) { }

	// RVA: 0x31532D4 Offset: 0x31532D4 VA: 0x31532D4
	public void SetComplimentary(bool complimentary) { }

	// RVA: 0x315336C Offset: 0x315336C VA: 0x315336C
	public void .ctor() { }

	// RVA: 0x31533F4 Offset: 0x31533F4 VA: 0x31533F4
	public void <>iFixBaseProxy_OnUIInit() { }
}
