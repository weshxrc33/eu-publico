// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("NGUI/Interaction/Customized Wrap Content")]
public class UICustomizedWrapContent : MonoBehaviour // TypeDefIndex: 20327
{

	// Fields
	public int itemSize; // 0x20
	public bool cullContent; // 0x24
	public int minIndex; // 0x28
	public int maxIndex; // 0x2C
	public bool hideInactive; // 0x30
	public UICustomizedWrapContent.OnInitializeItem onInitializeItem; // 0x38
	protected Transform mTrans; // 0x40
	protected UIPanel mPanel; // 0x48
	protected UIScrollView mScroll; // 0x50
	protected bool mHorizontal; // 0x58
	protected bool mFirstTime; // 0x59
	protected List<Transform> mChildren; // 0x60

	// Methods

	// RVA: 0x303604C Offset: 0x303604C VA: 0x303604C Slot: 4
	protected virtual void Start() { }

	// RVA: 0x30361DC Offset: 0x30361DC VA: 0x30361DC Slot: 5
	protected virtual void OnMove(UIPanel panel) { }

	[ContextMenu("Sort Based on Scroll Movement")]
	// RVA: 0x3036254 Offset: 0x3036254 VA: 0x3036254 Slot: 6
	public virtual void SortBasedOnScrollMovement() { }

	// RVA: 0x30364D8 Offset: 0x30364D8 VA: 0x30364D8
	protected bool CacheScrollView() { }

	// RVA: 0x30366B4 Offset: 0x30366B4 VA: 0x30366B4 Slot: 7
	protected virtual void ResetChildPositions() { }

	// RVA: 0x30367F4 Offset: 0x30367F4 VA: 0x30367F4 Slot: 8
	public virtual void WrapContent() { }

	// RVA: 0x3036F14 Offset: 0x3036F14 VA: 0x3036F14 Slot: 9
	protected virtual void UpdateItem(Transform item, int index) { }

	// RVA: 0x3037160 Offset: 0x3037160 VA: 0x3037160
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnInitializeItem : MulticastDelegate // TypeDefIndex: 20326
{

	// Methods

	// RVA: 0x30372AC Offset: 0x30372AC VA: 0x30372AC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x3037368 Offset: 0x3037368 VA: 0x3037368 Slot: 13
	public virtual void Invoke(GameObject go, int wrapIndex, int realIndex);

	// RVA: 0x303737C Offset: 0x303737C VA: 0x303737C Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, int wrapIndex, int realIndex, AsyncCallback callback, object object);

	// RVA: 0x3037450 Offset: 0x3037450 VA: 0x3037450 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
