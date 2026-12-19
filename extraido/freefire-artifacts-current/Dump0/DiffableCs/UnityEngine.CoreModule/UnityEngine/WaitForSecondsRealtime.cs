// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
public class WaitForSecondsRealtime : CustomYieldInstruction // TypeDefIndex: 42464
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private float <waitTime>k__BackingField; // 0x10
	private float m_WaitUntilTime; // 0x14

	// Properties
	public float waitTime { get; set; }
	public override bool keepWaiting { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8DA5064 Offset: 0x8DA5064 VA: 0x8DA5064
	public float get_waitTime() { }

	[CompilerGenerated]
	// RVA: 0x8DA506C Offset: 0x8DA506C VA: 0x8DA506C
	public void set_waitTime(float value) { }

	// RVA: 0x8DA5074 Offset: 0x8DA5074 VA: 0x8DA5074 Slot: 7
	public override bool get_keepWaiting() { }

	// RVA: 0x8DA5190 Offset: 0x8DA5190 VA: 0x8DA5190
	public void .ctor(float time) { }

	// RVA: 0x8DA51CC Offset: 0x8DA51CC VA: 0x8DA51CC Slot: 8
	public override void Reset() { }
}
