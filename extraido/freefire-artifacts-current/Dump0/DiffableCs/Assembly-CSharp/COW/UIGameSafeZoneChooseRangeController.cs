// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIGameSafeZoneChooseRangeController : UIBaseController // TypeDefIndex: 21014
{

	// Fields
	private UIGameSafeZoneChooseRangeView m_View; // 0xB0
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xB8
	private Vector3 mSelectCenterPos; // 0xC0
	private float maxSelectDisSqr; // 0xCC
	private float showTipDisSqr; // 0xD0
	private float selectRaduis; // 0xD4
	private float lastTipsTime; // 0xD8

	// Methods

	// RVA: 0x33755C8 Offset: 0x33755C8 VA: 0x33755C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3375674 Offset: 0x3375674 VA: 0x3375674 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3375838 Offset: 0x3375838 VA: 0x3375838
	public void SetRootVisible(bool visible) { }

	// RVA: 0x3375944 Offset: 0x3375944 VA: 0x3375944
	public void SetInitData(Vector3 basePos, float baseRadius, float selectRadius, float extend, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x3375CB8 Offset: 0x3375CB8 VA: 0x3375CB8
	public void SetInput() { }

	// RVA: 0x3375D58 Offset: 0x3375D58 VA: 0x3375D58
	public Vector3 AdjustChoosePos(ref Vector3 pos, Vector3 worldpos) { }

	// RVA: 0x3376190 Offset: 0x3376190 VA: 0x3376190
	public void SetPos(Vector3 pos) { }

	// RVA: 0x3376270 Offset: 0x3376270 VA: 0x3376270
	public UIWidget GetGuideWidget() { }

	// RVA: 0x33762D0 Offset: 0x33762D0 VA: 0x33762D0
	public void .ctor() { }

	// RVA: 0x3376358 Offset: 0x3376358 VA: 0x3376358
	public void <>iFixBaseProxy_OnUIInit() { }
}
