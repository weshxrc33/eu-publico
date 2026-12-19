// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public sealed class WaitUntil : CustomYieldInstruction // TypeDefIndex: 42465
{

	// Fields
	private Func<bool> m_Predicate; // 0x10

	// Properties
	public override bool keepWaiting { get; }

	// Methods

	// RVA: 0x8DA51D8 Offset: 0x8DA51D8 VA: 0x8DA51D8 Slot: 7
	public override bool get_keepWaiting() { }

	// RVA: 0x8DA5208 Offset: 0x8DA5208 VA: 0x8DA5208
	public void .ctor(Func<bool> predicate) { }
}
