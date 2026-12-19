// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityInteractionContentController : UIActivityContentController // TypeDefIndex: 20535
{

	// Fields
	private UIActivityInteractionContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private List<ActivityInteractionDesc> interactionDescs; // 0xC0
	private uint goPos; // 0xC8
	private string subGoPos; // 0xD0
	private EEventType m_EventType; // 0xD8
	private uint m_ActivityId; // 0xDC

	// Methods

	// RVA: 0x30FFDF4 Offset: 0x30FFDF4 VA: 0x30FFDF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x30FFEA0 Offset: 0x30FFEA0 VA: 0x30FFEA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3100120 Offset: 0x3100120 VA: 0x3100120 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x31005D0 Offset: 0x31005D0 VA: 0x31005D0
	private void CreateInteractionCompotent() { }

	// RVA: 0x310094C Offset: 0x310094C VA: 0x310094C
	private void OnGoToClick(GameObject go) { }

	// RVA: 0x31006D0 Offset: 0x31006D0 VA: 0x31006D0
	private void CreateGoPosButton(ActivityInteractionDesc interactionDesc) { }

	// RVA: 0x3100ACC Offset: 0x3100ACC VA: 0x3100ACC
	private void CreateGoPosEvent(ActivityInteractionDesc interactionDesc, UIButton goPosButton) { }

	// RVA: 0x3100D68 Offset: 0x3100D68 VA: 0x3100D68
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3100D78 Offset: 0x3100D78 VA: 0x3100D78
	private void <SetData>b__9_0() { }

	// RVA: 0x3100E68 Offset: 0x3100E68 VA: 0x3100E68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3100E70 Offset: 0x3100E70 VA: 0x3100E70
	public void <>iFixBaseProxy_SetData(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 20532
{

	// Fields
	public ActivityInteractionDesc interactionDesc; // 0x10
	public UIActivityInteractionContentController <>4__this; // 0x18
	public UIButton goPosButton; // 0x20

	// Methods

	// RVA: 0x3100D58 Offset: 0x3100D58 VA: 0x3100D58
	public void .ctor() { }

	// RVA: 0x3100E78 Offset: 0x3100E78 VA: 0x3100E78
	internal void <CreateGoPosEvent>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_1 // TypeDefIndex: 20533
{

	// Fields
	public uint goPos; // 0x10
	public UIActivityInteractionContentController.<>c__DisplayClass13_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x3100D60 Offset: 0x3100D60 VA: 0x3100D60
	public void .ctor() { }

	// RVA: 0x31011A0 Offset: 0x31011A0 VA: 0x31011A0
	internal void <CreateGoPosEvent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 20534
{

	// Fields
	public ActivityGroupDesc groupDesc; // 0x10

	// Methods

	// RVA: 0x31005C8 Offset: 0x31005C8 VA: 0x31005C8
	public void .ctor() { }

	// RVA: 0x3101304 Offset: 0x3101304 VA: 0x3101304
	internal bool <SetData>b__1(AdvertDesc e) { }
}
