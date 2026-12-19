// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudActivityPopupController : UIBaseController, IScheduledNotification // TypeDefIndex: 21087
{

	// Fields
	private static ResourceID m_ResourceID; // 0x0
	private UIHudActivityPopupView m_View; // 0xB0
	private float m_delayCallTime; // 0xB8
	private int m_TopAnchorAbsolute; // 0xBC
	private int m_BottomAnchorAbsolute; // 0xC0
	private UIAtlas m_DefaultIconAtlas; // 0xC8
	private string m_DefaultIconName; // 0xD0
	private bool m_DefaultIconActive; // 0xD8
	private string m_DefaultMessage; // 0xE0
	private string m_DefaultMessageShow; // 0xE8
	private int m_DefaultPanelDepth; // 0xF0
	private int m_DefaultMessageDepth; // 0xF4
	private int m_DefaultLabelPanelDepth; // 0xF8
	private string m_BroadcastKey; // 0x100
	[CompilerGenerated]
	private ResourceID <StyleResourceID>k__BackingField; // 0x108

	// Properties
	public ResourceID StyleResourceID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x33DC424 Offset: 0x33DC424 VA: 0x33DC424
	public ResourceID get_StyleResourceID() { }

	[CompilerGenerated]
	// RVA: 0x33DC42C Offset: 0x33DC42C VA: 0x33DC42C
	private void set_StyleResourceID(ResourceID value) { }

	// RVA: 0x33DC434 Offset: 0x33DC434 VA: 0x33DC434
	public static ResourceID GetResourceID() { }

	// RVA: 0x33DC4E0 Offset: 0x33DC4E0 VA: 0x33DC4E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33DC7F8 Offset: 0x33DC7F8 VA: 0x33DC7F8 Slot: 56
	public void Play(object viewData) { }

	// RVA: 0x33DCE9C Offset: 0x33DCE9C VA: 0x33DCE9C Slot: 57
	public void Finish(bool interrupted, int durationMs) { }

	// RVA: 0x33DCA64 Offset: 0x33DCA64 VA: 0x33DCA64
	public void SetMessage(string message, ResourceID showIcon, float duration, int yOffset = 0, bool hideIconIfInvalid = false) { }

	// RVA: 0x33DCD84 Offset: 0x33DCD84 VA: 0x33DCD84
	private void CancelDelayCall() { }

	// RVA: 0x33DCFC4 Offset: 0x33DCFC4 VA: 0x33DCFC4
	private void Update() { }

	// RVA: 0x33DD0F0 Offset: 0x33DD0F0 VA: 0x33DD0F0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x33DCDE8 Offset: 0x33DCDE8 VA: 0x33DCDE8
	public void SetDepth(int depth) { }

	// RVA: 0x33DD1A4 Offset: 0x33DD1A4 VA: 0x33DD1A4
	public void .ctor() { }

	// RVA: 0x33DD22C Offset: 0x33DD22C VA: 0x33DD22C
	private static void .cctor() { }

	// RVA: 0x33DD2A8 Offset: 0x33DD2A8 VA: 0x33DD2A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33DD2B0 Offset: 0x33DD2B0 VA: 0x33DD2B0
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InstantiationContext : IDisposable // TypeDefIndex: 21086
{

	// Fields
	private readonly ResourceID m_PreviousResourceID; // 0x10

	// Methods

	// RVA: 0x33DC39C Offset: 0x33DC39C VA: 0x33DC39C
	public void .ctor(ResourceID resID) { }

	// RVA: 0x33DD2B8 Offset: 0x33DD2B8 VA: 0x33DD2B8 Slot: 4
	public void Dispose() { }
}
