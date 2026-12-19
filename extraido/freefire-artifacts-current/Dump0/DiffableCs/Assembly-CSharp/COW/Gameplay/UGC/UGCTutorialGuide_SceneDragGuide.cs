// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialGuide_SceneDragGuide : UGCTutorialGuideBase // TypeDefIndex: 33193
{

	// Fields
	private UGCTutorialGuideParam_SceneDragGuide m_Param; // 0x20
	private bool m_ShowSuccess; // 0x28
	private UICommonGuideController m_Controller; // 0x30
	private const string HINT_ANCHOR_START = "Start";
	private const string HINT_ANCHOR_END = "End";

	// Methods

	// RVA: 0x58C03D0 Offset: 0x58C03D0 VA: 0x58C03D0 Slot: 5
	protected override void OnInit() { }

	// RVA: 0x58C0774 Offset: 0x58C0774 VA: 0x58C0774 Slot: 6
	protected override void OnShow(Action onComplete) { }

	// RVA: 0x58C232C Offset: 0x58C232C VA: 0x58C232C Slot: 7
	protected override void OnHide() { }

	// RVA: 0x58C2574 Offset: 0x58C2574 VA: 0x58C2574 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x58C189C Offset: 0x58C189C VA: 0x58C189C
	private bool TryResolveEndpoint(string widgetKey, string posKey, bool hasDirectWorldPos, Vector3 directWorldPos, string label, Camera gameCamera, Camera uiCamera, Transform uiRoot, out Vector3 handLocal) { }

	// RVA: 0x58C2024 Offset: 0x58C2024 VA: 0x58C2024
	private void TryApplyHintEndpointOffset(Vector3 handFrom, Vector3 handTo) { }

	// RVA: 0x58C25DC Offset: 0x58C25DC VA: 0x58C25DC
	private bool TryResolveHintAnchorEndpoint(string endpoint, Vector3 handFrom, Vector3 handTo, out Vector3 anchorLocal) { }

	// RVA: 0x58C28E8 Offset: 0x58C28E8 VA: 0x58C28E8
	private bool TryParseHintOffset(out Vector3 offset) { }

	// RVA: 0x58C2A68 Offset: 0x58C2A68 VA: 0x58C2A68
	private bool TryParseOptionalFloat(string rawValue, string fieldName, out float value) { }

	// RVA: 0x58C1640 Offset: 0x58C1640 VA: 0x58C1640
	private Camera GetGameCamera() { }

	// RVA: 0x58C1E24 Offset: 0x58C1E24 VA: 0x58C1E24
	private UIAnchor.Side ParseAnchorSide(string sideStr) { }

	// RVA: 0x58B5B54 Offset: 0x58B5B54 VA: 0x58B5B54
	public void .ctor() { }

	// RVA: 0x58C2D00 Offset: 0x58C2D00 VA: 0x58C2D00
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x58C2D5C Offset: 0x58C2D5C VA: 0x58C2D5C
	public void <>iFixBaseProxy_OnDispose() { }
}
