// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyNotificationPopUpManager : SingletonModule<UILobbyNotificationPopUpManager> // TypeDefIndex: 22564
{

	// Fields
	private List<UILobbyNotificationPopUpController> m_FreeList; // 0x18
	private List<UILobbyNotificationPopUpController> m_ActiveList; // 0x20
	[CompilerGenerated]
	private UILobbyNotificationPopUpController <ActiveCtrl>k__BackingField; // 0x28

	// Properties
	public UILobbyNotificationPopUpController ActiveCtrl { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3B62F78 Offset: 0x3B62F78 VA: 0x3B62F78
	public UILobbyNotificationPopUpController get_ActiveCtrl() { }

	[CompilerGenerated]
	// RVA: 0x3B62F80 Offset: 0x3B62F80 VA: 0x3B62F80
	private void set_ActiveCtrl(UILobbyNotificationPopUpController value) { }

	// RVA: 0x3B62F88 Offset: 0x3B62F88 VA: 0x3B62F88 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x3B63070 Offset: 0x3B63070 VA: 0x3B63070 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x3B63150 Offset: 0x3B63150 VA: 0x3B63150
	public UILobbyNotificationPopUpController ReleasePopUp() { }

	[IDTag(1)]
	// RVA: 0x3B622A8 Offset: 0x3B622A8 VA: 0x3B622A8
	public void CollectPopUp() { }

	[IDTag(0)]
	// RVA: 0x3B625D0 Offset: 0x3B625D0 VA: 0x3B625D0
	public void CollectPopUp(UILobbyNotificationPopUpController ctrl) { }

	// RVA: 0x3B63428 Offset: 0x3B63428 VA: 0x3B63428
	private int GetNextPanelBaseDepth() { }

	// RVA: 0x3B63560 Offset: 0x3B63560 VA: 0x3B63560
	public UILobbyNotificationPopUpController GetLastActiveCtrl() { }

	// RVA: 0x3B635C0 Offset: 0x3B635C0 VA: 0x3B635C0
	public void .ctor() { }
}
