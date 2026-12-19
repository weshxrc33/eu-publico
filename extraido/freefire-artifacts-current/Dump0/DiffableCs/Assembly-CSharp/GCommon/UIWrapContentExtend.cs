// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIWrapContentExtend : UIWrapContentBase // TypeDefIndex: 39425
{

	// Fields
	public int m_columns; // 0x20
	public int itemWidth; // 0x24
	public int itemHeight; // 0x28
	private bool m_ReverseItem; // 0x2C
	private int m_ContentOrigin; // 0x30
	private int m_HorizontalDirection; // 0x34
	private int m_VerticalDirection; // 0x38
	public bool cullContent; // 0x3C
	public int minIndex; // 0x40
	public int maxIndex; // 0x44
	public UIWrapContentExtend.OnInitializeItem onInitializeItem; // 0x48
	private Transform mTrans; // 0x50
	public UIPanel mPanel; // 0x58
	public UIScrollView mScroll; // 0x60
	private bool mHorizontal; // 0x68
	private bool mFirstTime; // 0x69
	private List<Transform> mChildren; // 0x70
	private Dictionary<Transform, int> mItemIndexs; // 0x78
	[CompilerGenerated]
	private bool <ForceResetScroll>k__BackingField; // 0x80
	public static bool EnableWrapContentProtection; // 0x0

	// Properties
	public int HorizontalDirection { get; }
	public int VerticalDirection { get; }
	public bool ForceResetScroll { get; set; }
	public override UIScrollView.Movement ScrollViewMovement { get; }
	public override float CellHeight { get; }
	public override float CellWidth { get; }

	// Methods

	// RVA: 0x73056B8 Offset: 0x73056B8 VA: 0x73056B8
	public int get_HorizontalDirection() { }

	// RVA: 0x73056DC Offset: 0x73056DC VA: 0x73056DC
	public int get_VerticalDirection() { }

	// RVA: 0x73056E4 Offset: 0x73056E4 VA: 0x73056E4
	public void SetContentOrigin(int contentOrigin) { }

	// RVA: 0x7305718 Offset: 0x7305718 VA: 0x7305718
	public void InitEasyList(UIScrollView scrollView, int columns, bool reverseItem = false) { }

	[CompilerGenerated]
	// RVA: 0x7305988 Offset: 0x7305988 VA: 0x7305988
	public bool get_ForceResetScroll() { }

	[CompilerGenerated]
	// RVA: 0x7305990 Offset: 0x7305990 VA: 0x7305990
	public void set_ForceResetScroll(bool value) { }

	// RVA: 0x7305998 Offset: 0x7305998 VA: 0x7305998 Slot: 4
	public override UIScrollView.Movement get_ScrollViewMovement() { }

	// RVA: 0x73059A4 Offset: 0x73059A4 VA: 0x73059A4 Slot: 5
	public override float get_CellHeight() { }

	// RVA: 0x73059B0 Offset: 0x73059B0 VA: 0x73059B0 Slot: 6
	public override float get_CellWidth() { }

	// RVA: 0x73059BC Offset: 0x73059BC VA: 0x73059BC Slot: 7
	protected virtual void Start() { }

	// RVA: 0x7305AE0 Offset: 0x7305AE0 VA: 0x7305AE0
	public void ForceSetMoveDelegate() { }

	// RVA: 0x7305C04 Offset: 0x7305C04 VA: 0x7305C04 Slot: 8
	public virtual void ResetChilds(bool resetScroll = true, bool resortChildren = true) { }

	// RVA: 0x7305F50 Offset: 0x7305F50 VA: 0x7305F50 Slot: 9
	public virtual void Refresh() { }

	// RVA: 0x7306068 Offset: 0x7306068 VA: 0x7306068 Slot: 10
	protected virtual void OnMove(UIPanel panel) { }

	// RVA: 0x7306990 Offset: 0x7306990 VA: 0x7306990
	public void ReplaceChild(Transform oldChild, Transform newChild) { }

	// RVA: 0x7306AB0 Offset: 0x7306AB0 VA: 0x7306AB0
	public void RemoveChildren(HashSet<Transform> children2Remove) { }

	// RVA: 0x7306CC4 Offset: 0x7306CC4 VA: 0x7306CC4
	private int SortHorizontalByContentOrigin(Transform a, Transform b) { }

	// RVA: 0x7306DD4 Offset: 0x7306DD4 VA: 0x7306DD4
	private int SortVerticalByContentOrigin(Transform a, Transform b) { }

	// RVA: 0x7305C30 Offset: 0x7305C30 VA: 0x7305C30
	public void SortBasedOnScrollMovement(bool resetScroll = true, bool resortChildren = true) { }

	// RVA: 0x7307038 Offset: 0x7307038 VA: 0x7307038
	public void SortAlphabetically() { }

	// RVA: 0x730580C Offset: 0x730580C VA: 0x730580C
	protected bool CacheScrollView() { }

	// RVA: 0x7306E48 Offset: 0x7306E48 VA: 0x7306E48
	private void ResetChildPositions(bool resetScroll = true) { }

	// RVA: 0x730606C Offset: 0x730606C VA: 0x730606C
	public void WrapContent() { }

	// RVA: 0x7307A70 Offset: 0x7307A70 VA: 0x7307A70
	private void OnValidate() { }

	// RVA: 0x7307A84 Offset: 0x7307A84 VA: 0x7307A84 Slot: 11
	protected virtual void UpdateItem(Transform item, int index) { }

	// RVA: 0x73075D8 Offset: 0x73075D8 VA: 0x73075D8
	protected int GetRealIndex(Vector2 itemLocalPosition, bool isNature = false) { }

	// RVA: 0x73078B0 Offset: 0x73078B0 VA: 0x73078B0
	protected int GetFullFillChildrenSize() { }

	// RVA: 0x73074D4 Offset: 0x73074D4 VA: 0x73074D4
	public Vector3 GetPositionAtIndex(int index) { }

	// RVA: 0x7307234 Offset: 0x7307234 VA: 0x7307234
	public int GetCurrentRealIndex(out float offset) { }

	// RVA: 0x7307B18 Offset: 0x7307B18 VA: 0x7307B18
	public UIWrapContentExtend.EItemShowState GetItemShowState(int index) { }

	// RVA: 0x7307BDC Offset: 0x7307BDC VA: 0x7307BDC
	public bool IsItemWholeShow(int index) { }

	// RVA: 0x7307CC4 Offset: 0x7307CC4 VA: 0x7307CC4
	public bool IsItemWholeShow(Vector3 itemLocalPosition, Vector2 itemSize) { }

	// RVA: 0x7307F50 Offset: 0x7307F50 VA: 0x7307F50
	public void .ctor() { }

	// RVA: 0x730805C Offset: 0x730805C VA: 0x730805C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnInitializeItem : MulticastDelegate // TypeDefIndex: 39423
{

	// Methods

	// RVA: 0x7308158 Offset: 0x7308158 VA: 0x7308158
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x7308214 Offset: 0x7308214 VA: 0x7308214 Slot: 13
	public virtual void Invoke(GameObject go, int wrapIndex, int realIndex);

	// RVA: 0x7308228 Offset: 0x7308228 VA: 0x7308228 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, int wrapIndex, int realIndex, AsyncCallback callback, object object);

	// RVA: 0x73082FC Offset: 0x73082FC VA: 0x73082FC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EItemShowState // TypeDefIndex: 39424
{

	// Fields
	public int value__; // 0x0
	public const UIWrapContentExtend.EItemShowState NotVisible = 0;
	public const UIWrapContentExtend.EItemShowState WholeShow = 1;
	public const UIWrapContentExtend.EItemShowState PartialShow = 2;
}
