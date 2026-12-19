// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSShopWeaponDetailController : UIBaseController // TypeDefIndex: 21299
{

	// Fields
	private UIHudCSShopWeaponDetailView m_View; // 0xB0
	private List<UIHudInventoryTagController> m_Ctrl; // 0xB8
	private Transform m_AttachTransform; // 0xC0
	private UISprite[] m_BuffTips; // 0xC8
	private float m_HeightDiff; // 0xD0
	private float m_TouchSpace; // 0xD4
	private float m_OringItemPosY; // 0xD8
	private HashSet<int> itemsNotShow; // 0xE0

	// Methods

	// RVA: 0x34B1090 Offset: 0x34B1090 VA: 0x34B1090 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34B1388 Offset: 0x34B1388 VA: 0x34B1388
	public static ResourceID GetResourceID() { }

	// RVA: 0x34B1434 Offset: 0x34B1434 VA: 0x34B1434 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34B1498 Offset: 0x34B1498 VA: 0x34B1498
	private void Update() { }

	// RVA: 0x34B16F8 Offset: 0x34B16F8 VA: 0x34B16F8
	public void ShowDetail(uint weaponID, Transform targetTrans, uint buffID) { }

	[IteratorStateMachine]
	// RVA: 0x34B1C18 Offset: 0x34B1C18 VA: 0x34B1C18
	private IEnumerator SetPosition(Vector3 itemPos) { }

	// RVA: 0x34B17C0 Offset: 0x34B17C0 VA: 0x34B17C0
	private void RefreshBuff(uint buffID) { }

	// RVA: 0x34B1594 Offset: 0x34B1594 VA: 0x34B1594
	private void UpdatePosition() { }

	// RVA: 0x34B1AB0 Offset: 0x34B1AB0 VA: 0x34B1AB0
	private void RefershDetail(uint ID) { }

	// RVA: 0x34B1D24 Offset: 0x34B1D24 VA: 0x34B1D24
	private void RefreshWeapondetail(JLKLCBKGBAO weapondata) { }

	// RVA: 0x34B23E0 Offset: 0x34B23E0 VA: 0x34B23E0
	private void RefreshItemDetail(uint ID, CHJDJHMPOJG itemData) { }

	// RVA: 0x34B2D74 Offset: 0x34B2D74 VA: 0x34B2D74
	private UIHudInventoryTagController OpenInventoryTagFromPool(Transform transform) { }

	// RVA: 0x34B2F98 Offset: 0x34B2F98 VA: 0x34B2F98
	public void HideDetail() { }

	// RVA: 0x34B31A4 Offset: 0x34B31A4 VA: 0x34B31A4
	public void .ctor() { }

	// RVA: 0x34B3268 Offset: 0x34B3268 VA: 0x34B3268
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34B3270 Offset: 0x34B3270 VA: 0x34B3270
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 21297
{

	// Fields
	public JLKLCBKGBAO weapondata; // 0x10

	// Methods

	// RVA: 0x34B2D6C Offset: 0x34B2D6C VA: 0x34B2D6C
	public void .ctor() { }

	// RVA: 0x34B3278 Offset: 0x34B3278 VA: 0x34B3278
	internal bool <RefreshWeapondetail>b__0(WeaponTabData data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SetPosition>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21298
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSShopWeaponDetailController <>4__this; // 0x20
	public Vector3 itemPos; // 0x28
	private Transform <contentTr>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x34B1CF8 Offset: 0x34B1CF8 VA: 0x34B1CF8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x34B32B4 Offset: 0x34B32B4 VA: 0x34B32B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x34B32B8 Offset: 0x34B32B8 VA: 0x34B32B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x34B3548 Offset: 0x34B3548 VA: 0x34B3548 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x34B3550 Offset: 0x34B3550 VA: 0x34B3550 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x34B3590 Offset: 0x34B3590 VA: 0x34B3590 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
