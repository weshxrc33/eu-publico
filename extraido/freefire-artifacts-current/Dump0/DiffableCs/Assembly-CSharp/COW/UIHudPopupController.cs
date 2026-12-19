// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPopupController : UIBaseController // TypeDefIndex: 21825
{

	// Fields
	private UIHudPopupView m_View; // 0xB0
	private float m_delayCallTime; // 0xB8
	private int m_DefaultMainPanelDepth; // 0xBC
	private int m_DefaultLabelPanelDepth; // 0xC0
	private Vector3 m_DefaultMessageScale; // 0xC4
	private bool m_DefaultsCached; // 0xD0

	// Methods

	// RVA: 0x37EE934 Offset: 0x37EE934 VA: 0x37EE934
	public static ResourceID GetResourceID() { }

	// RVA: 0x37EE9E0 Offset: 0x37EE9E0 VA: 0x37EE9E0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x37EEA40 Offset: 0x37EEA40 VA: 0x37EEA40
	public static bool DontDestroy() { }

	// RVA: 0x37EEA8C Offset: 0x37EEA8C VA: 0x37EEA8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37EEC1C Offset: 0x37EEC1C VA: 0x37EEC1C
	private void CacheDefaultsFromPrefab() { }

	// RVA: 0x37EEDE8 Offset: 0x37EEDE8 VA: 0x37EEDE8
	private void ResetByCacheDefaults() { }

	// RVA: 0x37EEFC4 Offset: 0x37EEFC4 VA: 0x37EEFC4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x37EF030 Offset: 0x37EF030 VA: 0x37EF030 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37EF184 Offset: 0x37EF184 VA: 0x37EF184
	public void SetMessage(string message, float duration, bool noAnim = false, string broadcastKey) { }

	// RVA: 0x37EF538 Offset: 0x37EF538 VA: 0x37EF538
	public void SetDepth(int depth) { }

	// RVA: 0x37EF5C8 Offset: 0x37EF5C8 VA: 0x37EF5C8
	private void Update() { }

	// RVA: 0x37EF128 Offset: 0x37EF128 VA: 0x37EF128
	private void CancelDelayCall() { }

	// RVA: 0x37EF6F4 Offset: 0x37EF6F4 VA: 0x37EF6F4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x37EF7A0 Offset: 0x37EF7A0 VA: 0x37EF7A0
	public void .ctor() { }

	// RVA: 0x37EF85C Offset: 0x37EF85C VA: 0x37EF85C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x37EF864 Offset: 0x37EF864 VA: 0x37EF864
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37EF86C Offset: 0x37EF86C VA: 0x37EF86C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x37EF874 Offset: 0x37EF874 VA: 0x37EF874
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37EF87C Offset: 0x37EF87C VA: 0x37EF87C
	public void <>iFixBaseProxy_OnDestroy() { }
}
