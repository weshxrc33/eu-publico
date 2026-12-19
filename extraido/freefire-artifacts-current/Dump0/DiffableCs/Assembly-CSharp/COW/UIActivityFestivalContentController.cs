// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityFestivalContentController : UIActivityContentController // TypeDefIndex: 15337
{

	// Fields
	private UIActivityFestivalContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private uint m_SelectAwardActivityId; // 0xC0
	private UIActivityFestivalContentController.OperateStatus m_OperateStatus; // 0xC4
	private List<ClientActivityDesc> m_ActivityDescs; // 0xC8

	// Methods

	// RVA: 0x1945AA8 Offset: 0x1945AA8 VA: 0x1945AA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1945B4C Offset: 0x1945B4C VA: 0x1945B4C
	public static ResourceID GetVFXResourceID() { }

	// RVA: 0x1945BF8 Offset: 0x1945BF8 VA: 0x1945BF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1945E70 Offset: 0x1945E70 VA: 0x1945E70 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x19461EC Offset: 0x19461EC VA: 0x19461EC
	private void CreateActivityList() { }

	// RVA: 0x1946EE4 Offset: 0x1946EE4 VA: 0x1946EE4
	private void CreateAwardList(ClientActivityDesc activity, UIScrollView AwardScrollView, UIGrid AwardGrid, UIToggleButton selectButton) { }

	// RVA: 0x1946780 Offset: 0x1946780 VA: 0x1946780
	private void SetOperationTips() { }

	// RVA: 0x19468C4 Offset: 0x19468C4 VA: 0x19468C4
	private void SetOperateButtonUI() { }

	// RVA: 0x1947574 Offset: 0x1947574 VA: 0x1947574
	private bool HasReceived() { }

	// RVA: 0x1947740 Offset: 0x1947740 VA: 0x1947740
	private void OnOperate() { }

	// RVA: 0x1947CCC Offset: 0x1947CCC VA: 0x1947CCC Slot: 65
	public override void Reload() { }

	// RVA: 0x1947D30 Offset: 0x1947D30 VA: 0x1947D30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1947DBC Offset: 0x1947DBC VA: 0x1947DBC
	private bool <OnOperate>b__15_0(ClientActivityDesc e) { }

	[CompilerGenerated]
	// RVA: 0x1947DE0 Offset: 0x1947DE0 VA: 0x1947DE0
	private void <OnOperate>b__15_2() { }

	[CompilerGenerated]
	// RVA: 0x1947ED8 Offset: 0x1947ED8 VA: 0x1947ED8
	private bool <OnOperate>b__15_3(ClientActivityDesc e) { }

	// RVA: 0x1947EFC Offset: 0x1947EFC VA: 0x1947EFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1947F04 Offset: 0x1947F04 VA: 0x1947F04
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1947F0C Offset: 0x1947F0C VA: 0x1947F0C
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 15334
{

	// Fields
	public int value__; // 0x0
	public const UIActivityFestivalContentController.OperateStatus None = 0;
	public const UIActivityFestivalContentController.OperateStatus GoTo = 1;
	public const UIActivityFestivalContentController.OperateStatus UnFinished = 2;
	public const UIActivityFestivalContentController.OperateStatus Available = 3;
	public const UIActivityFestivalContentController.OperateStatus Received = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15335
{

	// Fields
	public static readonly UIActivityFestivalContentController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__15_1; // 0x8

	// Methods

	// RVA: 0x1947F14 Offset: 0x1947F14 VA: 0x1947F14
	private static void .cctor() { }

	// RVA: 0x1947F78 Offset: 0x1947F78 VA: 0x1947F78
	public void .ctor() { }

	// RVA: 0x1947F80 Offset: 0x1947F80 VA: 0x1947F80
	internal BaseItemInfo <OnOperate>b__15_1(AwardDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 15336
{

	// Fields
	public UIActivityFestivalContentController <>4__this; // 0x10
	public ClientActivityDesc activity; // 0x18
	public EventDelegate.Callback <>9__0; // 0x20

	// Methods

	// RVA: 0x194756C Offset: 0x194756C VA: 0x194756C
	public void .ctor() { }

	// RVA: 0x1948008 Offset: 0x1948008 VA: 0x1948008
	internal void <CreateAwardList>b__0() { }
}
