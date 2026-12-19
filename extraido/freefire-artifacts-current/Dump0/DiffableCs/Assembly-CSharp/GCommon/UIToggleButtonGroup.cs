// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIToggleButtonGroup : MonoBehaviour // TypeDefIndex: 39408
{

	// Fields
	public UIToggleButton[] toggleButtons; // 0x20
	public UIToggleButton DefaultClickBtn; // 0x28
	public UIToggleButtonGroup.OnItemSelect OnItemSelectCallback; // 0x30
	public UIToggleButtonGroup.OnItemSelect OnItemUnSelectCallback; // 0x38
	public UIToggleButtonGroup.OnItemAwakeFinished OnAwakeCallback; // 0x40

	// Methods

	// RVA: 0x72F8F48 Offset: 0x72F8F48 VA: 0x72F8F48
	private void Awake() { }

	// RVA: 0x72F8F78 Offset: 0x72F8F78 VA: 0x72F8F78 Slot: 4
	protected virtual void OnAwake() { }

	// RVA: 0x72F916C Offset: 0x72F916C VA: 0x72F916C
	private void OnDestroy() { }

	// RVA: 0x72F9178 Offset: 0x72F9178 VA: 0x72F9178
	public void ResetAllToggleButton(bool includeInactive = true) { }

	// RVA: 0x72F9384 Offset: 0x72F9384 VA: 0x72F9384
	public void ToggleGroupAutoInvoke(bool enable) { }

	// RVA: 0x72F93C8 Offset: 0x72F93C8 VA: 0x72F93C8 Slot: 5
	public virtual void OnSelectButton(UIToggleButton selectedButton) { }

	// RVA: 0x72F9618 Offset: 0x72F9618 VA: 0x72F9618
	public void OnSelectItemByIndex(int index) { }

	// RVA: 0x72F95BC Offset: 0x72F95BC VA: 0x72F95BC
	public void RefreshButtonStates() { }

	// RVA: 0x72F9220 Offset: 0x72F9220 VA: 0x72F9220
	public void RebindButtons() { }

	// RVA: 0x72F97B4 Offset: 0x72F97B4 VA: 0x72F97B4
	public void SetToggleButtonSelectEnable(bool enable) { }

	// RVA: 0x72F97FC Offset: 0x72F97FC VA: 0x72F97FC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnItemSelect : MulticastDelegate // TypeDefIndex: 39405
{

	// Methods

	// RVA: 0x72F9A7C Offset: 0x72F9A7C VA: 0x72F9A7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72F9BA0 Offset: 0x72F9BA0 VA: 0x72F9BA0 Slot: 13
	public virtual void Invoke(UIToggleButton selectButton);

	// RVA: 0x72F9BB4 Offset: 0x72F9BB4 VA: 0x72F9BB4 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIToggleButton selectButton, AsyncCallback callback, object object);

	// RVA: 0x72F9C04 Offset: 0x72F9C04 VA: 0x72F9C04 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnItemUnSelect : MulticastDelegate // TypeDefIndex: 39406
{

	// Methods

	// RVA: 0x72F9E88 Offset: 0x72F9E88 VA: 0x72F9E88
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72F9FAC Offset: 0x72F9FAC VA: 0x72F9FAC Slot: 13
	public virtual void Invoke(UIToggleButton selectButton);

	// RVA: 0x72F9FC0 Offset: 0x72F9FC0 VA: 0x72F9FC0 Slot: 14
	public virtual IAsyncResult BeginInvoke(UIToggleButton selectButton, AsyncCallback callback, object object);

	// RVA: 0x72FA010 Offset: 0x72FA010 VA: 0x72FA010 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnItemAwakeFinished : MulticastDelegate // TypeDefIndex: 39407
{

	// Methods

	// RVA: 0x72FA074 Offset: 0x72FA074 VA: 0x72FA074
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x72FA114 Offset: 0x72FA114 VA: 0x72FA114 Slot: 13
	public virtual void Invoke();

	// RVA: 0x72FA128 Offset: 0x72FA128 VA: 0x72FA128 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x72FA180 Offset: 0x72FA180 VA: 0x72FA180 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
