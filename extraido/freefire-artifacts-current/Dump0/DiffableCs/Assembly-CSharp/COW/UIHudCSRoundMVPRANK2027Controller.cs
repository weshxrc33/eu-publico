// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudCSRoundMVPRANK2027Controller : UIHudCSRoundMVPController // TypeDefIndex: 21296
{

	// Fields
	private MVPHeadSign2027VFXHelper m_WingReferences; // 0x1D0
	private MVPHeadSign3PSettings m_WingSettings; // 0x1D8
	private uint m_WingSettingsLoadTicket; // 0x1E0
	private bool m_FirstRoundWingsEnabled; // 0x1E4
	private bool m_FirstRoundWingsVisible; // 0x1E5
	private bool m_FirstRoundWingsLayoutDirty; // 0x1E6
	private Transform m_IconDecoration; // 0x1E8
	private Vector3 m_AuthoredDecorationPosition; // 0x1F0
	private Vector3 m_AuthoredIconPosition; // 0x1FC

	// Methods

	// RVA: 0x34AF6E0 Offset: 0x34AF6E0 VA: 0x34AF6E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34AFD20 Offset: 0x34AFD20 VA: 0x34AFD20 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x34AFAB8 Offset: 0x34AFAB8 VA: 0x34AFAB8
	private void LoadWingSettingsAsync() { }

	// RVA: 0x34AFE0C Offset: 0x34AFE0C VA: 0x34AFE0C
	private void OnWingSettingsLoaded(uint ticket, bool succeeded, Object resource) { }

	// RVA: 0x34AFFF8 Offset: 0x34AFFF8 VA: 0x34AFFF8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34B00B8 Offset: 0x34B00B8 VA: 0x34B00B8 Slot: 79
	protected override void SetFirstRoundWingsEnabled(bool enabled) { }

	// RVA: 0x34B014C Offset: 0x34B014C VA: 0x34B014C Slot: 83
	protected override void SetAuthoredHeadVisible(bool visible) { }

	// RVA: 0x34B0288 Offset: 0x34B0288 VA: 0x34B0288 Slot: 82
	protected override bool UpdateWorldHeadSignLayout() { }

	// RVA: 0x34B04D8 Offset: 0x34B04D8 VA: 0x34B04D8 Slot: 81
	protected override void OnHeadSignLayoutUpdated(bool worldSpace) { }

	// RVA: 0x34B07C0 Offset: 0x34B07C0 VA: 0x34B07C0 Slot: 80
	protected override void SetHeadSignAnchorVisible(bool visible) { }

	// RVA: 0x34B08E0 Offset: 0x34B08E0 VA: 0x34B08E0 Slot: 78
	protected override void UpdateFirstRoundWings(bool visible) { }

	// RVA: 0x34B0DCC Offset: 0x34B0DCC VA: 0x34B0DCC
	private static Vector3 GetWingAnchor(UIWidget widget, Transform container, bool left) { }

	// RVA: 0x34B0EDC Offset: 0x34B0EDC VA: 0x34B0EDC
	public static ResourceID GetResourceID() { }

	// RVA: 0x34B0F90 Offset: 0x34B0F90 VA: 0x34B0F90
	public static Vector3 GetVFXLocalPosition() { }

	// RVA: 0x34B0FE8 Offset: 0x34B0FE8 VA: 0x34B0FE8
	public static Quaternion GetVFXLocalRotation() { }

	// RVA: 0x34B1040 Offset: 0x34B1040 VA: 0x34B1040
	public void .ctor() { }

	// RVA: 0x34B1048 Offset: 0x34B1048 VA: 0x34B1048
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34B1050 Offset: 0x34B1050 VA: 0x34B1050
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x34B1058 Offset: 0x34B1058 VA: 0x34B1058
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34B1060 Offset: 0x34B1060 VA: 0x34B1060
	public void <>iFixBaseProxy_SetFirstRoundWingsEnabled(bool P0) { }

	// RVA: 0x34B1068 Offset: 0x34B1068 VA: 0x34B1068
	public void <>iFixBaseProxy_SetAuthoredHeadVisible(bool P0) { }

	// RVA: 0x34B1070 Offset: 0x34B1070 VA: 0x34B1070
	public bool <>iFixBaseProxy_UpdateWorldHeadSignLayout() { }

	// RVA: 0x34B1078 Offset: 0x34B1078 VA: 0x34B1078
	public void <>iFixBaseProxy_OnHeadSignLayoutUpdated(bool P0) { }

	// RVA: 0x34B1080 Offset: 0x34B1080 VA: 0x34B1080
	public void <>iFixBaseProxy_SetHeadSignAnchorVisible(bool P0) { }

	// RVA: 0x34B1088 Offset: 0x34B1088 VA: 0x34B1088
	public void <>iFixBaseProxy_UpdateFirstRoundWings(bool P0) { }
}
