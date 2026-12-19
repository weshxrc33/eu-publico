// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudJoystick : UGCHudWidget // TypeDefIndex: 33578
{

	// Fields
	protected BoxCollider m_Col; // 0x118
	public UISprite m_Joystick; // 0x120
	public UISprite m_JoystickBG; // 0x128
	public UISprite m_Arrow; // 0x130
	private UIEventTrigger m_Trigger; // 0x138
	private EventDelegate m_OnPress; // 0x140
	private EventDelegate m_OnRelease; // 0x148
	private EventDelegate m_OnDrag; // 0x150
	private UICamera.MouseOrTouch m_Touch; // 0x158
	private bool m_Pressed; // 0x160
	private Vector2 m_Pos; // 0x164
	private Vector2 m_RootPos; // 0x16C
	private string m_VirtualAxisName; // 0x178
	public Vector2 m_DefaultPos; // 0x180
	public int m_JoystickCapDragRadius; // 0x188
	public int m_ArrowOffset; // 0x18C
	public float m_ActivatedAlpha; // 0x190
	public float m_InactivatedAlpha; // 0x194
	private object[] m_EventArgs1; // 0x198

	// Properties
	public BoxCollider Col { get; }

	// Methods

	// RVA: 0x59D944C Offset: 0x59D944C VA: 0x59D944C Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59D94AC Offset: 0x59D94AC VA: 0x59D94AC
	public BoxCollider get_Col() { }

	// RVA: 0x59D95BC Offset: 0x59D95BC VA: 0x59D95BC
	private void Update() { }

	// RVA: 0x59D9A78 Offset: 0x59D9A78 VA: 0x59D9A78 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59D9C7C Offset: 0x59D9C7C VA: 0x59D9C7C Slot: 10
	protected override void OnInternalDisable() { }

	// RVA: 0x59D9F90 Offset: 0x59D9F90 VA: 0x59D9F90
	public void Register() { }

	// RVA: 0x59DA3A4 Offset: 0x59DA3A4 VA: 0x59DA3A4
	public void Unregister() { }

	// RVA: 0x59DA5A4 Offset: 0x59DA5A4 VA: 0x59DA5A4
	public void RegisterVirtualAxis(string axisName) { }

	// RVA: 0x59DA4E0 Offset: 0x59DA4E0 VA: 0x59DA4E0
	public void UnregisterVirtualAxis() { }

	// RVA: 0x59DA6B0 Offset: 0x59DA6B0 VA: 0x59DA6B0
	public void OnPressEvent() { }

	// RVA: 0x59DADE8 Offset: 0x59DADE8 VA: 0x59DADE8
	public void OnReleaseEvent() { }

	// RVA: 0x59DAED0 Offset: 0x59DAED0 VA: 0x59DAED0
	public void OnDragEvent() { }

	// RVA: 0x59D9CE8 Offset: 0x59D9CE8 VA: 0x59D9CE8
	public void SendEndEvent() { }

	// RVA: 0x59D97A4 Offset: 0x59D97A4 VA: 0x59D97A4
	private Vector2 GetNormalizedDelta(Vector2 delta) { }

	// RVA: 0x59D999C Offset: 0x59D999C VA: 0x59D999C
	private void UpdateVirtualAxis(Vector2 delta) { }

	// RVA: 0x59DA978 Offset: 0x59DA978 VA: 0x59DA978
	public void RefreshState() { }

	// RVA: 0x59DB00C Offset: 0x59DB00C VA: 0x59DB00C
	public void OnApplicationFocus(bool focus) { }

	// RVA: 0x59DB084 Offset: 0x59DB084 VA: 0x59DB084 Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59DB17C Offset: 0x59DB17C VA: 0x59DB17C Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59DB3A4 Offset: 0x59DB3A4 VA: 0x59DB3A4 Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59DB60C Offset: 0x59DB60C VA: 0x59DB60C
	public void .ctor() { }

	// RVA: 0x59DB768 Offset: 0x59DB768 VA: 0x59DB768
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59DB770 Offset: 0x59DB770 VA: 0x59DB770
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59DB778 Offset: 0x59DB778 VA: 0x59DB778
	public void <>iFixBaseProxy_OnInternalDisable() { }

	// RVA: 0x59DB780 Offset: 0x59DB780 VA: 0x59DB780
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59DB788 Offset: 0x59DB788 VA: 0x59DB788
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }

	// RVA: 0x59DB790 Offset: 0x59DB790 VA: 0x59DB790
	public void <>iFixBaseProxy_SetParentHasChanged() { }
}
