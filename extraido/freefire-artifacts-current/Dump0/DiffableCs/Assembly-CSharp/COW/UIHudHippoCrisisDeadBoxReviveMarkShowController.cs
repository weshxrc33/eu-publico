// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudHippoCrisisDeadBoxReviveMarkShowController : UIHudNameBaseController // TypeDefIndex: 24058
{

	// Fields
	private static float Y_OFFSET; // 0x0
	private UIHudHippoCrisisDeadBoxReviveMarkShowView m_View; // 0x108
	private NBFBKCMPMOB m_DeadBox; // 0x110
	private uint m_PlayerId; // 0x118
	private uint m_DelayHideCallID; // 0x11C

	// Methods

	// RVA: 0x425F8F0 Offset: 0x425F8F0 VA: 0x425F8F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x425F99C Offset: 0x425F99C VA: 0x425F99C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x425FC18 Offset: 0x425FC18 VA: 0x425FC18 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x425FC7C Offset: 0x425FC7C VA: 0x425FC7C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x425FDEC Offset: 0x425FDEC VA: 0x425FDEC
	private void Update() { }

	// RVA: 0x425FE48 Offset: 0x425FE48 VA: 0x425FE48 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x425FEA8 Offset: 0x425FEA8 VA: 0x425FEA8 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x425FF08 Offset: 0x425FF08 VA: 0x425FF08 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x425FF78 Offset: 0x425FF78 VA: 0x425FF78 Slot: 74
	protected override Vector4 GetWidgetDirOffset() { }

	// RVA: 0x425FFF0 Offset: 0x425FFF0 VA: 0x425FFF0 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x4260120 Offset: 0x4260120 VA: 0x4260120 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x4260180 Offset: 0x4260180 VA: 0x4260180
	public void SetBindDeadBox(NBFBKCMPMOB deadBox) { }

	// RVA: 0x426040C Offset: 0x426040C VA: 0x426040C
	private void OnPlayerRequestRevive(uint playerId) { }

	// RVA: 0x4260570 Offset: 0x4260570 VA: 0x4260570
	private void HideRequestReviveEffect() { }

	// RVA: 0x42605F0 Offset: 0x42605F0 VA: 0x42605F0
	public void .ctor() { }

	// RVA: 0x42605F8 Offset: 0x42605F8 VA: 0x42605F8
	private static void .cctor() { }

	// RVA: 0x426064C Offset: 0x426064C VA: 0x426064C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4260654 Offset: 0x4260654 VA: 0x4260654
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x426065C Offset: 0x426065C VA: 0x426065C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4260664 Offset: 0x4260664 VA: 0x4260664
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x426066C Offset: 0x426066C VA: 0x426066C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x4260674 Offset: 0x4260674 VA: 0x4260674
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }

	// RVA: 0x426067C Offset: 0x426067C VA: 0x426067C
	public Vector4 <>iFixBaseProxy_GetWidgetDirOffset() { }

	// RVA: 0x4260684 Offset: 0x4260684 VA: 0x4260684
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x426068C Offset: 0x426068C VA: 0x426068C
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }
}
