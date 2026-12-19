// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudEnergyDeviceMapItemController : UIBaseController // TypeDefIndex: 21346
{

	// Fields
	private UIHudEnergyDeviceMapItemView m_View; // 0xB0
	private uint m_BindId; // 0xB8
	private EUIHudEnergyDeviceMapItemState m_State; // 0xBC
	private LevelEnergyDevice m_EnergyDevice; // 0xC0
	private VisualInstanceHolder m_EnemyVfx; // 0xC8
	private VisualInstanceHolder m_BREventSpreadVfx; // 0xD0
	private int m_CountDownLastSecond; // 0xD8
	private UIWidget[] m_EdgeWidgets; // 0xE0
	private bool m_EdgeDepthRaised; // 0xE8
	public Vector2 WorldPos; // 0xEC

	// Properties
	public EUIHudEnergyDeviceMapItemState State { get; }

	// Methods

	// RVA: 0x34EEB14 Offset: 0x34EEB14 VA: 0x34EEB14
	public EUIHudEnergyDeviceMapItemState get_State() { }

	// RVA: 0x34EEB74 Offset: 0x34EEB74 VA: 0x34EEB74
	public static ResourceID GetResourceID() { }

	// RVA: 0x34EEC28 Offset: 0x34EEC28 VA: 0x34EEC28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34EEF34 Offset: 0x34EEF34 VA: 0x34EEF34 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34EF1BC Offset: 0x34EF1BC VA: 0x34EF1BC Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x34EF360 Offset: 0x34EF360 VA: 0x34EF360
	public void BindEnergyDevice(LevelEnergyDevice energyDevice) { }

	// RVA: 0x34EFB5C Offset: 0x34EFB5C VA: 0x34EFB5C
	private void Update() { }

	// RVA: 0x34EFA20 Offset: 0x34EFA20 VA: 0x34EFA20
	private void UpdateBREventUI() { }

	// RVA: 0x34EEE74 Offset: 0x34EEE74 VA: 0x34EEE74
	public void SetProgress(float progress) { }

	// RVA: 0x34EFD70 Offset: 0x34EFD70 VA: 0x34EFD70
	public void SetArrowRotation(bool active, Quaternion rotation) { }

	// RVA: 0x34EF014 Offset: 0x34EF014 VA: 0x34EF014
	public void SetEdgeDepth(bool onEdge) { }

	// RVA: 0x34EF510 Offset: 0x34EF510 VA: 0x34EF510
	public void SetInfo(EUIHudEnergyDeviceMapItemState state) { }

	// RVA: 0x34EFE8C Offset: 0x34EFE8C VA: 0x34EFE8C
	private void UpdateBREventSpreadVfx() { }

	// RVA: 0x34F0088 Offset: 0x34F0088 VA: 0x34F0088
	private void OnObserverChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x34F0184 Offset: 0x34F0184 VA: 0x34F0184
	private void OnChargeProgressChanged(uint id) { }

	// RVA: 0x34F0288 Offset: 0x34F0288 VA: 0x34F0288
	private void OnStateChanged(uint id) { }

	// RVA: 0x34F0390 Offset: 0x34F0390 VA: 0x34F0390
	public uint GetLevelObjectID() { }

	// RVA: 0x34F03E8 Offset: 0x34F03E8 VA: 0x34F03E8
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x34F057C Offset: 0x34F057C VA: 0x34F057C
	public void .ctor() { }

	// RVA: 0x34F0614 Offset: 0x34F0614 VA: 0x34F0614
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34F061C Offset: 0x34F061C VA: 0x34F061C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34F0624 Offset: 0x34F0624 VA: 0x34F0624
	public void <>iFixBaseProxy_OnUIReInit() { }
}
