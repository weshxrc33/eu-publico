// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Wrap Content")]
public class UIWrapContent : UIWrapContentBase // TypeDefIndex: 41603
{

	// Fields
	public int itemSize; // 0x20
	public bool cullContent; // 0x24
	public int minIndex; // 0x28
	public int maxIndex; // 0x2C
	public bool hideInactive; // 0x30
	public UIWrapContent.OnInitializeItem onInitializeItem; // 0x38
	public bool addThreshold; // 0x40
	protected Transform mTrans; // 0x48
	protected UIPanel mPanel; // 0x50
	protected UIScrollView mScroll; // 0x58
	protected bool mHorizontal; // 0x60
	protected bool mFirstTime; // 0x61
	protected List<Transform> mChildren; // 0x68
	protected float mThreshold; // 0x70
	private bool m_isUseOffset; // 0x74
	private bool m_isInitDone; // 0x75

	// Properties
	public override UIScrollView.Movement ScrollViewMovement { get; }
	public override float CellWidth { get; }
	public override float CellHeight { get; }

	// Methods

	// RVA: 0x14AE374 Offset: 0x14AE374 VA: 0x14AE374
	public void SetUseOffset(bool isUseOffset) { }

	// RVA: 0x14AE454 Offset: 0x14AE454 VA: 0x14AE454 Slot: 4
	public override UIScrollView.Movement get_ScrollViewMovement() { }

	// RVA: 0x14AE45C Offset: 0x14AE45C VA: 0x14AE45C Slot: 6
	public override float get_CellWidth() { }

	// RVA: 0x14AE468 Offset: 0x14AE468 VA: 0x14AE468 Slot: 5
	public override float get_CellHeight() { }

	// RVA: 0x14AE474 Offset: 0x14AE474 VA: 0x14AE474 Slot: 7
	protected virtual void Start() { }

	// RVA: 0x14AE5E8 Offset: 0x14AE5E8 VA: 0x14AE5E8 Slot: 8
	protected virtual void OnMove(UIPanel panel) { }

	[ContextMenu("Sort Based on Scroll Movement")]
	// RVA: 0x14AE618 Offset: 0x14AE618 VA: 0x14AE618 Slot: 9
	public virtual void SortBasedOnScrollMovement(bool resetScroll = true, bool resortChildren = true) { }

	[ContextMenu("Sort Alphabetically")]
	// RVA: 0x14AEA00 Offset: 0x14AEA00 VA: 0x14AEA00 Slot: 10
	public virtual void SortAlphabetically() { }

	// RVA: 0x14AE85C Offset: 0x14AE85C VA: 0x14AE85C
	public bool CacheScrollView() { }

	// RVA: 0x14AEC1C Offset: 0x14AEC1C VA: 0x14AEC1C Slot: 11
	protected virtual void ResetChildPositions(bool resetScroll = true) { }

	// RVA: 0x14AE38C Offset: 0x14AE38C VA: 0x14AE38C
	public void ResetChildPositionsWithoutUpdateItem() { }

	// RVA: 0x14AED1C Offset: 0x14AED1C VA: 0x14AED1C
	public void RefreshChildren() { }

	// RVA: 0x14AEDE0 Offset: 0x14AEDE0 VA: 0x14AEDE0 Slot: 12
	public virtual void WrapContent() { }

	// RVA: 0x14AF958 Offset: 0x14AF958 VA: 0x14AF958
	private void OnValidate() { }

	// RVA: 0x14AF96C Offset: 0x14AF96C VA: 0x14AF96C Slot: 13
	protected virtual void UpdateItem(Transform item, int index) { }

	// RVA: 0x14AFB64 Offset: 0x14AFB64 VA: 0x14AFB64
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class OnInitializeItem : MulticastDelegate // TypeDefIndex: 41602
{

	// Methods

	// RVA: 0x14AFCBC Offset: 0x14AFCBC VA: 0x14AFCBC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14AFD78 Offset: 0x14AFD78 VA: 0x14AFD78 Slot: 13
	public virtual void Invoke(GameObject go, int wrapIndex, int realIndex);

	// RVA: 0x14AFD8C Offset: 0x14AFD8C VA: 0x14AFD8C Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, int wrapIndex, int realIndex, AsyncCallback callback, object object);

	// RVA: 0x14AFE60 Offset: 0x14AFE60 VA: 0x14AFE60 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
