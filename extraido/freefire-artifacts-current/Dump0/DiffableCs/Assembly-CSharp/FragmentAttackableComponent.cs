// Dll : Assembly-CSharp.dll
// Namespace: 
internal class FragmentAttackableComponent : AttackableEntity // TypeDefIndex: 114
{

	// Fields
	private uint m_FragmentUID; // 0x88
	private byte m_BindTeamID; // 0x8C

	// Methods

	// RVA: 0x154E1C4 Offset: 0x154E1C4 VA: 0x154E1C4 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x154E1CC Offset: 0x154E1CC VA: 0x154E1CC
	internal void Init(uint fragmentUID, byte bindTeamID) { }

	// RVA: 0x154E2E8 Offset: 0x154E2E8 VA: 0x154E2E8
	public void Clear() { }

	// RVA: 0x154E2F4 Offset: 0x154E2F4 VA: 0x154E2F4
	public byte GetBindTeamID() { }

	// RVA: 0x154E2FC Offset: 0x154E2FC VA: 0x154E2FC Slot: 68
	public override void TakeDamage(AIKKFGIADLN damageInfo, EMCCNFPLHJJ damagerWeaponDynamicInfo, List<float> checkParams, uint vehicleDataID = 0) { }

	// RVA: 0x154E5B8 Offset: 0x154E5B8 VA: 0x154E5B8
	public void .ctor() { }
}
