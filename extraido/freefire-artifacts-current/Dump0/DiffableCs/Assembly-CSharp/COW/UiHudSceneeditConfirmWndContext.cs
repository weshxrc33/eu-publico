// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiHudSceneeditConfirmWndContext : IEventContext // TypeDefIndex: 12208
{

	// Fields
	public readonly bool Show; // 0x10
	public readonly ESceneEditConfrmWndType WndType; // 0x14
	public readonly bool HasWndType; // 0x18
	public readonly string Text; // 0x20
	public readonly bool HasText; // 0x28
	public readonly NEFHMBFIPBK AttributeItem; // 0x30
	public readonly bool HasAttributeItem; // 0x38
	public readonly int Index; // 0x3C
	public readonly bool HasIndex; // 0x40
	public readonly Action ApplyCallback; // 0x48
	public readonly bool HasApplyCallback; // 0x50
	public readonly Action CancelCallback; // 0x58
	public readonly bool HasCancelCallback; // 0x60
	public readonly EWorkshop.SlotType SlotType; // 0x64
	public readonly bool HasSlotType; // 0x68
	public readonly uint SlotId; // 0x6C
	public readonly bool HasSlotId; // 0x70
	public readonly NDBAPALGBFN GameMode; // 0x74
	public readonly bool HasGameMode; // 0x78

	// Methods

	// RVA: 0x534AFC4 Offset: 0x534AFC4 VA: 0x534AFC4
	public void .ctor(bool show) { }

	// RVA: 0x534B17C Offset: 0x534B17C VA: 0x534B17C
	public void .ctor(bool show, ESceneEditConfrmWndType wndType) { }

	// RVA: 0x534B230 Offset: 0x534B230 VA: 0x534B230
	public void .ctor(bool show, ESceneEditConfrmWndType wndType, string text) { }

	// RVA: 0x534B2E8 Offset: 0x534B2E8 VA: 0x534B2E8
	public void .ctor(bool show, ESceneEditConfrmWndType wndType, NEFHMBFIPBK attributeItem, int index) { }

	// RVA: 0x534B3AC Offset: 0x534B3AC VA: 0x534B3AC
	public void .ctor(bool show, ESceneEditConfrmWndType wndType, string text, Action applyCallback, Action cancelCallback) { }

	// RVA: 0x534B068 Offset: 0x534B068 VA: 0x534B068
	private void .ctor(bool show, ESceneEditConfrmWndType wndType, bool hasWndType, string text, bool hasText, NEFHMBFIPBK attributeItem, bool hasAttributeItem, int index, bool hasIndex, Action applyCallback, bool hasApplyCallback, Action cancelCallback, bool hasCancelCallback) { }
}
