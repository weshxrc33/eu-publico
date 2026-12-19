// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class UITable2 : MonoBehaviour // TypeDefIndex: 41594
{

	// Fields
	private Dictionary<int, UITable2.ItemTemplateGenerator> m_ItemTemplateGeneratorMap; // 0x20
	private Dictionary<int, Stack<UITable2.IUITable2Item>> m_ItemUICaches; // 0x28
	[SerializeField]
	private List<UITable2.TypeLayout> m_TypeLayouts; // 0x30
	private List<UITable2.Item> m_Items; // 0x38
	private List<UITable2.Item> m_CacheItems; // 0x40
	public UIPanel m_ScrollViewPanel; // 0x48
	public Vector2 m_BuildItemStartPos; // 0x50
	private float m_LastScrollOffDelta; // 0x58
	public Vector2 m_BuildScrollOffset; // 0x5C
	private Vector3 m_BuildScrollPos; // 0x64
	private UIWidget m_ContentRect; // 0x70
	private BoxCollider m_ContentRectBoxCollider; // 0x78
	private UIScrollView.Movement m_moveMent; // 0x80
	private bool m_NeedUpdateItem; // 0x84
	private Vector3 OriginItemPos; // 0x88
	private Vector2 m_PreOffset; // 0x94
	private bool m_BuildInit; // 0x9C
	private bool m_IsFramingCreateItem; // 0x9D
	private int m_FramingCreatePerFrame; // 0xA0
	private Queue<UITable2.FakeItem> m_FakeItems; // 0xA8
	private bool m_FramingCreateFinish; // 0xB0
	private bool m_CanUseFrameCreate; // 0xB1
	private Action m_OnFinishFrameBuild; // 0xB8
	private bool m_UseItemPool; // 0xC0

	// Properties
	public List<UITable2.Item> Items { get; set; }

	// Methods

	// RVA: 0x148B204 Offset: 0x148B204 VA: 0x148B204
	private void Awake() { }

	// RVA: 0x148B4BC Offset: 0x148B4BC VA: 0x148B4BC
	public void UseCustomDragCollider(bool useCustom) { }

	// RVA: 0x148B4DC Offset: 0x148B4DC VA: 0x148B4DC
	public void SetNeedUpdateItem(bool flag) { }

	// RVA: 0x148B4E4 Offset: 0x148B4E4 VA: 0x148B4E4
	public void UseItemPool() { }

	// RVA: 0x148B4F0 Offset: 0x148B4F0 VA: 0x148B4F0
	public void InitTemplate(int type, UITable2.ItemTemplateGenerator itemTemplate) { }

	// RVA: 0x148B55C Offset: 0x148B55C VA: 0x148B55C
	public void AddItem(int type, object data) { }

	// RVA: 0x148B7FC Offset: 0x148B7FC VA: 0x148B7FC
	public void AddItem(int type, Vector2 size, UITable2.Margin margin, object data) { }

	// RVA: 0x148BA54 Offset: 0x148BA54 VA: 0x148BA54
	public void RefershData(object data, int index) { }

	// RVA: 0x148BAF8 Offset: 0x148BAF8 VA: 0x148BAF8
	public List<UITable2.Item> get_Items() { }

	// RVA: 0x148BB00 Offset: 0x148BB00 VA: 0x148BB00
	public void set_Items(List<UITable2.Item> value) { }

	// RVA: 0x148BB08 Offset: 0x148BB08 VA: 0x148BB08
	public UITable2.Item GetLastItem() { }

	// RVA: 0x148BB80 Offset: 0x148BB80 VA: 0x148BB80
	public int GetItemCount() { }

	// RVA: 0x148BBCC Offset: 0x148BBCC VA: 0x148BBCC
	public UITable2.Item GetItem(int index) { }

	// RVA: 0x148BCA8 Offset: 0x148BCA8 VA: 0x148BCA8
	public List<UITable2.Item> GetItemsByType(int type) { }

	// RVA: 0x148BD84 Offset: 0x148BD84 VA: 0x148BD84
	public bool HasTypeLayout(int type) { }

	// RVA: 0x148BE94 Offset: 0x148BE94 VA: 0x148BE94
	public void ClearItems(bool isForce = false, bool resetPos = true, bool clearFakeItems = false) { }

	// RVA: 0x148C300 Offset: 0x148C300 VA: 0x148C300
	public Vector3 GetRectPos() { }

	// RVA: 0x148C32C Offset: 0x148C32C VA: 0x148C32C
	public float GetTotalWidth() { }

	// RVA: 0x148C34C Offset: 0x148C34C VA: 0x148C34C
	public float GetTotalHeight() { }

	// RVA: 0x148C36C Offset: 0x148C36C VA: 0x148C36C
	public UIWidget GetContentRect() { }

	// RVA: 0x148C374 Offset: 0x148C374 VA: 0x148C374
	public Vector2 GetOffsetDelat() { }

	// RVA: 0x148C3A0 Offset: 0x148C3A0 VA: 0x148C3A0
	public void ScrollToItemByIndex(int index, bool ScrollToHead = true, bool isVertical = true, float moveOffset = 0, bool ScorllToCenter = false, bool tweenMove = false, EventDelegate.Callback onFinished) { }

	// RVA: 0x148CC4C Offset: 0x148CC4C VA: 0x148CC4C
	public void Build(bool updateItemsImmediately = true, bool IsAutoFitInTwoLine = false, bool framing = false, int framingCreatePerFrame = 1, Action onFinishFrameBuild) { }

	// RVA: 0x148D30C Offset: 0x148D30C VA: 0x148D30C
	private void CalculatePositionSize() { }

	// RVA: 0x148CED0 Offset: 0x148CED0 VA: 0x148CED0
	private void CalculatePositionSizeAutoFitInTwoLine() { }

	// RVA: 0x148D8C8 Offset: 0x148D8C8 VA: 0x148D8C8
	public void UpdateContentRect(int w, int h) { }

	// RVA: 0x148D95C Offset: 0x148D95C VA: 0x148D95C
	public void UpdateContentRectWithMoveMent(int w, int h) { }

	// RVA: 0x148DA30 Offset: 0x148DA30 VA: 0x148DA30
	public void ForceSetLastScrollOffDelta() { }

	// RVA: 0x148DA8C Offset: 0x148DA8C VA: 0x148DA8C
	private void LateUpdate() { }

	// RVA: 0x148DB1C Offset: 0x148DB1C VA: 0x148DB1C
	private void CreateRealItem() { }

	// RVA: 0x148DCFC Offset: 0x148DCFC VA: 0x148DCFC
	public int GetFirstVisibleItemIndex(bool isForward = true) { }

	// RVA: 0x148DF0C Offset: 0x148DF0C VA: 0x148DF0C
	public List<UITable2.IUITable2Item> GetItemCtrlByType(uint type) { }

	// RVA: 0x148E0E0 Offset: 0x148E0E0 VA: 0x148E0E0
	public List<UITable2.IUITable2Item> GetItemCtrl() { }

	// RVA: 0x148E288 Offset: 0x148E288 VA: 0x148E288
	public void RefreshItemView() { }

	// RVA: 0x148E340 Offset: 0x148E340 VA: 0x148E340
	public void ForceUpdateItems(bool isRebuild = false) { }

	// RVA: 0x148C9F0 Offset: 0x148C9F0 VA: 0x148C9F0
	private void UpdateItems(bool isRebuild = false, float extra = 0) { }

	// RVA: 0x148E348 Offset: 0x148E348 VA: 0x148E348
	private UITable2.IUITable2Item GetItemUI(int type) { }

	// RVA: 0x148DCC4 Offset: 0x148DCC4 VA: 0x148DCC4
	private void ReplaceItemUI(int index, UITable2.IUITable2Item view) { }

	// RVA: 0x148C0C4 Offset: 0x148C0C4 VA: 0x148C0C4
	private void AddCache(int type, UITable2.IUITable2Item uiView) { }

	// RVA: 0x148DE70 Offset: 0x148DE70 VA: 0x148DE70
	public UITable2.EItemShowState GetItemShowState(int index, float tolerance = 0) { }

	// RVA: 0x148E548 Offset: 0x148E548 VA: 0x148E548
	public bool IsItemWholeShow(UITable2.Item item, float tolerance = 0) { }

	// RVA: 0x148E8F8 Offset: 0x148E8F8 VA: 0x148E8F8
	public bool IsItemWholeShow(int index) { }

	// RVA: 0x148E938 Offset: 0x148E938 VA: 0x148E938
	public bool IsItemWholeShow(int index, float tolerance) { }

	// RVA: 0x148E988 Offset: 0x148E988 VA: 0x148E988
	public bool IsItemWholeShow(Vector2 pos, Vector2 size) { }

	// RVA: 0x148E764 Offset: 0x148E764 VA: 0x148E764
	public bool IsItemWholeShow(Vector2 pos, Vector2 size, float tolerance) { }

	// RVA: 0x148E564 Offset: 0x148E564 VA: 0x148E564
	private bool IsTopExceedViewRange(UITable2.Item item) { }

	// RVA: 0x148E664 Offset: 0x148E664 VA: 0x148E664
	private bool IsBottomExceedViewRange(UITable2.Item item) { }

	// RVA: 0x148E990 Offset: 0x148E990 VA: 0x148E990
	public bool IsItemWholeShow(Vector2 pos, Vector2 size, ref bool isDisapperFromGenerateDir) { }

	// RVA: 0x148EB40 Offset: 0x148EB40 VA: 0x148EB40
	public bool IsItemInViewRange(UITable2.Item item) { }

	// RVA: 0x148EC4C Offset: 0x148EC4C VA: 0x148EC4C
	public bool IsItemInViewRange(Vector2 pos, Vector2 size) { }

	// RVA: 0x148B650 Offset: 0x148B650 VA: 0x148B650
	private UITable2.Item GetItem(int type, object data) { }

	// RVA: 0x148BDA8 Offset: 0x148BDA8 VA: 0x148BDA8
	public bool TryGetTypeLayout(int type, out UITable2.TypeLayout layout) { }

	// RVA: 0x148B920 Offset: 0x148B920 VA: 0x148B920
	private UITable2.Item GetItem(int type, Vector2 size, UITable2.Margin margin, object data) { }

	// RVA: 0x148ED5C Offset: 0x148ED5C VA: 0x148ED5C
	private void ResetItemIndex() { }

	// RVA: 0x148EDF0 Offset: 0x148EDF0 VA: 0x148EDF0
	private void RepositionContent() { }

	// RVA: 0x148F024 Offset: 0x148F024 VA: 0x148F024
	public void RefreshItemViewByIndex(int index) { }

	// RVA: 0x148F0D4 Offset: 0x148F0D4 VA: 0x148F0D4
	public void InsertItem(int type, object data, int index) { }

	// RVA: 0x148F1CC Offset: 0x148F1CC VA: 0x148F1CC
	public void InsertItem(int type, Vector2 size, UITable2.Margin margin, object data, int index) { }

	// RVA: 0x148F2E4 Offset: 0x148F2E4 VA: 0x148F2E4
	public UITable2.IUITable2Item RemoveItem(int index) { }

	// RVA: 0x148F4C4 Offset: 0x148F4C4 VA: 0x148F4C4
	public void Rebuild(float extra = 0, bool restrictWithinBounds = false) { }

	// RVA: 0x148F7BC Offset: 0x148F7BC VA: 0x148F7BC
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum EItemShowState // TypeDefIndex: 41585
{

	// Fields
	public int value__; // 0x0
	public const UITable2.EItemShowState None = 0;
	public const UITable2.EItemShowState WholeShow = 1;
	public const UITable2.EItemShowState TopExceedViewRange = 2;
	public const UITable2.EItemShowState BottomExceedViewRange = 3;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class FakeItem : UITable2.IUITable2Item // TypeDefIndex: 41586
{

	// Fields
	private int m_Index; // 0x10
	private object m_Data; // 0x18
	private Vector2 m_Position; // 0x20
	private bool m_Visible; // 0x28
	private int m_Type; // 0x2C

	// Methods

	// RVA: 0x14AA9D4 Offset: 0x14AA9D4 VA: 0x14AA9D4
	public void .ctor(int type) { }

	// RVA: 0x14AAA00 Offset: 0x14AAA00 VA: 0x14AAA00 Slot: 4
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x14AAA30 Offset: 0x14AAA30 VA: 0x14AAA30 Slot: 5
	public void SetPosition(Vector2 position) { }

	// RVA: 0x14AAA38 Offset: 0x14AAA38 VA: 0x14AAA38 Slot: 6
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x14AAA40 Offset: 0x14AAA40 VA: 0x14AAA40
	public bool GetVisible() { }

	// RVA: 0x14AAA48 Offset: 0x14AAA48 VA: 0x14AAA48
	public int GetUIType() { }

	// RVA: 0x14AAA50 Offset: 0x14AAA50 VA: 0x14AAA50
	public int GetIndex() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Margin // TypeDefIndex: 41587
{

	// Fields
	[SerializeField]
	private float m_Top; // 0x10
	[SerializeField]
	private float m_Bottom; // 0x14
	[SerializeField]
	private float m_Left; // 0x18
	[SerializeField]
	private float m_Right; // 0x1C

	// Properties
	public float top { get; }
	public float bottom { get; }
	public float left { get; }
	public float right { get; }

	// Methods

	// RVA: 0x14AAA58 Offset: 0x14AAA58 VA: 0x14AAA58
	public float get_top() { }

	// RVA: 0x14AAA60 Offset: 0x14AAA60 VA: 0x14AAA60
	public float get_bottom() { }

	// RVA: 0x14AAA68 Offset: 0x14AAA68 VA: 0x14AAA68
	public float get_left() { }

	// RVA: 0x14AAA70 Offset: 0x14AAA70 VA: 0x14AAA70
	public float get_right() { }

	// RVA: 0x14AAA78 Offset: 0x14AAA78 VA: 0x14AAA78
	public void .ctor(float top = 0, float bottom = 0, float left = 0, float right = 0) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class TypeLayout // TypeDefIndex: 41588
{

	// Fields
	public int type; // 0x10
	public Vector2 size; // 0x14
	public UITable2.Margin margin; // 0x20

	// Methods

	// RVA: 0x14AAAC4 Offset: 0x14AAAC4 VA: 0x14AAAC4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public interface IUITable2Item // TypeDefIndex: 41589
{

	// Methods

	//  Slot: 0
	public abstract object SetTable2ItemData(int index, object data, object viewState);

	//  Slot: 1
	public abstract void SetPosition(Vector2 position);

	//  Slot: 2
	public abstract void SetTable2Visible(bool visible);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class Item // TypeDefIndex: 41590
{

	// Fields
	public int index; // 0x10
	public Vector2 size; // 0x14
	public UITable2.Margin margin; // 0x20
	public object data; // 0x28
	public int type; // 0x30
	public Vector2 position; // 0x34
	public UITable2.IUITable2Item view; // 0x40
	public object viewState; // 0x48

	// Methods

	// RVA: 0x14AAB78 Offset: 0x14AAB78 VA: 0x14AAB78
	public bool IsUIViewValide() { }

	// RVA: 0x14AAB88 Offset: 0x14AAB88 VA: 0x14AAB88
	public void SetUIView(UITable2.IUITable2Item ui) { }

	// RVA: 0x14AAD14 Offset: 0x14AAD14 VA: 0x14AAD14
	public void ResetUIViewPosition() { }

	// RVA: 0x14AADF4 Offset: 0x14AADF4 VA: 0x14AADF4
	public UITable2.IUITable2Item RecycleUIView() { }

	// RVA: 0x14AAE20 Offset: 0x14AAE20 VA: 0x14AAE20
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class ItemTemplateGenerator : MulticastDelegate // TypeDefIndex: 41591
{

	// Methods

	// RVA: 0x14AAE88 Offset: 0x14AAE88 VA: 0x14AAE88
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14AAF28 Offset: 0x14AAF28 VA: 0x14AAF28 Slot: 13
	public virtual UITable2.IUITable2Item Invoke();

	// RVA: 0x14AAF3C Offset: 0x14AAF3C VA: 0x14AAF3C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x14AAF94 Offset: 0x14AAF94 VA: 0x14AAF94 Slot: 15
	public virtual UITable2.IUITable2Item EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 41592
{

	// Fields
	public int index; // 0x10

	// Methods

	// RVA: 0x14AAFA0 Offset: 0x14AAFA0 VA: 0x14AAFA0
	public void .ctor() { }

	// RVA: 0x14AAFA8 Offset: 0x14AAFA8 VA: 0x14AAFA8
	internal bool <GetItem>b__0(UITable2.Item e) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass45_0 // TypeDefIndex: 41593
{

	// Fields
	public int type; // 0x10

	// Methods

	// RVA: 0x14AAFCC Offset: 0x14AAFCC VA: 0x14AAFCC
	public void .ctor() { }

	// RVA: 0x14AAFD4 Offset: 0x14AAFD4 VA: 0x14AAFD4
	internal bool <GetItemsByType>b__0(UITable2.Item e) { }
}
