// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UICupMatchReviewRewardListController : UIBaseController // TypeDefIndex: 16362
{

	// Fields
	private UICupMatchReviewRewardListView m_View; // 0xB0
	private UIModelCupMatch m_ModelCupMatch; // 0xB8
	private int m_CupMatchKey; // 0xC0
	private bool m_IsTicket; // 0xC4
	private bool m_IsLeft; // 0xC5

	// Methods

	// RVA: 0x1D5CA7C Offset: 0x1D5CA7C VA: 0x1D5CA7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D5CB20 Offset: 0x1D5CB20 VA: 0x1D5CB20 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D5CDB0 Offset: 0x1D5CDB0 VA: 0x1D5CDB0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D5CEC8 Offset: 0x1D5CEC8 VA: 0x1D5CEC8
	public void SetData(int cupMatchKey, bool isLeft, bool isTicket) { }

	// RVA: 0x1D5CF50 Offset: 0x1D5CF50 VA: 0x1D5CF50
	private void RefreshReward() { }

	// RVA: 0x1D5D598 Offset: 0x1D5D598 VA: 0x1D5D598
	private void RefreshCupMatchReward() { }

	// RVA: 0x1D5D7E0 Offset: 0x1D5D7E0 VA: 0x1D5D7E0
	private void OnTicketStateChange(bool ticketState) { }

	// RVA: 0x1D5D8E0 Offset: 0x1D5D8E0 VA: 0x1D5D8E0
	public void .ctor() { }

	// RVA: 0x1D5D968 Offset: 0x1D5D968 VA: 0x1D5D968
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D5D970 Offset: 0x1D5D970 VA: 0x1D5D970
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16361
{

	// Fields
	public static readonly UICupMatchReviewRewardListController.<>c <>9; // 0x0
	public static Comparison<CupChestDesc> <>9__9_0; // 0x8

	// Methods

	// RVA: 0x1D5D978 Offset: 0x1D5D978 VA: 0x1D5D978
	private static void .cctor() { }

	// RVA: 0x1D5D9DC Offset: 0x1D5D9DC VA: 0x1D5D9DC
	public void .ctor() { }

	// RVA: 0x1D5D9E4 Offset: 0x1D5D9E4 VA: 0x1D5D9E4
	internal int <RefreshReward>b__9_0(CupChestDesc a, CupChestDesc b) { }
}
