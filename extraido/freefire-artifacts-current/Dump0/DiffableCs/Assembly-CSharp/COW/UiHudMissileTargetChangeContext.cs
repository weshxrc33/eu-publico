// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UiHudMissileTargetChangeContext : IEventContext // TypeDefIndex: 12528
{

	// Fields
	public readonly LevelMissileBase Missile; // 0x10
	public readonly AttackableEntity LastTarget; // 0x18
	public readonly AttackableEntity NewTarget; // 0x20

	// Methods

	// RVA: 0x540C3E4 Offset: 0x540C3E4 VA: 0x540C3E4
	public void .ctor() { }

	// RVA: 0x540C434 Offset: 0x540C434 VA: 0x540C434
	public void .ctor(LevelMissileBase missile) { }

	// RVA: 0x540C488 Offset: 0x540C488 VA: 0x540C488
	public void .ctor(LevelMissileBase missile, AttackableEntity lastTarget) { }

	// RVA: 0x540C4E8 Offset: 0x540C4E8 VA: 0x540C4E8
	public void .ctor(LevelMissileBase missile, AttackableEntity lastTarget, AttackableEntity newTarget) { }
}
