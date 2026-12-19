// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILeaderBoardTitleCommonController : UIBaseController // TypeDefIndex: 22470
{

	// Fields
	private UILeaderBoardTitleCommonView m_View; // 0xB0
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xB8
	private Action m_Action; // 0xC0
	private Vector3 m_IconScale; // 0xC8
	private UILeaderBoardTitleIconController m_IconCtrl; // 0xD8
	private UIHudBooyahBountyLeaderBoardTitleController m_BooyahBountyTitle; // 0xE0
	private Vector3 m_CommonBtnLocalPos; // 0xE8
	private Vector3 m_TitleCommonLocalPos; // 0xF4
	private const float SCROLL_SHOW_ITEM_TIME = 3;
	private int m_CurrentScrollShowIndex; // 0x100
	private uint m_DelayShowNextScrollItem; // 0x104
	private GameObject m_TitleCommonVFX; // 0x108
	private VisualInstanceHolder m_TitleCommonVFXHodler; // 0x110
	private List<GameObject> m_ScrollShowItemList; // 0x118
	private bool m_HasAddLeadboardAndCommonTitleToScroll; // 0x120
	private bool m_IsLeaderboardTitle; // 0x121

	// Properties
	private List<GameObject> ScrollShowItemList { get; }
	public bool IsLeaderboardTitle { get; }

	// Methods

	// RVA: 0x3B0BEC0 Offset: 0x3B0BEC0 VA: 0x3B0BEC0
	private List<GameObject> get_ScrollShowItemList() { }

	// RVA: 0x3B0BF8C Offset: 0x3B0BF8C VA: 0x3B0BF8C
	public bool get_IsLeaderboardTitle() { }

	// RVA: 0x3B0BFE4 Offset: 0x3B0BFE4 VA: 0x3B0BFE4 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3B0C040 Offset: 0x3B0C040 VA: 0x3B0C040
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B0C0EC Offset: 0x3B0C0EC VA: 0x3B0C0EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B0C394 Offset: 0x3B0C394 VA: 0x3B0C394 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B0C4A8 Offset: 0x3B0C4A8 VA: 0x3B0C4A8
	private void OnLeaderBoardTitleCommonBtnClick() { }

	[IDTag(1)]
	// RVA: 0x3B0C524 Offset: 0x3B0C524 VA: 0x3B0C524
	public void SetData(uint rank, string region, string name, ELeaderBoardTitleIconType iconType, Action actionEvent, ELeaderBoardTitleIconScale scaleType = 0) { }

	[IDTag(0)]
	// RVA: 0x3B0D040 Offset: 0x3B0D040 VA: 0x3B0D040
	public void SetData(LeaderBoardTitleShowingParams showParams, Action actionEvent, ELeaderBoardTitleIconScale scaleType = 0) { }

	// RVA: 0x3B0D500 Offset: 0x3B0D500 VA: 0x3B0D500
	public void SetBooyahBountyData(string title) { }

	// RVA: 0x3B0D810 Offset: 0x3B0D810 VA: 0x3B0D810
	public void SetTitleData(uint titleId) { }

	// RVA: 0x3B0DC44 Offset: 0x3B0DC44 VA: 0x3B0DC44 Slot: 40
	public override void Hide() { }

	// RVA: 0x3B0DCC4 Offset: 0x3B0DCC4 VA: 0x3B0DCC4
	public void AdjustCommonBtnLocalPos() { }

	// RVA: 0x3B0DD6C Offset: 0x3B0DD6C VA: 0x3B0DD6C
	internal bool TryGetVisibleLeaderboardBackground(out UIWidget background) { }

	// RVA: 0x3B0DF30 Offset: 0x3B0DF30 VA: 0x3B0DF30
	public Vector2 GetBGSize() { }

	// RVA: 0x3B0DFF0 Offset: 0x3B0DFF0 VA: 0x3B0DFF0
	public void SetVFXVisibility(bool isVisible) { }

	// RVA: 0x3B0E1CC Offset: 0x3B0E1CC VA: 0x3B0E1CC
	public void PlayLeaderboardCommonAnim() { }

	// RVA: 0x3B0E234 Offset: 0x3B0E234 VA: 0x3B0E234
	public float GetLeadrboardCommonAnimTime() { }

	// RVA: 0x3B0E334 Offset: 0x3B0E334 VA: 0x3B0E334
	public float GetTitleCommonShowTime() { }

	// RVA: 0x3B0E38C Offset: 0x3B0E38C VA: 0x3B0E38C
	public UIButton GetClickButton() { }

	// RVA: 0x3B0E3F4 Offset: 0x3B0E3F4 VA: 0x3B0E3F4
	public void SetView(UILeaderBoardTitleCommonView view) { }

	// RVA: 0x3B0E474 Offset: 0x3B0E474 VA: 0x3B0E474
	public void Init() { }

	// RVA: 0x3B0E550 Offset: 0x3B0E550 VA: 0x3B0E550
	public void SetDataAndIcon(LeaderBoardTitleShowingParams showParams, ELeaderBoardTitleIconScale scaleType = 5) { }

	// RVA: 0x3B0CE48 Offset: 0x3B0CE48 VA: 0x3B0CE48
	private void InitScrollShowItemList() { }

	// RVA: 0x3B0EA38 Offset: 0x3B0EA38 VA: 0x3B0EA38
	private void DelayShowNextScrollItem() { }

	// RVA: 0x3B0EB6C Offset: 0x3B0EB6C VA: 0x3B0EB6C
	public void .ctor() { }

	// RVA: 0x3B0EC68 Offset: 0x3B0EC68 VA: 0x3B0EC68
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3B0ECE4 Offset: 0x3B0ECE4 VA: 0x3B0ECE4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B0ECEC Offset: 0x3B0ECEC VA: 0x3B0ECEC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B0ECF4 Offset: 0x3B0ECF4 VA: 0x3B0ECF4
	public void <>iFixBaseProxy_Hide() { }
}
