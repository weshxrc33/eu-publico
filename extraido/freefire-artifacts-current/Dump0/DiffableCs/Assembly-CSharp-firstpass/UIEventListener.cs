// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour // TypeDefIndex: 41655
{

	// Fields
	public object parameter; // 0x20
	public UIEventListener.VoidDelegate onSubmit; // 0x28
	public UIEventListener.VoidDelegate onClick; // 0x30
	public UIEventListener.VoidDelegate onDoubleClick; // 0x38
	public UIEventListener.BoolDelegate onHover; // 0x40
	public UIEventListener.BoolDelegate onPress; // 0x48
	public UIEventListener.BoolDelegate onSelect; // 0x50
	public UIEventListener.FloatDelegate onScroll; // 0x58
	public UIEventListener.VoidDelegate onDragStart; // 0x60
	public UIEventListener.VectorDelegate onDrag; // 0x68
	public UIEventListener.VoidDelegate onDragOver; // 0x70
	public UIEventListener.VoidDelegate onDragOut; // 0x78
	public UIEventListener.VoidDelegate onDragEnd; // 0x80
	public UIEventListener.ObjectDelegate onDrop; // 0x88
	public UIEventListener.KeyCodeDelegate onKey; // 0x90
	public UIEventListener.BoolDelegate onTooltip; // 0x98

	// Properties
	private bool isColliderEnabled { get; }

	// Methods

	// RVA: 0x14D6520 Offset: 0x14D6520 VA: 0x14D6520
	private bool get_isColliderEnabled() { }

	// RVA: 0x14D6660 Offset: 0x14D6660 VA: 0x14D6660
	private void OnSubmit() { }

	// RVA: 0x14D66B4 Offset: 0x14D66B4 VA: 0x14D66B4
	private void OnClick() { }

	// RVA: 0x14D6708 Offset: 0x14D6708 VA: 0x14D6708
	private void OnDoubleClick() { }

	// RVA: 0x14D675C Offset: 0x14D675C VA: 0x14D675C
	private void OnHover(bool isOver) { }

	// RVA: 0x14D67C4 Offset: 0x14D67C4 VA: 0x14D67C4
	private void OnPress(bool isPressed) { }

	// RVA: 0x14D682C Offset: 0x14D682C VA: 0x14D682C
	private void OnSelect(bool selected) { }

	// RVA: 0x14D6894 Offset: 0x14D6894 VA: 0x14D6894
	private void OnScroll(float delta) { }

	// RVA: 0x14D68FC Offset: 0x14D68FC VA: 0x14D68FC
	private void OnDragStart() { }

	// RVA: 0x14D6940 Offset: 0x14D6940 VA: 0x14D6940
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x14D69A0 Offset: 0x14D69A0 VA: 0x14D69A0
	private void OnDragOver() { }

	// RVA: 0x14D69F4 Offset: 0x14D69F4 VA: 0x14D69F4
	private void OnDragOut() { }

	// RVA: 0x14D6A48 Offset: 0x14D6A48 VA: 0x14D6A48
	private void OnDragEnd() { }

	// RVA: 0x14D6A8C Offset: 0x14D6A8C VA: 0x14D6A8C
	private void OnDrop(GameObject go) { }

	// RVA: 0x14D6AF4 Offset: 0x14D6AF4 VA: 0x14D6AF4
	private void OnKey(KeyCode key) { }

	// RVA: 0x14D6B5C Offset: 0x14D6B5C VA: 0x14D6B5C
	private void OnTooltip(bool show) { }

	// RVA: 0x14D6BC4 Offset: 0x14D6BC4 VA: 0x14D6BC4
	public static UIEventListener Get(GameObject go) { }

	// RVA: 0x14D6CA4 Offset: 0x14D6CA4 VA: 0x14D6CA4
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class VoidDelegate : MulticastDelegate // TypeDefIndex: 41649
{

	// Methods

	// RVA: 0x14D6D30 Offset: 0x14D6D30 VA: 0x14D6D30
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D6DE4 Offset: 0x14D6DE4 VA: 0x14D6DE4 Slot: 13
	public virtual void Invoke(GameObject go);

	// RVA: 0x14D6DF8 Offset: 0x14D6DF8 VA: 0x14D6DF8 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, AsyncCallback callback, object object);

	// RVA: 0x14D6E48 Offset: 0x14D6E48 VA: 0x14D6E48 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class BoolDelegate : MulticastDelegate // TypeDefIndex: 41650
{

	// Methods

	// RVA: 0x14D6EE8 Offset: 0x14D6EE8 VA: 0x14D6EE8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D6FA4 Offset: 0x14D6FA4 VA: 0x14D6FA4 Slot: 13
	public virtual void Invoke(GameObject go, bool state);

	// RVA: 0x14D6FB8 Offset: 0x14D6FB8 VA: 0x14D6FB8 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, bool state, AsyncCallback callback, object object);

	// RVA: 0x14D707C Offset: 0x14D707C VA: 0x14D707C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class FloatDelegate : MulticastDelegate // TypeDefIndex: 41651
{

	// Methods

	// RVA: 0x14D711C Offset: 0x14D711C VA: 0x14D711C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D71D8 Offset: 0x14D71D8 VA: 0x14D71D8 Slot: 13
	public virtual void Invoke(GameObject go, float delta);

	// RVA: 0x14D71EC Offset: 0x14D71EC VA: 0x14D71EC Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, float delta, AsyncCallback callback, object object);

	// RVA: 0x14D72B0 Offset: 0x14D72B0 VA: 0x14D72B0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class VectorDelegate : MulticastDelegate // TypeDefIndex: 41652
{

	// Methods

	// RVA: 0x14D7358 Offset: 0x14D7358 VA: 0x14D7358
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D7414 Offset: 0x14D7414 VA: 0x14D7414 Slot: 13
	public virtual void Invoke(GameObject go, Vector2 delta);

	// RVA: 0x14D7428 Offset: 0x14D7428 VA: 0x14D7428 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, Vector2 delta, AsyncCallback callback, object object);

	// RVA: 0x14D74EC Offset: 0x14D74EC VA: 0x14D74EC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class ObjectDelegate : MulticastDelegate // TypeDefIndex: 41653
{

	// Methods

	// RVA: 0x14D758C Offset: 0x14D758C VA: 0x14D758C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D7648 Offset: 0x14D7648 VA: 0x14D7648 Slot: 13
	public virtual void Invoke(GameObject go, GameObject obj);

	// RVA: 0x14D765C Offset: 0x14D765C VA: 0x14D765C Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, GameObject obj, AsyncCallback callback, object object);

	// RVA: 0x14D76B8 Offset: 0x14D76B8 VA: 0x14D76B8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public sealed class KeyCodeDelegate : MulticastDelegate // TypeDefIndex: 41654
{

	// Methods

	// RVA: 0x14D7758 Offset: 0x14D7758 VA: 0x14D7758
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x14D7814 Offset: 0x14D7814 VA: 0x14D7814 Slot: 13
	public virtual void Invoke(GameObject go, KeyCode key);

	// RVA: 0x14D7828 Offset: 0x14D7828 VA: 0x14D7828 Slot: 14
	public virtual IAsyncResult BeginInvoke(GameObject go, KeyCode key, AsyncCallback callback, object object);

	// RVA: 0x14D78EC Offset: 0x14D78EC VA: 0x14D78EC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
