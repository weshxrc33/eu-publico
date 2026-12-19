// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UiDriverAimingTargetChangeContext : IEventContext // TypeDefIndex: 12661
{

	// Fields
	public readonly object Source; // 0x10
	public readonly AttackableEntity LastTarget; // 0x18
	public readonly AttackableEntity NewTarget; // 0x20
	public readonly float LockPreTime; // 0x28
	public readonly bool HasLockPreTime; // 0x2C

	// Methods

	// RVA: 0x54F8930 Offset: 0x54F8930 VA: 0x54F8930
	public void .ctor(object source, AttackableEntity lastTarget, AttackableEntity newTarget) { }

	// RVA: 0x54F89A0 Offset: 0x54F89A0 VA: 0x54F89A0
	public void .ctor(object source, AttackableEntity lastTarget, AttackableEntity newTarget, float lockPreTime) { }
}
