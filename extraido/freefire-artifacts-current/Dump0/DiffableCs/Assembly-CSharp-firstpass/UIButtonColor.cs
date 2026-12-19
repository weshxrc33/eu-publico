// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Button Color")]
public class UIButtonColor : UIWidgetContainer // TypeDefIndex: 41521
{

	// Fields
	public GameObject tweenTarget; // 0x20
	public Color hover; // 0x28
	public Color pressed; // 0x38
	public Color disabledColor; // 0x48
	public float duration; // 0x58
	protected Color mStartingColor; // 0x5C
	protected Color mDefaultColor; // 0x6C
	protected bool mInitDone; // 0x7C
	protected UIWidget mWidget; // 0x80
	protected UIButtonColor.State mState; // 0x88
	[CompilerGenerated]
	private bool <isAllowStateOnlyUpdate>k__BackingField; // 0x8C

	// Properties
	public UIButtonColor.State state { get; set; }
	public Color defaultColor { get; set; }
	public virtual bool isEnabled { get; set; }
	public virtual bool isAllowStateOnlyUpdate { get; set; }

	// Methods

	// RVA: 0x13DADB0 Offset: 0x13DADB0 VA: 0x13DADB0
	public UIButtonColor.State get_state() { }

	// RVA: 0x13DADB8 Offset: 0x13DADB8 VA: 0x13DADB8
	public void set_state(UIButtonColor.State value) { }

	// RVA: 0x13DADF8 Offset: 0x13DADF8 VA: 0x13DADF8
	public Color get_defaultColor() { }

	// RVA: 0x13DAE3C Offset: 0x13DAE3C VA: 0x13DAE3C
	public void set_defaultColor(Color value) { }

	// RVA: 0x13DAECC Offset: 0x13DAECC VA: 0x13DAECC Slot: 4
	public virtual bool get_isEnabled() { }

	// RVA: 0x13DAED4 Offset: 0x13DAED4 VA: 0x13DAED4 Slot: 5
	public virtual void set_isEnabled(bool value) { }

	[CompilerGenerated]
	// RVA: 0x13DAEDC Offset: 0x13DAEDC VA: 0x13DAEDC Slot: 6
	public virtual bool get_isAllowStateOnlyUpdate() { }

	[CompilerGenerated]
	// RVA: 0x13DAEE4 Offset: 0x13DAEE4 VA: 0x13DAEE4 Slot: 7
	public virtual void set_isAllowStateOnlyUpdate(bool value) { }

	// RVA: 0x13DAEEC Offset: 0x13DAEEC VA: 0x13DAEEC
	public void ResetDefaultColor() { }

	// RVA: 0x13DAF6C Offset: 0x13DAF6C VA: 0x13DAF6C
	public void CacheDefaultColor() { }

	// RVA: 0x13DAFAC Offset: 0x13DAFAC VA: 0x13DAFAC
	private void Start() { }

	// RVA: 0x13D9CE0 Offset: 0x13D9CE0 VA: 0x13D9CE0 Slot: 8
	protected virtual void OnInit() { }

	// RVA: 0x13DB030 Offset: 0x13DB030 VA: 0x13DB030 Slot: 9
	protected virtual void OnEnable() { }

	// RVA: 0x13DB260 Offset: 0x13DB260 VA: 0x13DB260 Slot: 10
	protected virtual void OnDisable() { }

	// RVA: 0x13DB3BC Offset: 0x13DB3BC VA: 0x13DB3BC Slot: 11
	protected virtual void OnHover(bool isOver) { }

	// RVA: 0x13DB4E4 Offset: 0x13DB4E4 VA: 0x13DB4E4 Slot: 12
	protected virtual void OnPress(bool isPressed) { }

	// RVA: 0x13DA288 Offset: 0x13DA288 VA: 0x13DA288 Slot: 13
	protected virtual void OnDragOver() { }

	// RVA: 0x13DA4B4 Offset: 0x13DA4B4 VA: 0x13DA4B4 Slot: 14
	protected virtual void OnDragOut() { }

	// RVA: 0x13DAAF4 Offset: 0x13DAAF4 VA: 0x13DAAF4 Slot: 15
	public virtual void SetState(UIButtonColor.State state, bool instant) { }

	// RVA: 0x13DB77C Offset: 0x13DB77C VA: 0x13DB77C
	public void UpdateColor(bool instant) { }

	// RVA: 0x13DAC88 Offset: 0x13DAC88 VA: 0x13DAC88
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum State // TypeDefIndex: 41520
{

	// Fields
	public int value__; // 0x0
	public const UIButtonColor.State Normal = 0;
	public const UIButtonColor.State Hover = 1;
	public const UIButtonColor.State Pressed = 2;
	public const UIButtonColor.State Disabled = 3;
}
