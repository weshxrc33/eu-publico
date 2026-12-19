// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudActivityPopup2Controller : UIBaseController // TypeDefIndex: 21084
{

	// Fields
	private static ResourceID m_ResourceID; // 0x0
	private UIHudActivityPopup2View m_View; // 0xB0
	private float m_delayCallTime; // 0xB8
	private int m_TopAnchorAbsolute; // 0xBC
	private int m_BottomAnchorAbsolute; // 0xC0

	// Methods

	// RVA: 0x33DB51C Offset: 0x33DB51C VA: 0x33DB51C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33DB5C8 Offset: 0x33DB5C8 VA: 0x33DB5C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33DB7BC Offset: 0x33DB7BC VA: 0x33DB7BC
	public void SetMessage(string message, string messag2, ResourceID showIcon, float duration, int yOffset = 0) { }

	// RVA: 0x33DBA7C Offset: 0x33DBA7C VA: 0x33DBA7C
	private void CancelDelayCall() { }

	// RVA: 0x33DBAD8 Offset: 0x33DBAD8 VA: 0x33DBAD8
	private void Update() { }

	// RVA: 0x33DBC04 Offset: 0x33DBC04 VA: 0x33DBC04 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x33DBCB0 Offset: 0x33DBCB0 VA: 0x33DBCB0
	public void SetDepth(int depth) { }

	// RVA: 0x33DBD5C Offset: 0x33DBD5C VA: 0x33DBD5C
	public void .ctor() { }

	// RVA: 0x33DBDE4 Offset: 0x33DBDE4 VA: 0x33DBDE4
	private static void .cctor() { }

	// RVA: 0x33DBE60 Offset: 0x33DBE60 VA: 0x33DBE60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33DBE68 Offset: 0x33DBE68 VA: 0x33DBE68
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InstantiationContext : IDisposable // TypeDefIndex: 21083
{

	// Fields
	private readonly ResourceID m_PreviousResourceID; // 0x10

	// Methods

	// RVA: 0x33DBE70 Offset: 0x33DBE70 VA: 0x33DBE70
	public void .ctor(ResourceID resID) { }

	// RVA: 0x33DBEF0 Offset: 0x33DBEF0 VA: 0x33DBEF0 Slot: 4
	public void Dispose() { }
}
