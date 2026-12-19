// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ClothTriggerEffectPreviewHandler // TypeDefIndex: 24103
{

	// Fields
	private IClothTriggerEffectPreviewContext m_Context; // 0x10

	// Methods

	// RVA: 0x427DF3C Offset: 0x427DF3C VA: 0x427DF3C
	public void .ctor(IClothTriggerEffectPreviewContext context) { }

	// RVA: 0x427DF70 Offset: 0x427DF70 VA: 0x427DF70
	public bool ShouldPreviewEventTriggerEffect(uint triggerID) { }

	// RVA: 0x427E0B0 Offset: 0x427E0B0 VA: 0x427E0B0
	private static void OpenPrivilegePreviewWindow(uint clothOrBundleId, uint clothesSetID, bool isFemaleAvatar, uint triggerID) { }

	// RVA: 0x427E3D4 Offset: 0x427E3D4 VA: 0x427E3D4
	public static List<uint> GetEffectTriggerIDs(uint itemId) { }

	[IteratorStateMachine]
	// RVA: 0x427EA54 Offset: 0x427EA54 VA: 0x427EA54
	private static IEnumerator SelectPrivilegeItemAfterInit(UIChangeWeaponPreviewMainController ctrl, uint triggerID) { }

	// RVA: 0x427EB48 Offset: 0x427EB48 VA: 0x427EB48
	public void PreviewEventTriggerEffect(ClothTriggerEffectPreviewData data) { }

	// RVA: 0x427F374 Offset: 0x427F374 VA: 0x427F374
	private bool HasWithoutAvatarClothEffectRes(uint clothID, int clothEffectTriggerID) { }

	// RVA: 0x427FC0C Offset: 0x427FC0C VA: 0x427FC0C
	public static ResourceID GetWithoutAvatarClothEffectRes(uint clothID, int clothEffectTriggerID) { }

	// RVA: 0x427F6B0 Offset: 0x427F6B0 VA: 0x427F6B0
	private void RefreshMultipleEventTriggerEffect(ClothTriggerEffectPreviewData data, List<uint> clothList) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <SelectPrivilegeItemAfterInit>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24102
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIChangeWeaponPreviewMainController ctrl; // 0x20
	public uint triggerID; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x427EB1C Offset: 0x427EB1C VA: 0x427EB1C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x427FE60 Offset: 0x427FE60 VA: 0x427FE60 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x427FE64 Offset: 0x427FE64 VA: 0x427FE64 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x427FEEC Offset: 0x427FEEC VA: 0x427FEEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x427FEF4 Offset: 0x427FEF4 VA: 0x427FEF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x427FF34 Offset: 0x427FF34 VA: 0x427FF34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
