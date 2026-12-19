// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class LocalplayerBehitContext : IEventContext // TypeDefIndex: 12484
{

	// Fields
	public readonly HMGPJFPFGNN Damager; // 0x10
	public readonly int DamageValue; // 0x28
	public readonly int WeaponDataID; // 0x2C
	public readonly HMGPJFPFGNN BeHitPlayerID; // 0x30
	public readonly short SpecialHitType; // 0x48
	public readonly int BuffID; // 0x4C
	public readonly bool HasBuffID; // 0x50

	// Methods

	// RVA: 0x540A518 Offset: 0x540A518 VA: 0x540A518
	public void .ctor() { }

	// RVA: 0x540A554 Offset: 0x540A554 VA: 0x540A554
	public void .ctor(HMGPJFPFGNN damager, int damageValue, int weaponDataID, HMGPJFPFGNN beHitPlayerID, short specialHitType) { }

	// RVA: 0x540A5CC Offset: 0x540A5CC VA: 0x540A5CC
	public void .ctor(HMGPJFPFGNN damager, int damageValue, int weaponDataID, HMGPJFPFGNN beHitPlayerID, short specialHitType, int buffID) { }
}
