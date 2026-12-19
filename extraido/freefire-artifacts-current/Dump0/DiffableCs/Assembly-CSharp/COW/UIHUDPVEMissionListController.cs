// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDPVEMissionListController : UIBaseController // TypeDefIndex: 18384
{

	// Fields
	private const int m_MaxItemNum = 6;
	private float m_ItemHeight; // 0xAC
	private int m_CurTopItemIndex; // 0xB0
	private Coroutine m_AnimCoroutine; // 0xB8
	private Queue<UIHUDPVEMissionItemController> m_ItemControllers; // 0xC0
	private UIHUDPVEMissionListView m_View; // 0xC8

	// Properties
	public Transform ItemContainer { get; }

	// Methods

	// RVA: 0x274B9AC Offset: 0x274B9AC VA: 0x274B9AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x274BA58 Offset: 0x274BA58 VA: 0x274BA58
	public Transform get_ItemContainer() { }

	// RVA: 0x274BAC8 Offset: 0x274BAC8 VA: 0x274BAC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x274BC64 Offset: 0x274BC64 VA: 0x274BC64
	private void PlayAnim() { }

	// RVA: 0x274BE64 Offset: 0x274BE64 VA: 0x274BE64
	private void TopItemAnim(UIHUDPVEMissionItemController item, Vector3 targetPos) { }

	// RVA: 0x274BFA4 Offset: 0x274BFA4 VA: 0x274BFA4
	private void LowItemAnim(UIHUDPVEMissionItemController item, Vector3 targetPos) { }

	// RVA: 0x274C0AC Offset: 0x274C0AC VA: 0x274C0AC
	public void .ctor() { }

	// RVA: 0x274C164 Offset: 0x274C164 VA: 0x274C164
	public void <>iFixBaseProxy_OnUIInit() { }
}
