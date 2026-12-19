// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPDMRankController : UIBaseController // TypeDefIndex: 21754
{

	// Fields
	private UIHudPDMRankView m_View; // 0xB0
	private UIHudPDMRankItemController m_SelfController; // 0xB8
	private Dictionary<HMGPJFPFGNN, UIHudPDMRankItemController> m_DicControllers; // 0xC0
	private int m_CurrentRank; // 0xC8
	private int m_LastRank; // 0xCC
	private bool m_IsAnimPlaying; // 0xD0
	private bool m_NeedRefresh; // 0xD1
	private bool m_IsAnimUp; // 0xD2
	private bool m_IsSecondAnim; // 0xD3
	private bool m_IsSelfInAnim; // 0xD4
	private TweenPosition m_SelfTweenPosition; // 0xD8
	private Vector3 m_AnimTarget; // 0xE0
	private Vector3 m_AnimVelocity; // 0xEC
	private Action m_AnimAction; // 0xF8
	private Action m_Anim2Action; // 0x100
	private float m_WaitTime; // 0x108
	private Queue<HMGPJFPFGNN> m_AddPlayerQueue; // 0x110
	private Vector3 m_ShadowScale; // 0x118
	private const int WaitFrame = 2;
	private int m_WaitFrame; // 0x124
	private List<Transform> cachedTransforms; // 0x128

	// Methods

	// RVA: 0x377B4E8 Offset: 0x377B4E8 VA: 0x377B4E8
	public static ResourceID GetResourceID() { }

	// RVA: 0x377B594 Offset: 0x377B594 VA: 0x377B594 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x377B9C8 Offset: 0x377B9C8 VA: 0x377B9C8
	private void OnEnable() { }

	// RVA: 0x377BFDC Offset: 0x377BFDC VA: 0x377BFDC
	private void Update() { }

	// RVA: 0x377C8A0 Offset: 0x377C8A0 VA: 0x377C8A0
	public void OnAddPlayer(GEvent param) { }

	// RVA: 0x377C2E4 Offset: 0x377C2E4 VA: 0x377C2E4
	private void SetPlayerInfo(HMGPJFPFGNN pId) { }

	[IDTag(0)]
	// RVA: 0x377D4FC Offset: 0x377D4FC VA: 0x377D4FC
	private void OnCommonPlayerStatsChanged(uint playerID) { }

	[IDTag(1)]
	// RVA: 0x377D5C8 Offset: 0x377D5C8 VA: 0x377D5C8
	private void OnCommonPlayerStatsChanged(uint playerID, int value) { }

	// RVA: 0x377BC9C Offset: 0x377BC9C VA: 0x377BC9C
	private void RefreshView(bool needAnim = false) { }

	// RVA: 0x377D8EC Offset: 0x377D8EC VA: 0x377D8EC
	private void OnSelfChanged() { }

	// RVA: 0x377C744 Offset: 0x377C744 VA: 0x377C744
	private void OnAnimEnd() { }

	// RVA: 0x377DEFC Offset: 0x377DEFC VA: 0x377DEFC
	private void PlayRankAnim() { }

	// RVA: 0x377DD88 Offset: 0x377DD88 VA: 0x377DD88
	private void PlayTweenPosition(Vector3 to, float duration, EventDelegate.Callback end) { }

	// RVA: 0x377E28C Offset: 0x377E28C VA: 0x377E28C
	private void OnTotalAnimFinished() { }

	// RVA: 0x377E548 Offset: 0x377E548 VA: 0x377E548
	private void OnMiddleAnimFunc() { }

	// RVA: 0x377CC34 Offset: 0x377CC34 VA: 0x377CC34
	private void RefreshRank(bool dataChanged = false) { }

	// RVA: 0x377EC50 Offset: 0x377EC50 VA: 0x377EC50
	private int ItemCompareWithPlayerID(Transform item1, Transform item2) { }

	// RVA: 0x377E888 Offset: 0x377E888 VA: 0x377E888
	private Vector3 CalculateMiddlePosition() { }

	// RVA: 0x377F26C Offset: 0x377F26C VA: 0x377F26C
	public void .ctor() { }

	// RVA: 0x377F448 Offset: 0x377F448 VA: 0x377F448
	public void <>iFixBaseProxy_OnUIInit() { }
}
