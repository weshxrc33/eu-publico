// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSA_GPOnBoardFlagInfoController : UIBaseController // TypeDefIndex: 13659
{

	// Fields
	private UIHudSA_GPOnBoardFlagInfoView m_View; // 0xB0
	private readonly HashSet<uint> m_DisplayedPlayerIDs; // 0xB8
	private GameObject m_ActiveRoot; // 0xC0

	// Methods

	// RVA: 0x64DCA80 Offset: 0x64DCA80 VA: 0x64DCA80
	public static ResourceID GetResourceID() { }

	// RVA: 0x64DCB24 Offset: 0x64DCB24 VA: 0x64DCB24 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x64DCE6C Offset: 0x64DCE6C VA: 0x64DCE6C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x64DD1E8 Offset: 0x64DD1E8 VA: 0x64DD1E8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x64DD420 Offset: 0x64DD420 VA: 0x64DD420
	private void OnAllFlagInfoCome() { }

	// RVA: 0x64DD4D4 Offset: 0x64DD4D4 VA: 0x64DD4D4
	private void OnSingleFlagInfoCome(bool islocalFlag) { }

	// RVA: 0x64DD5A8 Offset: 0x64DD5A8 VA: 0x64DD5A8
	private void OnAddLocalTeammate() { }

	// RVA: 0x64DCED0 Offset: 0x64DCED0 VA: 0x64DCED0
	private void UpdateLocalFlagView() { }

	// RVA: 0x64DD714 Offset: 0x64DD714 VA: 0x64DD714
	private BABNCKALBOP.KNAJHAGABLP GetLocalFlagInfo() { }

	// RVA: 0x64DD818 Offset: 0x64DD818 VA: 0x64DD818
	private GameObject GetActiveRoot() { }

	// RVA: 0x64DDA40 Offset: 0x64DDA40 VA: 0x64DDA40
	private UIHudSA_GPOnBoardFlagInfoController.PlayerFlagSlot[] GetActiveSlots() { }

	// RVA: 0x64DD914 Offset: 0x64DD914 VA: 0x64DD914
	private void SetActiveRoot(GameObject activeRoot) { }

	// RVA: 0x64DD28C Offset: 0x64DD28C VA: 0x64DD28C
	private void HideAllSlots() { }

	// RVA: 0x64DE0F4 Offset: 0x64DE0F4 VA: 0x64DE0F4
	private void HideSlot(UIHudSA_GPOnBoardFlagInfoController.PlayerFlagSlot slot) { }

	// RVA: 0x64DCDB8 Offset: 0x64DCDB8 VA: 0x64DCDB8
	private void HideBooyahInfo() { }

	// RVA: 0x64DDD18 Offset: 0x64DDD18 VA: 0x64DDD18
	private void UpdateSlot(UIHudSA_GPOnBoardFlagInfoController.PlayerFlagSlot slot, BABNCKALBOP.BDGHKGCJLCB playerInfo, uint winStreak) { }

	// RVA: 0x64DE230 Offset: 0x64DE230 VA: 0x64DE230
	private bool SetPlayerSprite(UISprite sprite, uint playerID) { }

	// RVA: 0x64DE538 Offset: 0x64DE538 VA: 0x64DE538
	public void .ctor() { }

	// RVA: 0x64DE5F0 Offset: 0x64DE5F0 VA: 0x64DE5F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x64DE5F8 Offset: 0x64DE5F8 VA: 0x64DE5F8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x64DE600 Offset: 0x64DE600 VA: 0x64DE600
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct PlayerFlagSlot // TypeDefIndex: 13657
{

	// Fields
	public UISprite Sprite; // 0x0
	public UINetworkTexture Cdn; // 0x8

	// Methods

	// RVA: 0x65D5E6C Offset: 0x65D5E6C VA: 0x65D5E6C
	public void .ctor(UISprite sprite, UINetworkTexture cdn) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 13658
{

	// Fields
	public UIHudSA_GPOnBoardFlagInfoController.PlayerFlagSlot slot; // 0x10

	// Methods

	// RVA: 0x65D5ED4 Offset: 0x65D5ED4 VA: 0x65D5ED4
	public void .ctor() { }

	// RVA: 0x65D5EDC Offset: 0x65D5EDC VA: 0x65D5EDC
	internal void <UpdateSlot>b__0() { }
}
