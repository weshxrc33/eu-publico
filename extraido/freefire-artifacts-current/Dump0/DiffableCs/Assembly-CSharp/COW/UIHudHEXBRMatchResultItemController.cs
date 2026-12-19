// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudHEXBRMatchResultItemController : UIHudNormalMatchResultItemController // TypeDefIndex: 17831
{

	// Fields
	private const int MaxBuildIconCount = 5;
	private uint[] m_BuildCardIds; // 0x340
	private UIHexBRBuildTipsController m_BuildTips; // 0x348
	private UIClickMask m_BuildTipsClickMask; // 0x350

	// Methods

	// RVA: 0x246BE94 Offset: 0x246BE94 VA: 0x246BE94
	public static ResourceID GetResourceID() { }

	// RVA: 0x246BF40 Offset: 0x246BF40 VA: 0x246BF40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x246C0F0 Offset: 0x246C0F0 VA: 0x246C0F0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x246C2A4 Offset: 0x246C2A4 VA: 0x246C2A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x246C3C0 Offset: 0x246C3C0 VA: 0x246C3C0 Slot: 96
	protected override void UpdateBadgeInfo(TeammateStats data) { }

	// RVA: 0x246C42C Offset: 0x246C42C VA: 0x246C42C
	private void UpdateBuildInfo(TeammateStats data) { }

	// RVA: 0x246CDC0 Offset: 0x246CDC0 VA: 0x246CDC0
	private void OnBuildBadgeClick(GameObject go) { }

	// RVA: 0x246CEAC Offset: 0x246CEAC VA: 0x246CEAC
	private void ShowBuildTips() { }

	// RVA: 0x246D42C Offset: 0x246D42C VA: 0x246D42C
	private void SetupBuildTipsClickMask() { }

	// RVA: 0x246D6C4 Offset: 0x246D6C4 VA: 0x246D6C4
	private void AddBuildAreaToClickMask() { }

	// RVA: 0x246C15C Offset: 0x246C15C VA: 0x246C15C
	private void CloseBuildTips() { }

	// RVA: 0x246D63C Offset: 0x246D63C VA: 0x246D63C
	private void DestroyBuildTipsClickMask() { }

	// RVA: 0x246D194 Offset: 0x246D194 VA: 0x246D194
	private List<IHexBuildCardInfo> BuildSelectedBuildDatas() { }

	// RVA: 0x246CC14 Offset: 0x246CC14 VA: 0x246CC14
	private void ClearBadgeGameObjects() { }

	// RVA: 0x246D95C Offset: 0x246D95C VA: 0x246D95C
	public void .ctor() { }

	// RVA: 0x246D964 Offset: 0x246D964 VA: 0x246D964
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x246D96C Offset: 0x246D96C VA: 0x246D96C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x246D974 Offset: 0x246D974 VA: 0x246D974
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x246D97C Offset: 0x246D97C VA: 0x246D97C
	public void <>iFixBaseProxy_UpdateBadgeInfo(TeammateStats P0) { }
}
