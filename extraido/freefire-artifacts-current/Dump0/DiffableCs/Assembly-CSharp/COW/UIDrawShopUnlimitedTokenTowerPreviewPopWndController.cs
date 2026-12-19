// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDrawShopUnlimitedTokenTowerPreviewPopWndController : UIPopupWindowController // TypeDefIndex: 16574
{

	// Fields
	private UILengendGachaPreviewPopWndView m_View; // 0xF0
	private UIModelDrawShop m_Model; // 0xF8
	private List<ClientDrawShopTowerGoodsDesc> m_SortedGoodsList; // 0x100
	private List<UIDrawShopPreviewPopWndItemController> m_ItemCtrlList; // 0x108
	private uint m_GachaID; // 0x110

	// Methods

	// RVA: 0x1E38EA8 Offset: 0x1E38EA8 VA: 0x1E38EA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E38F4C Offset: 0x1E38F4C VA: 0x1E38F4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E391CC Offset: 0x1E391CC VA: 0x1E391CC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1E39228 Offset: 0x1E39228 VA: 0x1E39228 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E362F0 Offset: 0x1E362F0 VA: 0x1E362F0
	public void SetUIData(uint chestId) { }

	// RVA: 0x1E39284 Offset: 0x1E39284 VA: 0x1E39284
	private void ShowView() { }

	// RVA: 0x1E39870 Offset: 0x1E39870 VA: 0x1E39870
	public void CenterOnTarget(uint itemId) { }

	[IteratorStateMachine]
	// RVA: 0x1E399B0 Offset: 0x1E399B0 VA: 0x1E399B0
	private IEnumerator CoCenterOnTarget(Transform trans) { }

	// RVA: 0x1E39AA8 Offset: 0x1E39AA8 VA: 0x1E39AA8
	public void .ctor() { }

	// RVA: 0x1E39B34 Offset: 0x1E39B34 VA: 0x1E39B34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E39B3C Offset: 0x1E39B3C VA: 0x1E39B3C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1E39B44 Offset: 0x1E39B44 VA: 0x1E39B44
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16572
{

	// Fields
	public static readonly UIDrawShopUnlimitedTokenTowerPreviewPopWndController.<>c <>9; // 0x0
	public static Comparison<ClientDrawShopTowerGoodsDesc> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x1E39B4C Offset: 0x1E39B4C VA: 0x1E39B4C
	private static void .cctor() { }

	// RVA: 0x1E39BB0 Offset: 0x1E39BB0 VA: 0x1E39BB0
	public void .ctor() { }

	// RVA: 0x1E39BB8 Offset: 0x1E39BB8 VA: 0x1E39BB8
	internal int <ShowView>b__10_0(ClientDrawShopTowerGoodsDesc a, ClientDrawShopTowerGoodsDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoCenterOnTarget>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16573
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIDrawShopUnlimitedTokenTowerPreviewPopWndController <>4__this; // 0x20
	public Transform trans; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1E39A7C Offset: 0x1E39A7C VA: 0x1E39A7C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1E39BE4 Offset: 0x1E39BE4 VA: 0x1E39BE4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E39BE8 Offset: 0x1E39BE8 VA: 0x1E39BE8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1E39CA0 Offset: 0x1E39CA0 VA: 0x1E39CA0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1E39CA8 Offset: 0x1E39CA8 VA: 0x1E39CA8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1E39CE8 Offset: 0x1E39CE8 VA: 0x1E39CE8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
