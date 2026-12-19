// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiUgcBeEntitygetterContext : IEventContext // TypeDefIndex: 12820
{

	// Fields
	public readonly bool Enter; // 0x10
	public readonly string TypeName; // 0x18
	public readonly bool HasTypeName; // 0x20
	public readonly bool HadChooseItem; // 0x21
	public readonly SceneEditObjectBase ChosenObj; // 0x28
	public readonly Action CancelAction; // 0x30
	public readonly int ArgCount; // 0x38

	// Methods

	// RVA: 0x5500048 Offset: 0x5500048 VA: 0x5500048
	public void .ctor(bool enter) { }

	// RVA: 0x55000B0 Offset: 0x55000B0 VA: 0x55000B0
	public void .ctor(bool enter, bool hadChooseItem) { }

	// RVA: 0x5500128 Offset: 0x5500128 VA: 0x5500128
	public void .ctor(bool enter, bool hadChooseItem, SceneEditObjectBase chosenObj) { }

	// RVA: 0x55001A4 Offset: 0x55001A4 VA: 0x55001A4
	public void .ctor(bool enter, string typeName) { }

	// RVA: 0x550021C Offset: 0x550021C VA: 0x550021C
	public void .ctor(bool enter, string typeName, Action cancelAction) { }
}
