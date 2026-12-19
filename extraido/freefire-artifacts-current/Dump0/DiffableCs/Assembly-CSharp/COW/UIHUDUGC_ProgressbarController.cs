// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_ProgressbarController : UIHudNameBaseController, IUIHUDBaseController // TypeDefIndex: 19648
{

	// Fields
	private UIHUDUGC_ProgressbarView m_View; // 0x108
	private UGCProgressbarHudRepItem m_Component; // 0x110
	private string TrackEntityID; // 0x118
	private Transform TrackObject; // 0x120
	private Vector3 PositionOffset; // 0x128
	protected Dictionary<UIPanel, int> m_PanelDepth; // 0x138
	private UGCInternalHudRepItem m_UGCInternalHudRepItem; // 0x140

	// Methods

	// RVA: 0x2C9CDCC Offset: 0x2C9CDCC VA: 0x2C9CDCC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C9CE78 Offset: 0x2C9CE78 VA: 0x2C9CE78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C9D020 Offset: 0x2C9D020 VA: 0x2C9D020 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C9D130 Offset: 0x2C9D130 VA: 0x2C9D130 Slot: 78
	public void SetEntityID(string entityID) { }

	// RVA: 0x2C9D08C Offset: 0x2C9D08C VA: 0x2C9D08C Slot: 79
	public void DestroyEntity() { }

	// RVA: 0x2C9D634 Offset: 0x2C9D634 VA: 0x2C9D634
	private void OnDepthChanged(int cur) { }

	// RVA: 0x2C9D8D0 Offset: 0x2C9D8D0 VA: 0x2C9D8D0
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C9D940 Offset: 0x2C9D940 VA: 0x2C9D940
	private void OnFollowTargetChange(string cur) { }

	// RVA: 0x2C9D9B0 Offset: 0x2C9D9B0 VA: 0x2C9D9B0
	private void OnColorChange(int cur) { }

	// RVA: 0x2C9DA64 Offset: 0x2C9DA64 VA: 0x2C9DA64
	private void OnHUDLengthChange(int cur) { }

	// RVA: 0x2C9DAFC Offset: 0x2C9DAFC VA: 0x2C9DAFC
	private void OnCurrentValueChange(float cur) { }

	// RVA: 0x2C9DB98 Offset: 0x2C9DB98 VA: 0x2C9DB98
	private void OnOffsetChange(Vector3 cur) { }

	// RVA: 0x2C9DC30 Offset: 0x2C9DC30 VA: 0x2C9DC30 Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x2C9DC90 Offset: 0x2C9DC90 VA: 0x2C9DC90 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2C9DCF0 Offset: 0x2C9DCF0 VA: 0x2C9DCF0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2C9DF94 Offset: 0x2C9DF94 VA: 0x2C9DF94 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2C9DFF0 Offset: 0x2C9DFF0 VA: 0x2C9DFF0
	public void .ctor() { }

	// RVA: 0x2C9DFF8 Offset: 0x2C9DFF8 VA: 0x2C9DFF8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C9E000 Offset: 0x2C9E000 VA: 0x2C9E000
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C9E008 Offset: 0x2C9E008 VA: 0x2C9E008
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x2C9E010 Offset: 0x2C9E010 VA: 0x2C9E010
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2C9E018 Offset: 0x2C9E018 VA: 0x2C9E018
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x2C9E020 Offset: 0x2C9E020 VA: 0x2C9E020
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }
}
