// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIEasyList : MonoBehaviour // TypeDefIndex: 39360
{

	// Fields
	public UIScrollView m_ListScrollView; // 0x20
	public GameObject m_ListContainer; // 0x28
	public float m_ItemWidth; // 0x30
	public float m_ItemHeight; // 0x34
	public int m_Columns; // 0x38
	public int m_ExtraBufferLineCount; // 0x3C
	private bool m_DisableRefreshWhenInvisible; // 0x40
	private IEasyList m_EasyListCallBack; // 0x48
	private UIWrapContentExtend m_WrapContent; // 0x50
	private List<object> m_DataList; // 0x58
	private Vector2 m_PanelSize; // 0x60
	private Vector2 m_ItemSize; // 0x68
	private UIPanel m_ScrollViewPanel; // 0x70
	public int m_RealIndexInList; // 0x78
	private int m_LastIndexClicked; // 0x7C
	private Dictionary<object, int> m_DataWrapIndexDict; // 0x80
	public UIEasyList.OnDataListShowFinished onDataListShowFinished; // 0x88
	private bool m_ReverseItem; // 0x90
	private bool m_ReverseData; // 0x91
	private int m_ContentOrigin; // 0x94
	private Queue<UIEasyList.UIEasyListFakeItem> m_FakeItems; // 0x98
	private Action m_OnCreateFinish; // 0xA0
	private UIEasyListItemController[] m_CreatedItemCache; // 0xA8
	private bool m_IsInited; // 0xB0
	private float m_LineCountPerPage; // 0xB4

	// Properties
	protected UIPanel ScrollViewPanel { get; }
	public Action OnCreateFinish { get; set; }
	public UIEasyListItemController[] CreatedItemCache { get; }
	public int MaxCachedCount { get; }

	// Methods

	// RVA: 0x72E0F0C Offset: 0x72E0F0C VA: 0x72E0F0C
	public void SetContentOrigin(int contentOrigin) { }

	// RVA: 0x72E0FD4 Offset: 0x72E0FD4 VA: 0x72E0FD4
	public void SetColumns(int columns) { }

	// RVA: 0x72E1090 Offset: 0x72E1090 VA: 0x72E1090
	protected UIPanel get_ScrollViewPanel() { }

	// RVA: 0x72E11C0 Offset: 0x72E11C0 VA: 0x72E11C0
	public Action get_OnCreateFinish() { }

	// RVA: 0x72E11C8 Offset: 0x72E11C8 VA: 0x72E11C8
	public void set_OnCreateFinish(Action value) { }

	// RVA: 0x72E1328 Offset: 0x72E1328 VA: 0x72E1328
	public UIEasyListItemController[] get_CreatedItemCache() { }

	// RVA: 0x72E1330 Offset: 0x72E1330 VA: 0x72E1330
	public int get_MaxCachedCount() { }

	// RVA: 0x72E1350 Offset: 0x72E1350 VA: 0x72E1350
	public int GetMaxChildControllerCount() { }

	// RVA: 0x72E14EC Offset: 0x72E14EC VA: 0x72E14EC
	public void InitEasyList(IEasyList eastlistCallBack, bool disableRefreshWhenInvisible = false, bool reverseItem = false, bool reverseData = false, bool cullContent = true) { }

	// RVA: 0x72E18E8 Offset: 0x72E18E8 VA: 0x72E18E8
	private bool CheckInitial() { }

	// RVA: 0x72E1A30 Offset: 0x72E1A30 VA: 0x72E1A30
	private void OnDragExcessBounds() { }

	// RVA: 0x72E1AAC Offset: 0x72E1AAC VA: 0x72E1AAC
	private void PrepareQuickChildControllers(bool createCache = false) { }

	// RVA: 0x72E12D4 Offset: 0x72E12D4 VA: 0x72E12D4
	public bool CreateFinish() { }

	// RVA: 0x72E250C Offset: 0x72E250C VA: 0x72E250C
	private void Update() { }

	// RVA: 0x72E2994 Offset: 0x72E2994 VA: 0x72E2994
	private void PrepareChildControllers(bool useCache = false, bool useFraming = false, int framingInterval = 1, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true) { }

	// RVA: 0x72E36F8 Offset: 0x72E36F8 VA: 0x72E36F8
	private void onWrapInitializeItem(GameObject go, int wrapIndex, int realIndex) { }

	// RVA: 0x72E39BC Offset: 0x72E39BC VA: 0x72E39BC
	private UIEasyListItemController GetItemControllerFromCache(GameObject go, int wrapIndex) { }

	// RVA: 0x72E3B28 Offset: 0x72E3B28 VA: 0x72E3B28
	public bool ScrollTo(int index, bool Restrictflag = true, float offset = 0) { }

	// RVA: 0x72E3E18 Offset: 0x72E3E18 VA: 0x72E3E18
	public bool ScrollToAnim(int index, float strength = 8, bool Restrictflag = true, float offset = 0, Action onFinished, float maxDuration = 0) { }

	// RVA: 0x72E439C Offset: 0x72E439C VA: 0x72E439C
	public void FinishScrollToAnim(bool Restrictflag = true) { }

	// RVA: 0x72E42C8 Offset: 0x72E42C8 VA: 0x72E42C8
	private float CalculateScrollAnimStrength(float distance, float maxDuration, float fallbackStrength) { }

	// RVA: 0x72E4578 Offset: 0x72E4578 VA: 0x72E4578
	public bool ScrollToNext(int index, float moveTime = 0.1) { }

	// RVA: 0x72E475C Offset: 0x72E475C VA: 0x72E475C
	public void ForceUpdateWrapContent() { }

	// RVA: 0x72E4778 Offset: 0x72E4778 VA: 0x72E4778
	public int GetCurrentRealIndex(out float offset) { }

	// RVA: 0x72E4840 Offset: 0x72E4840 VA: 0x72E4840
	public void ClearAllEasyListItem(bool clearItemCache = false) { }

	// RVA: 0x72E4A08 Offset: 0x72E4A08 VA: 0x72E4A08
	public void ClearFakeItems() { }

	// RVA: 0x72E4E04 Offset: 0x72E4E04 VA: 0x72E4E04
	public void ClearCreatedItemCache() { }

	// RVA: 0x72E4E68 Offset: 0x72E4E68 VA: 0x72E4E68
	public int GetDataListCount() { }

	// RVA: -1 Offset: -1
	public void RefreshEasyListView<DataType>(List<DataType> dataList, int columns = 1, float itemWidth = 0, float itemHeight = 0, int defaultScrollIndex = 0, bool resetScroll = true, bool framing = false, int framingInterval = 1, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true, bool disableItemAnim = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CF848 Offset: 0x79CF848 VA: 0x79CF848
	|-UIEasyList.RefreshEasyListView<HMGPJFPFGNN>
	|
	|-RVA: 0x79CFDF8 Offset: 0x79CFDF8 VA: 0x79CFDF8
	|-UIEasyList.RefreshEasyListView<int>
	|
	|-RVA: 0x79D03B0 Offset: 0x79D03B0 VA: 0x79D03B0
	|-UIEasyList.RefreshEasyListView<object>
	|
	|-RVA: 0x79D0934 Offset: 0x79D0934 VA: 0x79D0934
	|-UIEasyList.RefreshEasyListView<uint>
	|
	|-RVA: 0x79D0EEC Offset: 0x79D0EEC VA: 0x79D0EEC
	|-UIEasyList.RefreshEasyListView<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x72E4EC0 Offset: 0x72E4EC0 VA: 0x72E4EC0
	public void TryPlayItemAnimQueue(bool disableItemAnim = false) { }

	// RVA: 0x72E5738 Offset: 0x72E5738 VA: 0x72E5738
	public void TryIntervalShowItem(UIEasyListIntervalShowHelper intervalHelper, IntervalItemStyle style = 0, bool newShow = false) { }

	// RVA: -1 Offset: -1
	public void RefreshOnlyData<DataType>(List<DataType> dataList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D4D48 Offset: 0x79D4D48 VA: 0x79D4D48
	|-UIEasyList.RefreshOnlyData<object>
	|
	|-RVA: 0x79D5144 Offset: 0x79D5144 VA: 0x79D5144
	|-UIEasyList.RefreshOnlyData<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public bool TryRefreshSameCountWithoutLayout<DataType>(List<DataType> dataList, bool resetScroll = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D57EC Offset: 0x79D57EC VA: 0x79D57EC
	|-UIEasyList.TryRefreshSameCountWithoutLayout<object>
	|
	|-RVA: 0x79D5DE4 Offset: 0x79D5DE4 VA: 0x79D5DE4
	|-UIEasyList.TryRefreshSameCountWithoutLayout<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void RefreshEasyListViewNoClear<DataType>(List<DataType> dataList, int columns = 1, float itemWidth = 0, float itemHeight = 0, int defaultScrollIndex = 0, bool resetScroll = true, bool framing = false, int framingInterval = 1, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true, bool disableItemAnim = false, bool needRestrictWithinBoundsWhenNotResetScroll = false, bool reactivateAllChildren = false, bool skipStaleItemInit = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D25BC Offset: 0x79D25BC VA: 0x79D25BC
	|-UIEasyList.RefreshEasyListViewNoClear<object>
	|
	|-RVA: 0x79D2D14 Offset: 0x79D2D14 VA: 0x79D2D14
	|-UIEasyList.RefreshEasyListViewNoClear<uint>
	|
	|-RVA: 0x79D34A4 Offset: 0x79D34A4 VA: 0x79D34A4
	|-UIEasyList.RefreshEasyListViewNoClear<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public void RefreshEasyListViewQuickNoClear<DataType>(List<DataType> dataList, int columns = 1, float itemWidth = 0, float itemHeight = 0, int defaultScrollIndex = 0, bool resetScroll = true, bool createCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D3FEC Offset: 0x79D3FEC VA: 0x79D3FEC
	|-UIEasyList.RefreshEasyListViewQuickNoClear<object>
	|
	|-RVA: 0x79D4500 Offset: 0x79D4500 VA: 0x79D4500
	|-UIEasyList.RefreshEasyListViewQuickNoClear<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x72E58D8 Offset: 0x72E58D8 VA: 0x72E58D8
	private void SetItemsCount(int count, bool resetScroll) { }

	// RVA: 0x72E593C Offset: 0x72E593C VA: 0x72E593C
	public object GetItemData(int index) { }

	// RVA: -1 Offset: -1
	public T GetItemController<T>(object data, bool needScroll = true, bool Restrictflag = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CF5C4 Offset: 0x79CF5C4 VA: 0x79CF5C4
	|-UIEasyList.GetItemController<object>
	*/

	// RVA: 0x72E59DC Offset: 0x72E59DC VA: 0x72E59DC
	public UIEasyListItemController[] GetItemControllersInCurrentPage() { }

	// RVA: 0x72E59E4 Offset: 0x72E59E4 VA: 0x72E59E4
	public UIEasyListItemController GetFirstItemControllerInCurrentPage() { }

	// RVA: 0x72E5B48 Offset: 0x72E5B48 VA: 0x72E5B48
	public UIEasyListItemController GetLastItemControllerInCurrentPage() { }

	// RVA: -1 Offset: -1
	public T GetItemController<T>(int index, bool needScroll = true, bool Restrictflag = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CF320 Offset: 0x79CF320 VA: 0x79CF320
	|-UIEasyList.GetItemController<object>
	*/

	// RVA: 0x72E5CAC Offset: 0x72E5CAC VA: 0x72E5CAC
	public void SelectItem(int index, bool Restrictflag = true, bool needScroll = true) { }

	// RVA: 0x72E5F6C Offset: 0x72E5F6C VA: 0x72E5F6C
	public void UnSelectItem(int index, bool Restrictflag = true) { }

	// RVA: 0x72E6198 Offset: 0x72E6198 VA: 0x72E6198
	public int GetLastIndexClick() { }

	// RVA: 0x72E61A0 Offset: 0x72E61A0 VA: 0x72E61A0
	public void SetLastClickIndex(int click) { }

	// RVA: 0x72E61A8 Offset: 0x72E61A8 VA: 0x72E61A8
	public Transform GetItemTransform(int index, bool needScroll = true) { }

	// RVA: 0x72E6384 Offset: 0x72E6384 VA: 0x72E6384
	private void ItemSelectCallBack(int index) { }

	// RVA: 0x72E651C Offset: 0x72E651C VA: 0x72E651C
	private void ItemClickCallBack(int index) { }

	// RVA: 0x72E6704 Offset: 0x72E6704 VA: 0x72E6704
	public void GetFirstAndLastItemIdx(out int first, out int last, float leadingPadding = 0) { }

	// RVA: -1 Offset: -1
	public void RefreshEasyListViewClear<DataType>(List<DataType> dataList, int columns = 1, float itemWidth = 0, float itemHeight = 0, int defaultScrollIndex = 0, bool resetScroll = true, bool framing = false, int framingInterval = 1, int framingCreatePerFrame = 1, bool framingCreateInFirstFrame = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D17E4 Offset: 0x79D17E4 VA: 0x79D17E4
	|-UIEasyList.RefreshEasyListViewClear<object>
	|
	|-RVA: 0x79D1D58 Offset: 0x79D1D58 VA: 0x79D1D58
	|-UIEasyList.RefreshEasyListViewClear<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x72E68F8 Offset: 0x72E68F8 VA: 0x72E68F8
	public bool IsItemWholeShow(int index) { }

	// RVA: 0x72E69E4 Offset: 0x72E69E4 VA: 0x72E69E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnDataListShowFinished : MulticastDelegate // TypeDefIndex: 39355
{

	// Methods

	// RVA: 0x72E6BBC Offset: 0x72E6BBC VA: 0x72E6BBC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72E6C5C Offset: 0x72E6C5C VA: 0x72E6C5C Slot: 13
	public virtual void Invoke();

	// RVA: 0x72E6C70 Offset: 0x72E6C70 VA: 0x72E6C70 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x72E6CC8 Offset: 0x72E6CC8 VA: 0x72E6CC8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIEasyListFakeItem // TypeDefIndex: 39356
{

	// Fields
	public GameObject FakeItem; // 0x10
	public int CreateFrameCnt; // 0x18

	// Methods

	// RVA: 0x72E35E4 Offset: 0x72E35E4 VA: 0x72E35E4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 39357
{

	// Fields
	public UIEasyList <>4__this; // 0x10
	public bool Restrictflag; // 0x18
	public Action onFinished; // 0x20

	// Methods

	// RVA: 0x72E42C0 Offset: 0x72E42C0 VA: 0x72E42C0
	public void .ctor() { }

	// RVA: 0x72E6CD4 Offset: 0x72E6CD4 VA: 0x72E6CD4
	internal void <ScrollToAnim>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass73_0 // TypeDefIndex: 39358
{

	// Fields
	public UIEasyList <>4__this; // 0x10
	public int index; // 0x18
	public bool Restrictflag; // 0x1C

	// Methods

	// RVA: 0x72E5F14 Offset: 0x72E5F14 VA: 0x72E5F14
	public void .ctor() { }

	// RVA: 0x72E6D54 Offset: 0x72E6D54 VA: 0x72E6D54
	internal void <SelectItem>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass74_0 // TypeDefIndex: 39359
{

	// Fields
	public UIEasyList <>4__this; // 0x10
	public int index; // 0x18
	public bool Restrictflag; // 0x1C

	// Methods

	// RVA: 0x72E6190 Offset: 0x72E6190 VA: 0x72E6190
	public void .ctor() { }

	// RVA: 0x72E6D7C Offset: 0x72E6D7C VA: 0x72E6D7C
	internal void <UnSelectItem>b__0() { }
}
