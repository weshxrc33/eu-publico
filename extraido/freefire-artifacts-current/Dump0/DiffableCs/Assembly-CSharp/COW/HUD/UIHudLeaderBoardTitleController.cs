// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
public class UIHudLeaderBoardTitleController : UIHudNameBaseController // TypeDefIndex: 32191
{

	// Fields
	private UILeaderBoardTitleCommonView m_View; // 0x108
	private UILeaderBoardTitleIconController m_IconCtrl; // 0x110
	private UIPanel m_Panel; // 0x118
	private bool m_IsAutoShow; // 0x120
	private bool m_HasLeaderboardData; // 0x121
	private bool m_IsLeaderboardTitle; // 0x122
	private bool m_Alive; // 0x123
	private HMGPJFPFGNN m_PlayerID; // 0x128
	private bool m_IsLocalPlayer; // 0x140
	private Vector3 m_IconOffset; // 0x144
	private Vector3 m_LeaderBoardTitleCommonBtnLocalPos; // 0x150
	private Vector3 m_TitleCommonLocalPos; // 0x15C
	private Vector3 m_IconScale; // 0x168
	private const int m_RegionFontSize = 20;
	private const UILabel.Overflow m_RegionFontOverfolwMethod = 0;
	private UIHudBooyahBountyLeaderBoardTitleController m_BooyahBountyTitle; // 0x178
	private const float SCROLL_SHOW_ITEM_TIME = 3;
	private int m_CurrentScrollShowIndex; // 0x180
	private uint m_DelayShowNextScrollItem; // 0x184
	private GameObject m_TitleCommonVFX; // 0x188
	private VisualInstanceHolder m_TitleCommonVFXHodler; // 0x190
	private List<GameObject> m_ScrollShowItemList; // 0x198
	private bool m_HasAddLeadboardAndCommonTitleToScroll; // 0x1A0
	private int m_LastPositionUpdateFrame; // 0x1A4
	private int m_LastValidPositionFrame; // 0x1A8

	// Properties
	private List<GameObject> ScrollShowItemList { get; }

	// Methods

	// RVA: 0x5574650 Offset: 0x5574650 VA: 0x5574650
	private List<GameObject> get_ScrollShowItemList() { }

	// RVA: 0x557471C Offset: 0x557471C VA: 0x557471C
	public static ResourceID GetResourceID() { }

	// RVA: 0x55747C8 Offset: 0x55747C8 VA: 0x55747C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x5574AE4 Offset: 0x5574AE4 VA: 0x5574AE4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x5574BF8 Offset: 0x5574BF8 VA: 0x5574BF8 Slot: 66
	protected override void LateUpdate() { }

	// RVA: 0x5574CA0 Offset: 0x5574CA0 VA: 0x5574CA0
	private void UpdatePositionForCurrentFrame() { }

	// RVA: 0x5574D20 Offset: 0x5574D20 VA: 0x5574D20 Slot: 67
	protected override void UpdateNamePosition() { }

	// RVA: 0x5574F9C Offset: 0x5574F9C VA: 0x5574F9C Slot: 57
	protected override bool NeedAutoScaleByDistance() { }

	// RVA: 0x5574FFC Offset: 0x5574FFC VA: 0x5574FFC Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x55752F0 Offset: 0x55752F0 VA: 0x55752F0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x55755D0 Offset: 0x55755D0 VA: 0x55755D0
	private Vector3 GetOffset() { }

	// RVA: 0x5575468 Offset: 0x5575468 VA: 0x5575468
	private Vector3 GetRefPos(Player p) { }

	// RVA: 0x5575728 Offset: 0x5575728 VA: 0x5575728
	private void RecycleUI() { }

	// RVA: 0x5575838 Offset: 0x5575838 VA: 0x5575838
	private void SetData(InGameLeaderBoardTitleInfo info, TitleAccountParams titleAccountParams, ELeaderboardTitleShowOrder order) { }

	// RVA: 0x5575CDC Offset: 0x5575CDC VA: 0x5575CDC
	private void SetTitleData(uint titleId) { }

	// RVA: 0x5576044 Offset: 0x5576044 VA: 0x5576044
	private void SetBooyahBountyData(string title) { }

	// RVA: 0x5576374 Offset: 0x5576374 VA: 0x5576374
	private void InitScrollShowItemList() { }

	// RVA: 0x557652C Offset: 0x557652C VA: 0x557652C
	private void DelayShowNextScrollItem() { }

	// RVA: 0x5576658 Offset: 0x5576658 VA: 0x5576658
	internal bool TryGetVisibleLeaderboardBackground(HMGPJFPFGNN playerId, out UIWidget background) { }

	// RVA: 0x55768B8 Offset: 0x55768B8 VA: 0x55768B8
	public void BindTarget(HMGPJFPFGNN pId, bool isAutoShow = true, bool isLeaderboardTitle = true) { }

	// RVA: 0x5576DD4 Offset: 0x5576DD4 VA: 0x5576DD4
	public void UnBindTarget() { }

	// RVA: 0x5576F24 Offset: 0x5576F24 VA: 0x5576F24
	public void SetPanelDepth(int depth) { }

	// RVA: 0x5577040 Offset: 0x5577040 VA: 0x5577040
	public void PlayLeaderboardCommonAnim() { }

	// RVA: 0x55770EC Offset: 0x55770EC VA: 0x55770EC
	public float GetLeadrboardCommonAnimTime() { }

	// RVA: 0x55771EC Offset: 0x55771EC VA: 0x55771EC
	public float GetTitleCommonShowTime() { }

	// RVA: 0x5577244 Offset: 0x5577244 VA: 0x5577244
	public void .ctor() { }

	// RVA: 0x5577330 Offset: 0x5577330 VA: 0x5577330
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5577338 Offset: 0x5577338 VA: 0x5577338
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x5577340 Offset: 0x5577340 VA: 0x5577340
	public void <>iFixBaseProxy_LateUpdate() { }

	// RVA: 0x5577348 Offset: 0x5577348 VA: 0x5577348
	public void <>iFixBaseProxy_UpdateNamePosition() { }

	// RVA: 0x5577350 Offset: 0x5577350 VA: 0x5577350
	public bool <>iFixBaseProxy_NeedAutoScaleByDistance() { }

	// RVA: 0x5577358 Offset: 0x5577358 VA: 0x5577358
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x5577360 Offset: 0x5577360 VA: 0x5577360
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
