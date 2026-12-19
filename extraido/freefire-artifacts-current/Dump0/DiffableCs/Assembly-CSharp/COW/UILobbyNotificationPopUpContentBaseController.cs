// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UILobbyNotificationPopUpContentBaseController : UIBaseController // TypeDefIndex: 22558
{

	// Fields
	private bool m_HasClickedInteractionBtn; // 0xAA
	[CompilerGenerated]
	private bool <Active>k__BackingField; // 0xAB
	[CompilerGenerated]
	private bool <DataReady>k__BackingField; // 0xAC
	[CompilerGenerated]
	private UIButton <InteractionButton>k__BackingField; // 0xB0

	// Properties
	protected bool Active { get; set; }
	public bool DataReady { get; set; }
	protected UIButton InteractionButton { get; set; }
	protected abstract ENotificationPopUpType NotificationType { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3B5FD64 Offset: 0x3B5FD64 VA: 0x3B5FD64
	protected bool get_Active() { }

	[CompilerGenerated]
	// RVA: 0x3B5FD6C Offset: 0x3B5FD6C VA: 0x3B5FD6C
	private void set_Active(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B5FD74 Offset: 0x3B5FD74 VA: 0x3B5FD74
	public bool get_DataReady() { }

	[CompilerGenerated]
	// RVA: 0x3B5FD7C Offset: 0x3B5FD7C VA: 0x3B5FD7C
	protected void set_DataReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x3B5FD84 Offset: 0x3B5FD84 VA: 0x3B5FD84
	protected UIButton get_InteractionButton() { }

	[CompilerGenerated]
	// RVA: 0x3B5FD8C Offset: 0x3B5FD8C VA: 0x3B5FD8C
	private void set_InteractionButton(UIButton value) { }

	//  Slot: 56
	protected abstract ENotificationPopUpType get_NotificationType();

	// RVA: 0x3B5FD94 Offset: 0x3B5FD94 VA: 0x3B5FD94
	public void Reset() { }

	// RVA: 0x3B5FE04 Offset: 0x3B5FE04 VA: 0x3B5FE04
	public void SetViewData(object data) { }

	//  Slot: 57
	protected abstract void OnReset();

	//  Slot: 58
	protected abstract void OnSetViewData(object data);

	// RVA: 0x3B5FE84 Offset: 0x3B5FE84 VA: 0x3B5FE84 Slot: 59
	public virtual void OnInAnimFinished() { }

	// RVA: 0x3B58870 Offset: 0x3B58870 VA: 0x3B58870 Slot: 60
	public virtual void OnOutAnimFinished() { }

	// RVA: 0x3B5FED8 Offset: 0x3B5FED8 VA: 0x3B5FED8 Slot: 26
	protected override void OnUIInit() { }

	//  Slot: 61
	protected abstract void InitView();

	//  Slot: 62
	protected abstract UIButton InitInteractionButton();

	// RVA: 0x3B56980 Offset: 0x3B56980 VA: 0x3B56980 Slot: 63
	protected virtual void OnInteractionBtnClick() { }

	// RVA: 0x3B586C8 Offset: 0x3B586C8 VA: 0x3B586C8 Slot: 64
	public virtual void OnCloseClick() { }

	// RVA: 0x3B587A0 Offset: 0x3B587A0 VA: 0x3B587A0 Slot: 65
	public virtual void OnIgnoreNotification() { }

	// RVA: 0x3B5B394 Offset: 0x3B5B394 VA: 0x3B5B394
	protected void .ctor() { }

	// RVA: 0x3B601A0 Offset: 0x3B601A0 VA: 0x3B601A0
	public void <>iFixBaseProxy_OnUIInit() { }
}
