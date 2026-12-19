// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudBuffPopOverController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21196
{

	// Fields
	private UIHudBuffPopOverView m_View; // 0xB0
	private List<UIHudPlayerDebuffDetailItem> m_DebuffDetailItems; // 0xB8
	private UIClickMask m_ClickMask; // 0xC0
	private UIWidget m_EntryMaskContainer; // 0xC8
	private BuffPopOverType m_BuffType; // 0xD0
	private const int MaxHeight = 300;
	private int m_SpeicalCount; // 0xD4
	private int m_ChildBuffCount; // 0xD8
	private int m_preContentHeight; // 0xDC
	private float m_MinEdgeDistance; // 0xE0
	private float m_ContainerSpacing; // 0xE4

	// Methods

	// RVA: 0x3453A44 Offset: 0x3453A44 VA: 0x3453A44
	public static ResourceID GetResourceID() { }

	// RVA: 0x3453AF0 Offset: 0x3453AF0 VA: 0x3453AF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3453ED4 Offset: 0x3453ED4 VA: 0x3453ED4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3453F3C Offset: 0x3453F3C VA: 0x3453F3C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x34545DC Offset: 0x34545DC VA: 0x34545DC
	private bool OnEscapeClick() { }

	// RVA: 0x3454678 Offset: 0x3454678 VA: 0x3454678 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x34546DC Offset: 0x34546DC VA: 0x34546DC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x345477C Offset: 0x345477C VA: 0x345477C Slot: 45
	protected override void RefreshVisibility(bool move = false) { }

	// RVA: 0x34548D8 Offset: 0x34548D8 VA: 0x34548D8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3454A0C Offset: 0x3454A0C VA: 0x3454A0C
	public void ShowNormalBuff(List<ulong> list, Vector3 pos, BuffPopOverType type, bool up) { }

	// RVA: 0x3454EC0 Offset: 0x3454EC0 VA: 0x3454EC0
	public void ShowSpeicalBuffs(List<BuffShowTipsData> slist, List<ulong> list, List<ulong> parentBuffList, Vector3 pos, BuffPopOverType type, bool up) { }

	// RVA: 0x34557A8 Offset: 0x34557A8 VA: 0x34557A8
	public void ShowDebuffs(Vector3 pos, BuffPopOverType type, bool up) { }

	// RVA: 0x3454FC8 Offset: 0x3454FC8 VA: 0x3454FC8
	private void UpdateSpecialBuffs(List<BuffShowTipsData> slist) { }

	// RVA: 0x34552F8 Offset: 0x34552F8 VA: 0x34552F8
	private void UpdateChildBuffs(List<ulong> parentBuffList) { }

	// RVA: 0x34544D4 Offset: 0x34544D4 VA: 0x34544D4
	public void AddMaskContainer(UIWidget container) { }

	// RVA: 0x3455EA4 Offset: 0x3455EA4 VA: 0x3455EA4
	internal void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x3455C08 Offset: 0x3455C08 VA: 0x3455C08
	private void CreateDetailItems(int count) { }

	// RVA: 0x3455F20 Offset: 0x3455F20 VA: 0x3455F20
	private void UpdateDetailItems(List<ulong> infos, ref int contentHeight) { }

	// RVA: 0x3454AE4 Offset: 0x3454AE4 VA: 0x3454AE4
	private void UpdateBuffs(List<ulong> infos) { }

	// RVA: 0x3454104 Offset: 0x3454104 VA: 0x3454104
	private void SetContent(int contentHeight, int count) { }

	// RVA: 0x3456224 Offset: 0x3456224 VA: 0x3456224
	public bool OnUpdateGunBuff(List<ulong> list) { }

	// RVA: 0x3456358 Offset: 0x3456358 VA: 0x3456358
	public bool OnUpdateBuff(List<ulong> list, List<BuffShowTipsData> datas, List<ulong> parentBuffList) { }

	// RVA: 0x34564EC Offset: 0x34564EC VA: 0x34564EC
	public bool OnUpdateDebuff() { }

	// RVA: 0x3455870 Offset: 0x3455870 VA: 0x3455870
	private void UpdateDebuffs() { }

	// RVA: 0x3454BC4 Offset: 0x3454BC4 VA: 0x3454BC4
	private void SetContainer(Vector3 pos, bool up) { }

	// RVA: 0x34543E0 Offset: 0x34543E0 VA: 0x34543E0
	private void UpdateMaskContainer() { }

	// RVA: 0x3456A90 Offset: 0x3456A90 VA: 0x3456A90
	public void TryChangePos(bool up) { }

	// RVA: 0x3456660 Offset: 0x3456660 VA: 0x3456660
	private UIHudBuffPopOverController.ScreenQuadrant GetScreenQuadrant(Vector3 screenPos, Vector2 screenCenter) { }

	// RVA: 0x3456724 Offset: 0x3456724 VA: 0x3456724
	private Vector3 CalculatePopupOffset(UIHudBuffPopOverController.ScreenQuadrant quadrant, float popupWidth, float popupHeight) { }

	// RVA: 0x345686C Offset: 0x345686C VA: 0x345686C
	private Vector3 ClampToScreenBounds(Vector3 localPos, float popupWidth, float popupHeight) { }

	// RVA: 0x3456B9C Offset: 0x3456B9C VA: 0x3456B9C
	public void .ctor() { }

	// RVA: 0x3456C90 Offset: 0x3456C90 VA: 0x3456C90
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3456C98 Offset: 0x3456C98 VA: 0x3456C98
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3456CA0 Offset: 0x3456CA0 VA: 0x3456CA0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x3456CA8 Offset: 0x3456CA8 VA: 0x3456CA8
	public void <>iFixBaseProxy_RefreshVisibility(bool P0) { }

	// RVA: 0x3456CB0 Offset: 0x3456CB0 VA: 0x3456CB0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ScreenQuadrant // TypeDefIndex: 21195
{

	// Fields
	public int value__; // 0x0
	public const UIHudBuffPopOverController.ScreenQuadrant TopLeft = 0;
	public const UIHudBuffPopOverController.ScreenQuadrant TopRight = 1;
	public const UIHudBuffPopOverController.ScreenQuadrant BottomLeft = 2;
	public const UIHudBuffPopOverController.ScreenQuadrant BottomRight = 3;
}
