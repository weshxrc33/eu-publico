// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPrimeShareClothesBubbleController : UIBaseController // TypeDefIndex: 23056
{

	// Fields
	private EPrimeShareClothesBubbleState m_State; // 0xAA
	private UIPrimeShareClothesBubbleView m_View; // 0xB0
	private GEventSetShareNtf m_NtfData; // 0xB8
	private GroupMemberInfo m_RequesterMemberInfo; // 0xC0
	private UIModelPrime m_ModelPrime; // 0xC8

	// Methods

	// RVA: 0x3D98FA0 Offset: 0x3D98FA0 VA: 0x3D98FA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D9904C Offset: 0x3D9904C VA: 0x3D9904C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D993FC Offset: 0x3D993FC VA: 0x3D993FC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D992A4 Offset: 0x3D992A4 VA: 0x3D992A4
	private void SetEventDelegate() { }

	// RVA: 0x3D99460 Offset: 0x3D99460 VA: 0x3D99460
	public void SetBubbleState(GroupMemberInfo requesterMemberInfo, GEventSetShareNtf ntfData) { }

	// RVA: 0x3D9A534 Offset: 0x3D9A534 VA: 0x3D9A534
	public void HideWhenTimeOut() { }

	// RVA: 0x3D9A5C0 Offset: 0x3D9A5C0 VA: 0x3D9A5C0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D995BC Offset: 0x3D995BC VA: 0x3D995BC
	public void HideAndStopEmote() { }

	// RVA: 0x3D9A7CC Offset: 0x3D9A7CC VA: 0x3D9A7CC
	public uint GetSetShareID() { }

	// RVA: 0x3D9A62C Offset: 0x3D9A62C VA: 0x3D9A62C
	private void StopEmoteAndClear() { }

	// RVA: 0x3D9A844 Offset: 0x3D9A844 VA: 0x3D9A844
	private void CheckAndHide(uint setShareID) { }

	// RVA: 0x3D99664 Offset: 0x3D99664 VA: 0x3D99664
	private void InitView() { }

	// RVA: 0x3D99794 Offset: 0x3D99794 VA: 0x3D99794
	private void OnRequestingShare() { }

	// RVA: 0x3D99918 Offset: 0x3D99918 VA: 0x3D99918
	private void OnActivelySharing() { }

	// RVA: 0x3D99A9C Offset: 0x3D99A9C VA: 0x3D99A9C
	private void OnOfferWaitAccept(GEventSetShareNtf ntfData) { }

	// RVA: 0x3D99E70 Offset: 0x3D99E70 VA: 0x3D99E70
	private void OnApplyWaitApprove(GEventSetShareNtf ntfData) { }

	// RVA: 0x3D9A244 Offset: 0x3D9A244 VA: 0x3D9A244
	private void OnThanks(GEventSetShareNtf ntfData) { }

	// RVA: 0x3D9A8E4 Offset: 0x3D9A8E4 VA: 0x3D9A8E4
	private void OnButtonActivelySharingAcceptClick() { }

	// RVA: 0x3D9A95C Offset: 0x3D9A95C VA: 0x3D9A95C
	private void OnButtonRequestingShareAcceptClick() { }

	// RVA: 0x3D9A9D4 Offset: 0x3D9A9D4 VA: 0x3D9A9D4
	public void .ctor() { }

	// RVA: 0x3D9AA5C Offset: 0x3D9AA5C VA: 0x3D9AA5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D9AA64 Offset: 0x3D9AA64 VA: 0x3D9AA64
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3D9AA6C Offset: 0x3D9AA6C VA: 0x3D9AA6C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 23053
{

	// Fields
	public GEventSetShareNtf ntfData; // 0x10

	// Methods

	// RVA: 0x3D9A8CC Offset: 0x3D9A8CC VA: 0x3D9A8CC
	public void .ctor() { }

	// RVA: 0x3D9AA74 Offset: 0x3D9AA74 VA: 0x3D9AA74
	internal bool <OnOfferWaitAccept>b__0(GroupMemberInfo teammate) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 23054
{

	// Fields
	public GEventSetShareNtf ntfData; // 0x10

	// Methods

	// RVA: 0x3D9A8D4 Offset: 0x3D9A8D4 VA: 0x3D9A8D4
	public void .ctor() { }

	// RVA: 0x3D9AAA4 Offset: 0x3D9AAA4 VA: 0x3D9AAA4
	internal bool <OnApplyWaitApprove>b__0(GroupMemberInfo teammate) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 23055
{

	// Fields
	public GEventSetShareNtf ntfData; // 0x10

	// Methods

	// RVA: 0x3D9A8DC Offset: 0x3D9A8DC VA: 0x3D9A8DC
	public void .ctor() { }

	// RVA: 0x3D9AAD4 Offset: 0x3D9AAD4 VA: 0x3D9AAD4
	internal bool <OnThanks>b__0(GroupMemberInfo teammate) { }
}
