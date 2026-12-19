// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UISPHudMatchResultController : UIBaseController // TypeDefIndex: 32247
{

	// Fields
	private const int SOLO_TOP_COUNT = 4;
	private const int DUO_TOP_COUNT = 4;
	private const int QUAD_TOP_COUNT = 3;
	private UISPHudMatchResultView m_View; // 0xB0
	private MHDHIJFMCHE m_CurrentGroupMode; // 0xB8
	private int m_TopCount; // 0xBC
	private float m_OriginalScrollViewHeight; // 0xC0
	private float m_OriginalScrollViewYPosition; // 0xC4
	private float m_RealScrollViewHeight; // 0xC8
	private bool m_IsScrollViewMoving; // 0xCC

	// Methods

	// RVA: 0x55AD324 Offset: 0x55AD324 VA: 0x55AD324
	public static ResourceID GetResourceID() { }

	// RVA: 0x55AD3D0 Offset: 0x55AD3D0 VA: 0x55AD3D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55AE674 Offset: 0x55AE674 VA: 0x55AE674
	private void OnScrollViewDragStarted() { }

	// RVA: 0x55AE7C8 Offset: 0x55AE7C8 VA: 0x55AE7C8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x55AE944 Offset: 0x55AE944 VA: 0x55AE944
	private void OnScrollViewTWPositionFinish() { }

	// RVA: 0x55AEA54 Offset: 0x55AEA54 VA: 0x55AEA54
	private void OnScrollViewTWAlphaFinish() { }

	// RVA: 0x55AEB9C Offset: 0x55AEB9C VA: 0x55AEB9C
	private void OnScrollViewQuadTWPositionFinish() { }

	// RVA: 0x55AECAC Offset: 0x55AECAC VA: 0x55AECAC
	private void OnScrollViewQuadTWAlphaFinish() { }

	// RVA: 0x55AEDF4 Offset: 0x55AEDF4 VA: 0x55AEDF4
	public void Update() { }

	// RVA: 0x55AEF0C Offset: 0x55AEF0C VA: 0x55AEF0C
	private void OnBackToLobbyButtonClick() { }

	// RVA: 0x55AF034 Offset: 0x55AF034 VA: 0x55AF034
	private void BackBtnTriggered() { }

	// RVA: 0x55AF124 Offset: 0x55AF124 VA: 0x55AF124
	private void OnBackBtnClick() { }

	// RVA: 0x55ADB0C Offset: 0x55ADB0C VA: 0x55ADB0C
	private void RefreshUI() { }

	// RVA: 0x55B029C Offset: 0x55B029C VA: 0x55B029C
	public void .ctor() { }

	// RVA: 0x55B0324 Offset: 0x55B0324 VA: 0x55B0324
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55B032C Offset: 0x55B032C VA: 0x55B032C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
