// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCUIEventListener : MonoBehaviour // TypeDefIndex: 33554
{

	// Fields
	private static UIEventMutex m_Mutex; // 0x0
	private UGCUIEventListener.VoidDelegate m_OnSubmit; // 0x20
	private UGCUIEventListener.VoidDelegate m_OnClick; // 0x28
	private UGCUIEventListener.VoidDelegate m_OnDoubleClick; // 0x30
	private UGCUIEventListener.BoolDelegate m_OnHover; // 0x38
	private UGCUIEventListener.BoolDelegate m_OnPress; // 0x40
	private UGCUIEventListener.BoolDelegate m_OnSelect; // 0x48
	private UGCUIEventListener.FloatDelegate m_OnScroll; // 0x50
	private UGCUIEventListener.VoidDelegate m_OnDragStart; // 0x58
	private UGCUIEventListener.VectorDelegate m_OnDrag; // 0x60
	private UGCUIEventListener.VoidDelegate m_OnDragOver; // 0x68
	private UGCUIEventListener.VoidDelegate m_OnDragOut; // 0x70
	private UGCUIEventListener.VoidDelegate m_OnDragEnd; // 0x78
	private UGCUIEventListener.ObjectDelegate m_OnDrop; // 0x80
	private UGCUIEventListener.KeyCodeDelegate m_OnKey; // 0x88
	private UGCUIEventListener.BoolDelegate m_OnTooltip; // 0x90
	private bool m_MutexEnabled; // 0x98
	private int m_InstanceID; // 0x9C
	private const uint DEFAULT_AUTORELEASEMUTEXTIME = 100;

	// Properties
	public UGCUIEventListener.VoidDelegate OnSubmitDelegate { get; set; }
	public UGCUIEventListener.VoidDelegate OnClickDelegate { get; set; }
	public UGCUIEventListener.VoidDelegate OnDoubleClickDelegate { get; set; }
	public UGCUIEventListener.BoolDelegate OnHoverDelegate { get; set; }
	public UGCUIEventListener.BoolDelegate OnPressDelegate { get; set; }
	public UGCUIEventListener.BoolDelegate OnSelectDelegate { get; set; }
	public UGCUIEventListener.FloatDelegate OnScrollDelegate { get; set; }
	public UGCUIEventListener.VoidDelegate OnDragStartDelegate { get; set; }
	public UGCUIEventListener.VectorDelegate OnDragDelegate { get; set; }
	public UGCUIEventListener.VoidDelegate OnDragOverDelegate { get; set; }
	public UGCUIEventListener.VoidDelegate OnDragOutDelegate { get; set; }
	public UGCUIEventListener.VoidDelegate OnDragEndDelegate { get; set; }
	public UGCUIEventListener.ObjectDelegate OnDropDelegate { get; set; }
	public UGCUIEventListener.KeyCodeDelegate OnKeyDelegate { get; set; }
	public UGCUIEventListener.BoolDelegate OnTooltipDelegate { get; set; }
	private bool IsColliderEnabled { get; }

	// Methods

	// RVA: 0x59BCB58 Offset: 0x59BCB58 VA: 0x59BCB58
	public UGCUIEventListener.VoidDelegate get_OnSubmitDelegate() { }

	// RVA: 0x59BCBB8 Offset: 0x59BCBB8 VA: 0x59BCBB8
	public void set_OnSubmitDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BCD04 Offset: 0x59BCD04 VA: 0x59BCD04
	public UGCUIEventListener.VoidDelegate get_OnClickDelegate() { }

	// RVA: 0x59BCD64 Offset: 0x59BCD64 VA: 0x59BCD64
	public void set_OnClickDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BCDEC Offset: 0x59BCDEC VA: 0x59BCDEC
	public UGCUIEventListener.VoidDelegate get_OnDoubleClickDelegate() { }

	// RVA: 0x59BCE4C Offset: 0x59BCE4C VA: 0x59BCE4C
	public void set_OnDoubleClickDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BCED4 Offset: 0x59BCED4 VA: 0x59BCED4
	public UGCUIEventListener.BoolDelegate get_OnHoverDelegate() { }

	// RVA: 0x59BCF34 Offset: 0x59BCF34 VA: 0x59BCF34
	public void set_OnHoverDelegate(UGCUIEventListener.BoolDelegate value) { }

	// RVA: 0x59BCFBC Offset: 0x59BCFBC VA: 0x59BCFBC
	public UGCUIEventListener.BoolDelegate get_OnPressDelegate() { }

	// RVA: 0x59BD01C Offset: 0x59BD01C VA: 0x59BD01C
	public void set_OnPressDelegate(UGCUIEventListener.BoolDelegate value) { }

	// RVA: 0x59BD0A4 Offset: 0x59BD0A4 VA: 0x59BD0A4
	public UGCUIEventListener.BoolDelegate get_OnSelectDelegate() { }

	// RVA: 0x59BD104 Offset: 0x59BD104 VA: 0x59BD104
	public void set_OnSelectDelegate(UGCUIEventListener.BoolDelegate value) { }

	// RVA: 0x59BD18C Offset: 0x59BD18C VA: 0x59BD18C
	public UGCUIEventListener.FloatDelegate get_OnScrollDelegate() { }

	// RVA: 0x59BD1EC Offset: 0x59BD1EC VA: 0x59BD1EC
	public void set_OnScrollDelegate(UGCUIEventListener.FloatDelegate value) { }

	// RVA: 0x59BD274 Offset: 0x59BD274 VA: 0x59BD274
	public UGCUIEventListener.VoidDelegate get_OnDragStartDelegate() { }

	// RVA: 0x59BD2D4 Offset: 0x59BD2D4 VA: 0x59BD2D4
	public void set_OnDragStartDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BD35C Offset: 0x59BD35C VA: 0x59BD35C
	public UGCUIEventListener.VectorDelegate get_OnDragDelegate() { }

	// RVA: 0x59BD3BC Offset: 0x59BD3BC VA: 0x59BD3BC
	public void set_OnDragDelegate(UGCUIEventListener.VectorDelegate value) { }

	// RVA: 0x59BD444 Offset: 0x59BD444 VA: 0x59BD444
	public UGCUIEventListener.VoidDelegate get_OnDragOverDelegate() { }

	// RVA: 0x59BD4A4 Offset: 0x59BD4A4 VA: 0x59BD4A4
	public void set_OnDragOverDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BD52C Offset: 0x59BD52C VA: 0x59BD52C
	public UGCUIEventListener.VoidDelegate get_OnDragOutDelegate() { }

	// RVA: 0x59BD58C Offset: 0x59BD58C VA: 0x59BD58C
	public void set_OnDragOutDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BD614 Offset: 0x59BD614 VA: 0x59BD614
	public UGCUIEventListener.VoidDelegate get_OnDragEndDelegate() { }

	// RVA: 0x59BD674 Offset: 0x59BD674 VA: 0x59BD674
	public void set_OnDragEndDelegate(UGCUIEventListener.VoidDelegate value) { }

	// RVA: 0x59BD6FC Offset: 0x59BD6FC VA: 0x59BD6FC
	public UGCUIEventListener.ObjectDelegate get_OnDropDelegate() { }

	// RVA: 0x59BD75C Offset: 0x59BD75C VA: 0x59BD75C
	public void set_OnDropDelegate(UGCUIEventListener.ObjectDelegate value) { }

	// RVA: 0x59BD7E4 Offset: 0x59BD7E4 VA: 0x59BD7E4
	public UGCUIEventListener.KeyCodeDelegate get_OnKeyDelegate() { }

	// RVA: 0x59BD844 Offset: 0x59BD844 VA: 0x59BD844
	public void set_OnKeyDelegate(UGCUIEventListener.KeyCodeDelegate value) { }

	// RVA: 0x59BD8CC Offset: 0x59BD8CC VA: 0x59BD8CC
	public UGCUIEventListener.BoolDelegate get_OnTooltipDelegate() { }

	// RVA: 0x59BD92C Offset: 0x59BD92C VA: 0x59BD92C
	public void set_OnTooltipDelegate(UGCUIEventListener.BoolDelegate value) { }

	// RVA: 0x59BD9B4 Offset: 0x59BD9B4 VA: 0x59BD9B4
	private bool get_IsColliderEnabled() { }

	// RVA: 0x59BDB34 Offset: 0x59BDB34 VA: 0x59BDB34
	private void Init() { }

	// RVA: 0x59BDBA0 Offset: 0x59BDBA0 VA: 0x59BDBA0
	private void OnSubmit() { }

	// RVA: 0x59BDC38 Offset: 0x59BDC38 VA: 0x59BDC38
	private void OnClick() { }

	// RVA: 0x59BDE5C Offset: 0x59BDE5C VA: 0x59BDE5C
	private void OnDoubleClick() { }

	// RVA: 0x59BDEF4 Offset: 0x59BDEF4 VA: 0x59BDEF4
	private void OnHover(bool isOver) { }

	// RVA: 0x59BDFA8 Offset: 0x59BDFA8 VA: 0x59BDFA8
	private void OnPress(bool isPressed) { }

	// RVA: 0x59BE05C Offset: 0x59BE05C VA: 0x59BE05C
	private void OnSelect(bool selected) { }

	// RVA: 0x59BE110 Offset: 0x59BE110 VA: 0x59BE110
	private void OnScroll(float delta) { }

	// RVA: 0x59BE1C4 Offset: 0x59BE1C4 VA: 0x59BE1C4
	private void OnDragStart() { }

	// RVA: 0x59BE250 Offset: 0x59BE250 VA: 0x59BE250
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x59BE304 Offset: 0x59BE304 VA: 0x59BE304
	private void OnDragOver() { }

	// RVA: 0x59BE39C Offset: 0x59BE39C VA: 0x59BE39C
	private void OnDragOut() { }

	// RVA: 0x59BE434 Offset: 0x59BE434 VA: 0x59BE434
	private void OnDragEnd() { }

	// RVA: 0x59BE508 Offset: 0x59BE508 VA: 0x59BE508
	private void OnDrop(GameObject go) { }

	// RVA: 0x59BE5BC Offset: 0x59BE5BC VA: 0x59BE5BC
	private void OnKey(KeyCode key) { }

	// RVA: 0x59BE670 Offset: 0x59BE670 VA: 0x59BE670
	private void OnTooltip(bool show) { }

	// RVA: 0x59BE724 Offset: 0x59BE724 VA: 0x59BE724
	private void OnDestroy() { }

	// RVA: 0x59BDD18 Offset: 0x59BDD18 VA: 0x59BDD18
	private void Check(Action action, uint autoReleaseTime = 100) { }

	// RVA: 0x59BCC40 Offset: 0x59BCC40 VA: 0x59BCC40
	private void ReleaseMutex() { }

	// RVA: 0x59BE7E8 Offset: 0x59BE7E8 VA: 0x59BE7E8
	public static UGCUIEventListener Get(GameObject go, bool mutex = false) { }

	// RVA: 0x59BE970 Offset: 0x59BE970 VA: 0x59BE970
	public void .ctor() { }

	// RVA: 0x59BE978 Offset: 0x59BE978 VA: 0x59BE978
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x59BE9F8 Offset: 0x59BE9F8 VA: 0x59BE9F8
	private void <OnClick>b__74_0() { }

	[CompilerGenerated]
	// RVA: 0x59BEA34 Offset: 0x59BEA34 VA: 0x59BEA34
	private void <OnDragEnd>b__84_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class VoidDelegate : MulticastDelegate // TypeDefIndex: 33548
{

	// Methods

	// RVA: 0x59BEAF4 Offset: 0x59BEAF4 VA: 0x59BEAF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x59BEBA8 Offset: 0x59BEBA8 VA: 0x59BEBA8 Slot: 13
	public virtual void Invoke(GameObject go);

	// RVA: 0x59BEBBC Offset: 0x59BEBBC VA: 0x59BEBBC Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, AsyncCallback callback, object object);

	// RVA: 0x59BEC0C Offset: 0x59BEC0C VA: 0x59BEC0C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class BoolDelegate : MulticastDelegate // TypeDefIndex: 33549
{

	// Methods

	// RVA: 0x59BECAC Offset: 0x59BECAC VA: 0x59BECAC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x59BED68 Offset: 0x59BED68 VA: 0x59BED68 Slot: 13
	public virtual void Invoke(GameObject go, bool state);

	// RVA: 0x59BED7C Offset: 0x59BED7C VA: 0x59BED7C Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, bool state, AsyncCallback callback, object object);

	// RVA: 0x59BEE40 Offset: 0x59BEE40 VA: 0x59BEE40 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class FloatDelegate : MulticastDelegate // TypeDefIndex: 33550
{

	// Methods

	// RVA: 0x59BEEE0 Offset: 0x59BEEE0 VA: 0x59BEEE0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x59BEF9C Offset: 0x59BEF9C VA: 0x59BEF9C Slot: 13
	public virtual void Invoke(GameObject go, float delta);

	// RVA: 0x59BEFB0 Offset: 0x59BEFB0 VA: 0x59BEFB0 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, float delta, AsyncCallback callback, object object);

	// RVA: 0x59BF074 Offset: 0x59BF074 VA: 0x59BF074 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class VectorDelegate : MulticastDelegate // TypeDefIndex: 33551
{

	// Methods

	// RVA: 0x59BF11C Offset: 0x59BF11C VA: 0x59BF11C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x59BF1D8 Offset: 0x59BF1D8 VA: 0x59BF1D8 Slot: 13
	public virtual void Invoke(GameObject go, Vector2 delta);

	// RVA: 0x59BF1EC Offset: 0x59BF1EC VA: 0x59BF1EC Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, Vector2 delta, AsyncCallback callback, object object);

	// RVA: 0x59BF2B0 Offset: 0x59BF2B0 VA: 0x59BF2B0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class ObjectDelegate : MulticastDelegate // TypeDefIndex: 33552
{

	// Methods

	// RVA: 0x59BF350 Offset: 0x59BF350 VA: 0x59BF350
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x59BF40C Offset: 0x59BF40C VA: 0x59BF40C Slot: 13
	public virtual void Invoke(GameObject go, GameObject obj);

	// RVA: 0x59BF420 Offset: 0x59BF420 VA: 0x59BF420 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, GameObject obj, AsyncCallback callback, object object);

	// RVA: 0x59BF47C Offset: 0x59BF47C VA: 0x59BF47C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class KeyCodeDelegate : MulticastDelegate // TypeDefIndex: 33553
{

	// Methods

	// RVA: 0x59BF51C Offset: 0x59BF51C VA: 0x59BF51C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x59BF5D8 Offset: 0x59BF5D8 VA: 0x59BF5D8 Slot: 13
	public virtual void Invoke(GameObject go, KeyCode key);

	// RVA: 0x59BF5EC Offset: 0x59BF5EC VA: 0x59BF5EC Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, KeyCode key, AsyncCallback callback, object object);

	// RVA: 0x59BF6B0 Offset: 0x59BF6B0 VA: 0x59BF6B0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
