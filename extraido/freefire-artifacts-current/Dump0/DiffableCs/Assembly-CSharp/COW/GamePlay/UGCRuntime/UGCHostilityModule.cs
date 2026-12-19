// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCHostilityModule : IUGCModule // TypeDefIndex: 38214
{

	// Fields
	private UGCRuntime ugcRuntime; // 0x10
	private Dictionary<string, Dictionary<string, bool>> m_Entity2AttackableEntity; // 0x18
	private Dictionary<string, Dictionary<string, bool>> m_Faction2AttackableFaction; // 0x20
	private Dictionary<string, Dictionary<string, bool>> m_Team2AttackableTeam; // 0x28
	private static float cacheGameTime; // 0x0

	// Methods

	// RVA: 0x6ED2B40 Offset: 0x6ED2B40 VA: 0x6ED2B40
	public UGCHostilityModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6ED2BB8 Offset: 0x6ED2BB8 VA: 0x6ED2BB8
	private bool internalCalcHostile(Player attacker, Player attackee, out bool hostile) { }

	// RVA: 0x6ED3300 Offset: 0x6ED3300 VA: 0x6ED3300
	internal bool CalcFightingEntityHostile(Player attacker, FDAJGPHKDCE attackee, out bool hostile) { }

	// RVA: 0x6ED34E4 Offset: 0x6ED34E4 VA: 0x6ED34E4
	internal bool internalCalcFightingEntityHostile(Player attacker, FDAJGPHKDCE attackee, out bool hostile) { }

	// RVA: 0x6ED3EE8 Offset: 0x6ED3EE8 VA: 0x6ED3EE8
	internal bool CalcHostile(Player attacker, Player attackee, out bool hostile) { }

	// RVA: 0x6ED39A8 Offset: 0x6ED39A8 VA: 0x6ED39A8
	internal string GetEntityFaction(FDAJGPHKDCE entity) { }

	// RVA: 0x6ED2F40 Offset: 0x6ED2F40 VA: 0x6ED2F40
	internal string GetPlayerFaction(Player player) { }

	// RVA: 0x6ED3118 Offset: 0x6ED3118 VA: 0x6ED3118
	internal string GetPlayerTeam(Player player) { }

	// RVA: 0x6ED3B94 Offset: 0x6ED3B94 VA: 0x6ED3B94
	internal string GetEntityTeam(FDAJGPHKDCE entity) { }

	// RVA: 0x6ED2E34 Offset: 0x6ED2E34 VA: 0x6ED2E34
	internal string GetEntityID(FDAJGPHKDCE entity) { }

	// RVA: 0x6ED41C0 Offset: 0x6ED41C0 VA: 0x6ED41C0 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6ED43B0 Offset: 0x6ED43B0 VA: 0x6ED43B0 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6ED4414 Offset: 0x6ED4414 VA: 0x6ED4414 Slot: 6
	public void Destroy() { }

	// RVA: 0x6ED455C Offset: 0x6ED455C VA: 0x6ED455C
	private void OnReceiveUpdatingMsg(UgcHostilityModuleUpdateContext ctx) { }

	// RVA: 0x6ED45CC Offset: 0x6ED45CC VA: 0x6ED45CC
	private void UpdateHostility(BMLHILFMADC data) { }

	// RVA: 0x6ED46B4 Offset: 0x6ED46B4 VA: 0x6ED46B4
	private void SetHostility(List<KPPOAKFIAKH> relationShipSetPairs, Dictionary<string, Dictionary<string, bool>> target) { }

	// RVA: 0x6ED49CC Offset: 0x6ED49CC VA: 0x6ED49CC
	private void DelHostility(List<PHOPFOBMMGA> relationShipDeltPairs, Dictionary<string, Dictionary<string, bool>> target) { }

	// RVA: 0x6ED4C10 Offset: 0x6ED4C10 VA: 0x6ED4C10
	public List<object> GetActualFriendlyTeams(string teamEntityID) { }

	// RVA: 0x6ED4D78 Offset: 0x6ED4D78 VA: 0x6ED4D78
	public List<object> GetActualHostileTeams(string teamEntityID) { }

	// RVA: 0x6ED51D8 Offset: 0x6ED51D8 VA: 0x6ED51D8
	public void .ctor() { }
}
