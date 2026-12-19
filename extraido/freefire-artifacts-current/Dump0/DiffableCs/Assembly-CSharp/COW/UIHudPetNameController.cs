// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPetNameController : UIHudEntityPosControllerBase // TypeDefIndex: 21763
{

	// Fields
	private UIHudPetNameView m_View; // 0x140
	private HMGPJFPFGNN m_PlayerID; // 0x148
	private bool m_ShowForRole; // 0x160
	private bool m_PetShowing; // 0x161

	// Methods

	// RVA: 0x3787014 Offset: 0x3787014 VA: 0x3787014
	public static ResourceID GetResourceID() { }

	// RVA: 0x37870C0 Offset: 0x37870C0 VA: 0x37870C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x378727C Offset: 0x378727C VA: 0x378727C Slot: 57
	protected override void OnRegisterEvents() { }

	// RVA: 0x37875B4 Offset: 0x37875B4 VA: 0x37875B4 Slot: 58
	protected override void OnUnRegisterEvents() { }

	// RVA: 0x37878EC Offset: 0x37878EC VA: 0x37878EC Slot: 59
	public override void BindTarget(Entity e) { }

	// RVA: 0x3787B9C Offset: 0x3787B9C VA: 0x3787B9C Slot: 63
	protected override Vector3 GetRefPos(Entity e) { }

	// RVA: 0x3787CF0 Offset: 0x3787CF0 VA: 0x3787CF0 Slot: 56
	protected override void UpdateTargetPlayer() { }

	// RVA: 0x3787D5C Offset: 0x3787D5C VA: 0x3787D5C
	private void UpdateHideForRole() { }

	[IDTag(0)]
	// RVA: 0x3787F6C Offset: 0x3787F6C VA: 0x3787F6C
	private void OnObserverChange() { }

	[IDTag(1)]
	// RVA: 0x378803C Offset: 0x378803C VA: 0x378803C
	private void OnObserverChange(ObserverSwitchContext ctx) { }

	[IDTag(2)]
	// RVA: 0x37880A4 Offset: 0x37880A4 VA: 0x37880A4
	private void OnObserverChange(UiSpectatorSelfAndTeammateInfoToggleContext ctx) { }

	// RVA: 0x378810C Offset: 0x378810C VA: 0x378810C
	private void OnPetDelete(NetworkPet ctx) { }

	// RVA: 0x3788208 Offset: 0x3788208 VA: 0x3788208
	private void OnPetShowHide(UiHudPetVisibleChangeContext ctx) { }

	// RVA: 0x3787B10 Offset: 0x3787B10 VA: 0x3787B10
	private void UpdateShowHide() { }

	// RVA: 0x3788374 Offset: 0x3788374 VA: 0x3788374
	public void .ctor() { }

	// RVA: 0x378837C Offset: 0x378837C VA: 0x378837C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3788384 Offset: 0x3788384 VA: 0x3788384
	public void <>iFixBaseProxy_OnRegisterEvents() { }

	// RVA: 0x378838C Offset: 0x378838C VA: 0x378838C
	public void <>iFixBaseProxy_OnUnRegisterEvents() { }

	// RVA: 0x3788394 Offset: 0x3788394 VA: 0x3788394
	public void <>iFixBaseProxy_BindTarget(Entity P0) { }

	// RVA: 0x378839C Offset: 0x378839C VA: 0x378839C
	public Vector3 <>iFixBaseProxy_GetRefPos(Entity P0) { }

	// RVA: 0x37883A4 Offset: 0x37883A4 VA: 0x37883A4
	public void <>iFixBaseProxy_UpdateTargetPlayer() { }
}
