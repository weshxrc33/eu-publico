// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDReadyVote : UIBaseController // TypeDefIndex: 24025
{

	// Fields
	private UIHUDReadyVoteView m_View; // 0xB0
	private bool m_IsCurValid; // 0xB8
	private bool m_IsBodyVote; // 0xB9
	private int m_VoteBodyID; // 0xBC

	// Properties
	public int VoteBodyID { get; }

	// Methods

	// RVA: 0x423A594 Offset: 0x423A594 VA: 0x423A594
	public int get_VoteBodyID() { }

	// RVA: 0x423A5F4 Offset: 0x423A5F4 VA: 0x423A5F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x423A6A0 Offset: 0x423A6A0 VA: 0x423A6A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x423A8D4 Offset: 0x423A8D4 VA: 0x423A8D4
	public void SetVoteInfo(bool isBodyVote, int bodyID = -1) { }

	// RVA: 0x423A95C Offset: 0x423A95C VA: 0x423A95C
	public void ClearVoteInfo() { }

	// RVA: 0x423A9C4 Offset: 0x423A9C4 VA: 0x423A9C4
	private void ToVote() { }

	// RVA: 0x423AAC0 Offset: 0x423AAC0 VA: 0x423AAC0
	public void SetEnable(bool value) { }

	// RVA: 0x423AB58 Offset: 0x423AB58 VA: 0x423AB58
	public void .ctor() { }

	// RVA: 0x423ABE0 Offset: 0x423ABE0 VA: 0x423ABE0
	public void <>iFixBaseProxy_OnUIInit() { }
}
