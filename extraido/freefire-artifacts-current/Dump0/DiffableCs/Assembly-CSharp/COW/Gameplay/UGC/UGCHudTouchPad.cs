// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudTouchPad : UGCHudWidget // TypeDefIndex: 33597
{

	// Fields
	protected BoxCollider m_Col; // 0x118
	private bool m_AllowPressedOutside; // 0x120
	private bool m_Pressed; // 0x121
	private bool m_Dragging; // 0x122
	private Vector2 m_LastPos; // 0x124
	private UICamera.MouseOrTouch m_Touch; // 0x130
	private UIEventTrigger m_Trigger; // 0x138
	private EventDelegate m_OnPress; // 0x140
	private EventDelegate m_OnRelease; // 0x148
	private EventDelegate m_OnDragStart; // 0x150
	private EventDelegate m_OnDrag; // 0x158
	private EventDelegate m_OnDragEnd; // 0x160
	private object[] m_EventArgs1; // 0x168
	private object[] m_EventArgs2; // 0x170
	private object[] m_EventArgs4; // 0x178

	// Properties
	public BoxCollider Col { get; }
	public bool AllowPressedOutside { get; set; }

	// Methods

	// RVA: 0x59E7CD0 Offset: 0x59E7CD0 VA: 0x59E7CD0 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E7D30 Offset: 0x59E7D30 VA: 0x59E7D30
	public BoxCollider get_Col() { }

	// RVA: 0x59E7E40 Offset: 0x59E7E40 VA: 0x59E7E40
	public bool get_AllowPressedOutside() { }

	// RVA: 0x59E7EA0 Offset: 0x59E7EA0 VA: 0x59E7EA0
	public void set_AllowPressedOutside(bool value) { }

	// RVA: 0x59E85AC Offset: 0x59E85AC VA: 0x59E85AC Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59E87B0 Offset: 0x59E87B0 VA: 0x59E87B0 Slot: 10
	protected override void OnInternalDisable() { }

	// RVA: 0x59E881C Offset: 0x59E881C VA: 0x59E881C
	public void Register() { }

	// RVA: 0x59E8DE0 Offset: 0x59E8DE0 VA: 0x59E8DE0
	public void Unregister() { }

	// RVA: 0x59E8F48 Offset: 0x59E8F48 VA: 0x59E8F48
	public void OnPressEvent() { }

	// RVA: 0x59E9310 Offset: 0x59E9310 VA: 0x59E9310
	public void OnReleaseEvent() { }

	// RVA: 0x59E9530 Offset: 0x59E9530 VA: 0x59E9530
	public void OnDragStartEvent() { }

	// RVA: 0x59E99E4 Offset: 0x59E99E4 VA: 0x59E99E4
	public void OnDragEvent() { }

	// RVA: 0x59E9E58 Offset: 0x59E9E58 VA: 0x59E9E58
	public void OnDragEndEvent() { }

	// RVA: 0x59E80DC Offset: 0x59E80DC VA: 0x59E80DC
	public void SendEndEvent() { }

	// RVA: 0x59EA078 Offset: 0x59EA078 VA: 0x59EA078
	public void OnApplicationFocus(bool focus) { }

	// RVA: 0x59EA0F0 Offset: 0x59EA0F0 VA: 0x59EA0F0
	public void .ctor() { }

	// RVA: 0x59EA1F8 Offset: 0x59EA1F8 VA: 0x59EA1F8
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59EA200 Offset: 0x59EA200 VA: 0x59EA200
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59EA208 Offset: 0x59EA208 VA: 0x59EA208
	public void <>iFixBaseProxy_OnInternalDisable() { }
}
