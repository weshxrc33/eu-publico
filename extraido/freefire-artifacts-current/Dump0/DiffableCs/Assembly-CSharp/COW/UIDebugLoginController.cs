// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIDebugLoginController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20346
{

	// Fields
	private UIAccountIDNickNameLoginWindowView m_View; // 0xF0
	private const uint BTN_DEFUALT_COLOR = 285210842;
	private const uint BTN_GREY_COLOR = 285186714;
	private const uint OUTLINE_BLUE = 192872447;
	private const uint LABEL_GEM_COLOR = 188765951;
	private POAALEBDLMC m_UserData; // 0xF8
	private RenameCostData m_CostData; // 0x100
	private bool m_HasRequestedLogin; // 0x108

	// Methods

	// RVA: 0x3044714 Offset: 0x3044714 VA: 0x3044714
	public static ResourceID GetResourceID() { }

	// RVA: 0x30447C0 Offset: 0x30447C0 VA: 0x30447C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3044B50 Offset: 0x3044B50 VA: 0x3044B50
	private void RefreshViewData() { }

	// RVA: 0x30451F4 Offset: 0x30451F4 VA: 0x30451F4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3044C88 Offset: 0x3044C88 VA: 0x3044C88
	private void InitServerView() { }

	// RVA: 0x3045050 Offset: 0x3045050 VA: 0x3045050
	private void OnInputChange() { }

	// RVA: 0x30452C0 Offset: 0x30452C0 VA: 0x30452C0
	public void OnConfirmClick() { }

	// RVA: 0x304531C Offset: 0x304531C VA: 0x304531C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x30453F0 Offset: 0x30453F0 VA: 0x30453F0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x304547C Offset: 0x304547C VA: 0x304547C
	public void .ctor() { }

	// RVA: 0x3045484 Offset: 0x3045484 VA: 0x3045484
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x304548C Offset: 0x304548C VA: 0x304548C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 20345
{

	// Fields
	public List<ServerSettingsData> serverSettings; // 0x10

	// Methods

	// RVA: 0x30452B8 Offset: 0x30452B8 VA: 0x30452B8
	public void .ctor() { }

	// RVA: 0x3045494 Offset: 0x3045494 VA: 0x3045494
	internal void <InitServerView>b__0(string server) { }
}
