// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTutorialTargetGuideController : UIBaseController // TypeDefIndex: 22175
{

	// Fields
	private readonly Color TARGETCOLOR; // 0xAC
	private readonly int TARGETOFFSET; // 0xBC
	private UIHudTutorialTargetGuideView m_View; // 0xC0
	private Camera m_FollowCamera; // 0xC8
	private FollowCamera m_FollowCameraComponent; // 0xD0
	private Camera m_UICamera; // 0xD8
	private UIForceTutorialGameScene m_InGameScene; // 0xE0
	private int m_PrevDistance; // 0xE8
	private StringBuilder m_Distance; // 0xF0
	private HMGPJFPFGNN m_BindPlayer; // 0xF8
	private Vector3 m_BindTargetPos; // 0x110
	private bool m_IsTargetPlayer; // 0x11C
	private bool m_IsActivated; // 0x11D
	private float m_ViewPortBoundary; // 0x120

	// Methods

	// RVA: 0x3993AF0 Offset: 0x3993AF0 VA: 0x3993AF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3993B9C Offset: 0x3993B9C VA: 0x3993B9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3993DC4 Offset: 0x3993DC4 VA: 0x3993DC4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3994160 Offset: 0x3994160 VA: 0x3994160 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3993F34 Offset: 0x3993F34 VA: 0x3993F34
	private void InitCamera() { }

	// RVA: 0x39941C4 Offset: 0x39941C4 VA: 0x39941C4
	private void LateUpdate() { }

	// RVA: 0x399426C Offset: 0x399426C VA: 0x399426C
	private Vector3 GetPosFromPlayer() { }

	// RVA: 0x3994450 Offset: 0x3994450 VA: 0x3994450
	private void UpdateTargetPosition(Vector3 namePos) { }

	// RVA: 0x3994950 Offset: 0x3994950 VA: 0x3994950
	private void SetDistance(int distance) { }

	// RVA: 0x3994A90 Offset: 0x3994A90 VA: 0x3994A90
	public void BindPlayer(HMGPJFPFGNN pID, bool isEnemy = true) { }

	// RVA: 0x3994D10 Offset: 0x3994D10 VA: 0x3994D10
	public void UnbindPlayer() { }

	// RVA: 0x3994DD8 Offset: 0x3994DD8 VA: 0x3994DD8
	public void BindPos(Vector3 pos) { }

	// RVA: 0x3994FC4 Offset: 0x3994FC4 VA: 0x3994FC4
	public void UnbindPos() { }

	// RVA: 0x399503C Offset: 0x399503C VA: 0x399503C
	public void .ctor() { }

	// RVA: 0x3995118 Offset: 0x3995118 VA: 0x3995118
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3995120 Offset: 0x3995120 VA: 0x3995120
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3995128 Offset: 0x3995128 VA: 0x3995128
	public void <>iFixBaseProxy_OnUIDestory() { }
}
