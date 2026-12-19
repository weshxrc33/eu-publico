// Dll : Assembly-CSharp.dll
// Namespace: UnityStandardAssets.CrossPlatformInput
public abstract class VirtualInput // TypeDefIndex: 1423
{

	// Fields
	[CompilerGenerated]
	private Vector3 <virtualMousePosition>k__BackingField; // 0x10
	protected Dictionary<string, CrossPlatformInputManager.VirtualAxis> m_VirtualAxes; // 0x20
	protected Dictionary<string, CrossPlatformInputManager.VirtualButton> m_VirtualButtons; // 0x28
	protected List<string> m_AlwaysUseVirtual; // 0x30

	// Properties
	public Vector3 virtualMousePosition { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1FF7EF4 Offset: 0x1FF7EF4 VA: 0x1FF7EF4
	public Vector3 get_virtualMousePosition() { }

	[CompilerGenerated]
	// RVA: 0x1FF7F00 Offset: 0x1FF7F00 VA: 0x1FF7F00
	private void set_virtualMousePosition(Vector3 value) { }

	// RVA: 0x1FF5B14 Offset: 0x1FF5B14 VA: 0x1FF5B14
	public bool AxisExists(string name) { }

	// RVA: 0x1FF5C3C Offset: 0x1FF5C3C VA: 0x1FF5C3C
	public bool ButtonExists(string name) { }

	// RVA: 0x1FF5D2C Offset: 0x1FF5D2C VA: 0x1FF5D2C
	public void RegisterVirtualAxis(CrossPlatformInputManager.VirtualAxis axis) { }

	// RVA: 0x1FF5F90 Offset: 0x1FF5F90 VA: 0x1FF5F90
	public void RegisterVirtualButton(CrossPlatformInputManager.VirtualButton button) { }

	// RVA: 0x1FF6298 Offset: 0x1FF6298 VA: 0x1FF6298
	public void UnRegisterVirtualAxis(string name) { }

	// RVA: 0x1FF6438 Offset: 0x1FF6438 VA: 0x1FF6438
	public void UnRegisterVirtualButton(string name) { }

	// RVA: 0x1FF65DC Offset: 0x1FF65DC VA: 0x1FF65DC
	public CrossPlatformInputManager.VirtualAxis VirtualAxisReference(string name) { }

	// RVA: 0x1FF6784 Offset: 0x1FF6784 VA: 0x1FF6784
	public CrossPlatformInputManager.VirtualButton VirtualButtonReference(string name) { }

	// RVA: 0x1FF7040 Offset: 0x1FF7040 VA: 0x1FF7040
	public void SetVirtualMousePositionX(float f) { }

	// RVA: 0x1FF70D4 Offset: 0x1FF70D4 VA: 0x1FF70D4
	public void SetVirtualMousePositionY(float f) { }

	// RVA: 0x1FF7168 Offset: 0x1FF7168 VA: 0x1FF7168
	public void SetVirtualMousePositionZ(float f) { }

	// RVA: 0x1FF7F0C Offset: 0x1FF7F0C VA: 0x1FF7F0C Slot: 4
	public virtual void SetButtonClick(string name) { }

	// RVA: 0x1FF7FAC Offset: 0x1FF7FAC VA: 0x1FF7FAC Slot: 5
	public virtual void UseClicked(string name) { }

	//  Slot: 6
	public abstract float GetAxis(string name, bool raw);

	//  Slot: 7
	public abstract bool GetButton(string name);

	//  Slot: 8
	public abstract bool GetButtonDown(string name);

	//  Slot: 9
	public abstract bool GetButtonUp(string name);

	//  Slot: 10
	public abstract void SetButtonDown(string name);

	//  Slot: 11
	public abstract void SetButtonUp(string name);

	//  Slot: 12
	public abstract void SetAxisPositive(string name);

	//  Slot: 13
	public abstract void SetAxisNegative(string name);

	//  Slot: 14
	public abstract void SetAxisZero(string name);

	//  Slot: 15
	public abstract void SetAxis(string name, float value);

	//  Slot: 16
	public abstract Vector3 MousePosition();

	//  Slot: 17
	public abstract bool GetKeyCodeButton(KeyCode kc);

	// RVA: 0x1FF804C Offset: 0x1FF804C VA: 0x1FF804C
	protected void .ctor() { }
}
