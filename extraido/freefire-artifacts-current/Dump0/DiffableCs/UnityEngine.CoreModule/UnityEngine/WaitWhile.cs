// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public sealed class WaitWhile : CustomYieldInstruction // TypeDefIndex: 42466
{

	// Fields
	private Func<bool> m_Predicate; // 0x10

	// Properties
	public override bool keepWaiting { get; }

	// Methods

	// RVA: 0x8DA523C Offset: 0x8DA523C VA: 0x8DA523C Slot: 7
	public override bool get_keepWaiting() { }

	// RVA: 0x8DA5260 Offset: 0x8DA5260 VA: 0x8DA5260
	public void .ctor(Func<bool> predicate) { }
}
