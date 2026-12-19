// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLeaderboardController : UIBaseController // TypeDefIndex: 16297
{

	// Fields
	private UIHudLeaderboardView m_View; // 0xB0
	private Dictionary<HMGPJFPFGNN, LeaderboardData> m_ItemsBe4LocalPlayer; // 0xB8
	private Dictionary<HMGPJFPFGNN, UIHudLeaderboardItemController> m_ItemControllers; // 0xC0
	private bool m_LocalPlayerAdded; // 0xC8
	private int m_LocalPlayerTeamId; // 0xCC
	private bool m_IsSPFactionUpdated; // 0xD0
	private ulong m_StartShowTime; // 0xD8

	// Methods

	// RVA: 0x1D0D3C8 Offset: 0x1D0D3C8 VA: 0x1D0D3C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D0D46C Offset: 0x1D0D46C VA: 0x1D0D46C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D0DAA0 Offset: 0x1D0DAA0 VA: 0x1D0DAA0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D0DF1C Offset: 0x1D0DF1C VA: 0x1D0DF1C
	private void OnBtnCloseClick() { }

	// RVA: 0x1D0DF88 Offset: 0x1D0DF88 VA: 0x1D0DF88
	private void OnAddPlayer(GEvent param) { }

	// RVA: 0x1D0E908 Offset: 0x1D0E908 VA: 0x1D0E908
	private bool IsTeamOnLeft(HMGPJFPFGNN pId) { }

	// RVA: 0x1D0E5E4 Offset: 0x1D0E5E4 VA: 0x1D0E5E4
	private void AddItemController(HMGPJFPFGNN pId, LeaderboardData dataInfo) { }

	// RVA: 0x1D0F18C Offset: 0x1D0F18C VA: 0x1D0F18C
	private void Sort(HMGPJFPFGNN pId) { }

	// RVA: 0x1D0F348 Offset: 0x1D0F348 VA: 0x1D0F348
	private void OnKillCountChanged(uint playerID, int value) { }

	// RVA: 0x1D0F55C Offset: 0x1D0F55C VA: 0x1D0F55C
	private void OnDeadCountChanged(uint playerID, int value) { }

	// RVA: 0x1D0F770 Offset: 0x1D0F770 VA: 0x1D0F770
	private void OnAssistCountChanged(uint playerID, int value) { }

	// RVA: 0x1D0F984 Offset: 0x1D0F984 VA: 0x1D0F984
	private void OnTotalDamageChanged(uint playerID, int value) { }

	// RVA: 0x1D0FB98 Offset: 0x1D0FB98 VA: 0x1D0FB98
	private void OnCSNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x1D0FC88 Offset: 0x1D0FC88 VA: 0x1D0FC88
	private void OnFactionIDChanged(int localPlayerFactionID) { }

	[IDTag(1)]
	// RVA: 0x1D0ECC4 Offset: 0x1D0ECC4 VA: 0x1D0ECC4
	private void UpdateFactionInfo() { }

	[IDTag(0)]
	// RVA: 0x1D0EA8C Offset: 0x1D0EA8C VA: 0x1D0EA8C
	private void UpdateFactionInfo(int localFactionID) { }

	// RVA: 0x1D0FCEC Offset: 0x1D0FCEC VA: 0x1D0FCEC
	private void OnToggleRoundInfo() { }

	// RVA: 0x1D0FDA0 Offset: 0x1D0FDA0 VA: 0x1D0FDA0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1D0FF30 Offset: 0x1D0FF30 VA: 0x1D0FF30
	public void .ctor() { }

	// RVA: 0x1D1003C Offset: 0x1D1003C VA: 0x1D1003C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D10044 Offset: 0x1D10044 VA: 0x1D10044
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1D1004C Offset: 0x1D1004C VA: 0x1D1004C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16296
{

	// Fields
	public static readonly UIHudLeaderboardController.<>c <>9; // 0x0
	public static Comparison<Transform> <>9__13_0; // 0x8

	// Methods

	// RVA: 0x1D10054 Offset: 0x1D10054 VA: 0x1D10054
	private static void .cctor() { }

	// RVA: 0x1D100B8 Offset: 0x1D100B8 VA: 0x1D100B8
	public void .ctor() { }

	// RVA: 0x1D100C0 Offset: 0x1D100C0 VA: 0x1D100C0
	internal int <Sort>b__13_0(Transform item2, Transform item1) { }
}
