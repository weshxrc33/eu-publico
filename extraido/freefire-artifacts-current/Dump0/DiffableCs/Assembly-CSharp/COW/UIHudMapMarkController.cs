// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapMarkController : UIHudNameBaseController // TypeDefIndex: 21640
{

	// Fields
	private UIHudMapMarkView m_View; // 0x108
	private Vector3 m_MarkPosition; // 0x110

	// Methods

	// RVA: 0x36DD5E4 Offset: 0x36DD5E4 VA: 0x36DD5E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x36DD690 Offset: 0x36DD690 VA: 0x36DD690 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36DD8CC Offset: 0x36DD8CC VA: 0x36DD8CC Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x36DD928 Offset: 0x36DD928 VA: 0x36DD928 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x36DD988 Offset: 0x36DD988 VA: 0x36DD988 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x36DD9F4 Offset: 0x36DD9F4 VA: 0x36DD9F4 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x36DDA64 Offset: 0x36DDA64 VA: 0x36DDA64
	private void DelayClose() { }

	// RVA: 0x36DDB8C Offset: 0x36DDB8C VA: 0x36DDB8C
	private void RefreshMarkIconSprite(UISprite icon, int index) { }

	// RVA: 0x36DDD14 Offset: 0x36DDD14 VA: 0x36DDD14
	public void .ctor() { }

	// RVA: 0x36DDD84 Offset: 0x36DDD84 VA: 0x36DDD84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36DDD8C Offset: 0x36DDD8C VA: 0x36DDD8C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x36DDD94 Offset: 0x36DDD94 VA: 0x36DDD94
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x36DDD9C Offset: 0x36DDD9C VA: 0x36DDD9C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x36DDDA4 Offset: 0x36DDDA4 VA: 0x36DDDA4
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }
}
