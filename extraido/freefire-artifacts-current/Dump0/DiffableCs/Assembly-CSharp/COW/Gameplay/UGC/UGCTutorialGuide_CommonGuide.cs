// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialGuide_CommonGuide : UGCTutorialGuideBase // TypeDefIndex: 33190
{

	// Fields
	private const int DEFAULT_DEPTH_OFFSET = 2;
	private TutorialUIType m_DisplayType; // 0x1C
	private bool m_IsValidType; // 0x20
	private bool m_ShowSuccess; // 0x21
	private UICommonGuideController m_Controller; // 0x28
	private UGCTutorialGuideParam_CommonGuide m_Param; // 0x30

	// Methods

	// RVA: 0x58BA210 Offset: 0x58BA210 VA: 0x58BA210 Slot: 5
	protected override void OnInit() { }

	// RVA: 0x58BA87C Offset: 0x58BA87C VA: 0x58BA87C Slot: 6
	protected override void OnShow(Action onComplete) { }

	// RVA: 0x58BCC4C Offset: 0x58BCC4C VA: 0x58BCC4C Slot: 7
	protected override void OnHide() { }

	// RVA: 0x58BCE94 Offset: 0x58BCE94 VA: 0x58BCE94 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x58BCEFC Offset: 0x58BCEFC VA: 0x58BCEFC
	public void LiftGuideDepthAboveMaskIfNeeded(int maskDepth) { }

	// RVA: 0x58BB830 Offset: 0x58BB830 VA: 0x58BB830
	private GameObject ResolveTargetObject() { }

	// RVA: 0x58BB8C0 Offset: 0x58BB8C0 VA: 0x58BB8C0
	private bool TryResolveVirtualCircleTarget(GameObject targetObject, out Vector3 localPos, out float radius) { }

	[IDTag(1)]
	// RVA: 0x58BC9BC Offset: 0x58BC9BC VA: 0x58BC9BC
	private void LiftGuideDepthAbovePopupIfNeeded(UIWidget targetWidget) { }

	[IDTag(0)]
	// RVA: 0x58BC774 Offset: 0x58BC774 VA: 0x58BC774
	private void LiftGuideDepthAbovePopupIfNeeded(GameObject targetObject) { }

	// RVA: 0x58BD3C8 Offset: 0x58BD3C8 VA: 0x58BD3C8
	private void LiftGuideDepthAtLeast(int targetGuideDepth, string reason) { }

	// RVA: 0x58BC0B4 Offset: 0x58BC0B4 VA: 0x58BC0B4
	private void TryShowStandaloneArrow(UIAnchor.Side side) { }

	// RVA: 0x58BDA8C Offset: 0x58BDA8C VA: 0x58BDA8C
	private Camera GetGameCamera() { }

	// RVA: 0x58BB698 Offset: 0x58BB698 VA: 0x58BB698
	private Vector3 ParseVector(string xStr, string yStr) { }

	// RVA: 0x58BD9CC Offset: 0x58BD9CC VA: 0x58BD9CC
	private bool TryParsePositiveFloat(string value, out float result) { }

	// RVA: 0x58BD124 Offset: 0x58BD124 VA: 0x58BD124
	private int ParseDepthOffset() { }

	// RVA: 0x58BBE50 Offset: 0x58BBE50 VA: 0x58BBE50
	private UIAnchor.Side ParseAnchorSide(string sideStr) { }

	// RVA: 0x58B5B4C Offset: 0x58B5B4C VA: 0x58B5B4C
	public void .ctor() { }

	// RVA: 0x58BDCE8 Offset: 0x58BDCE8 VA: 0x58BDCE8
	public void <>iFixBaseProxy_OnInit() { }

	// RVA: 0x58BDD44 Offset: 0x58BDD44 VA: 0x58BDD44
	public void <>iFixBaseProxy_OnDispose() { }
}
