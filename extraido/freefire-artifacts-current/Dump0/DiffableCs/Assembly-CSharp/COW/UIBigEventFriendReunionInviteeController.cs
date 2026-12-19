// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventFriendReunionInviteeController : UIBaseController // TypeDefIndex: 14763
{

	// Fields
	private UIBigEventFriendReunionInviteeView m_View; // 0xB0
	private ActivityGroupDesc m_Data; // 0xB8
	private UIWidget m_ButtonWidget; // 0xC0
	private ulong m_RequestAccountId; // 0xC8

	// Methods

	// RVA: 0x170F0D8 Offset: 0x170F0D8 VA: 0x170F0D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x170F17C Offset: 0x170F17C VA: 0x170F17C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x170F790 Offset: 0x170F790 VA: 0x170F790 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x170E8F8 Offset: 0x170E8F8 VA: 0x170E8F8
	public void SetData(ActivityGroupDesc activityGroupDesc, string inviterUID, bool gained = false) { }

	// RVA: 0x170F948 Offset: 0x170F948 VA: 0x170F948
	private void OnInvitationInputGetFocus() { }

	// RVA: 0x170F8A8 Offset: 0x170F8A8 VA: 0x170F8A8
	private void OnInvitationInputLostFocus() { }

	// RVA: 0x170F628 Offset: 0x170F628 VA: 0x170F628
	private void OnInvitationInputChanged() { }

	// RVA: 0x170F9C0 Offset: 0x170F9C0 VA: 0x170F9C0
	private void OnClaimButtonClick() { }

	// RVA: 0x170FFB8 Offset: 0x170FFB8 VA: 0x170FFB8
	private void OnRequestAccountInfoFinish(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x1710354 Offset: 0x1710354 VA: 0x1710354
	private void OnRewriteID() { }

	// RVA: 0x1710418 Offset: 0x1710418 VA: 0x1710418
	public void .ctor() { }

	// RVA: 0x17104A0 Offset: 0x17104A0 VA: 0x17104A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x17104A8 Offset: 0x17104A8 VA: 0x17104A8
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 14761
{

	// Fields
	public ulong inviter; // 0x10

	// Methods

	// RVA: 0x17106BC Offset: 0x17106BC VA: 0x17106BC
	public void .ctor() { }

	// RVA: 0x17106C4 Offset: 0x17106C4 VA: 0x17106C4
	internal bool <OnClaimButtonClick>b__0(FriendAccountInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 14762
{

	// Fields
	public UIBigEventFriendReunionInviteeController <>4__this; // 0x10
	public UIModelActivity modelActivity; // 0x18

	// Methods

	// RVA: 0x17106E8 Offset: 0x17106E8 VA: 0x17106E8
	public void .ctor() { }

	// RVA: 0x17106F0 Offset: 0x17106F0 VA: 0x17106F0
	internal void <OnRequestAccountInfoFinish>b__0() { }
}
