// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class EnemyHPHudManager // TypeDefIndex: 27597
{

	// Fields
	private readonly UIInGameScene m_scene; // 0x10
	private readonly Dictionary<HMGPJFPFGNN, UIHudAIHPController> m_controllers; // 0x18
	private readonly LinkedList<HMGPJFPFGNN> m_showOrder; // 0x20

	// Methods

	// RVA: 0x4E6EE4C Offset: 0x4E6EE4C VA: 0x4E6EE4C
	public void .ctor(UIInGameScene scene) { }

	// RVA: 0x4E6F280 Offset: 0x4E6F280 VA: 0x4E6F280
	public void Dispose() { }

	// RVA: 0x4E6F8E4 Offset: 0x4E6F8E4 VA: 0x4E6F8E4
	private void OnLocalPlayerHit(GEvent data) { }

	// RVA: 0x4E703B4 Offset: 0x4E703B4 VA: 0x4E703B4
	private void OnEnemyHPChanged(GEvent data) { }

	// RVA: 0x4E706F4 Offset: 0x4E706F4 VA: 0x4E706F4
	private void OnPlayerKnockDown(PlayerKnockdownContext ctx) { }

	// RVA: 0x4E6FD84 Offset: 0x4E6FD84 VA: 0x4E6FD84
	internal static bool CanShowAdminAbuseTarget(Player player) { }

	// RVA: 0x4E70818 Offset: 0x4E70818 VA: 0x4E70818
	private void OnEnemyMaxHPChanged(LocalPlayerMaxhpChangedContext ctx) { }

	// RVA: 0x4E709A0 Offset: 0x4E709A0 VA: 0x4E709A0
	internal void RecycleInvalidTarget(HMGPJFPFGNN target, UIHudAIHPController controller) { }

	// RVA: 0x4E70AE8 Offset: 0x4E70AE8 VA: 0x4E70AE8
	private void OnRemovePlayer(uint data) { }

	// RVA: 0x4E70BC0 Offset: 0x4E70BC0 VA: 0x4E70BC0
	private void OnMatchEnd() { }

	// RVA: 0x4E700D8 Offset: 0x4E700D8 VA: 0x4E700D8
	private UIHudAIHPController Acquire(HMGPJFPFGNN playerID) { }

	// RVA: 0x4E6FF0C Offset: 0x4E6FF0C VA: 0x4E6FF0C
	private void Recycle(HMGPJFPFGNN playerID) { }

	// RVA: 0x4E6F670 Offset: 0x4E6F670 VA: 0x4E6F670
	private void Clear() { }
}
