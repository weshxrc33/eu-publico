// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudReviveMissionMarkController : UIBaseController // TypeDefIndex: 21931
{

	// Fields
	private UIHudReviveMissionMarkView m_View; // 0xB0
	private LBFLHGKMFDM m_HuntInfo; // 0xB8
	private float m_TickCount; // 0xC0
	private bool isPlayerDead; // 0xC4
	private uint m_DelayCallID; // 0xC8
	private const float TIME_TO_REFRESH = 1;

	// Methods

	// RVA: 0x386A810 Offset: 0x386A810 VA: 0x386A810
	public static ResourceID GetResourceID() { }

	// RVA: 0x386A8BC Offset: 0x386A8BC VA: 0x386A8BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x386AAAC Offset: 0x386AAAC VA: 0x386AAAC
	public void SetData(LBFLHGKMFDM huntInfo) { }

	// RVA: 0x386AB94 Offset: 0x386AB94 VA: 0x386AB94
	public void SetDeadInfo(float duration) { }

	// RVA: 0x386AD40 Offset: 0x386AD40 VA: 0x386AD40
	private void Update() { }

	// RVA: 0x386AE04 Offset: 0x386AE04 VA: 0x386AE04
	private void DeadEnd() { }

	// RVA: 0x386AF20 Offset: 0x386AF20 VA: 0x386AF20
	public void .ctor() { }

	// RVA: 0x386AFA8 Offset: 0x386AFA8 VA: 0x386AFA8
	public void <>iFixBaseProxy_OnUIInit() { }
}
