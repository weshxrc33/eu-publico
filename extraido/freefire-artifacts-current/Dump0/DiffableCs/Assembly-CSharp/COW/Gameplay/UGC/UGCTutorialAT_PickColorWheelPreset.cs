// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialAT_PickColorWheelPreset : UGCTutorialAtomicTaskBase // TypeDefIndex: 33181
{

	// Fields
	private EventDispatcher.ISEventHandler m_PickHandler; // 0x38
	private bool m_Registered; // 0x40
	private UGCTutorialAtomicTaskParam_PickColorWheelPreset m_Param; // 0x48
	private int m_TargetWheelIndex; // 0x50
	private string m_TargetHexNorm; // 0x58

	// Methods

	// RVA: 0x58B1114 Offset: 0x58B1114 VA: 0x58B1114 Slot: 5
	protected override void OnStart() { }

	// RVA: 0x58B141C Offset: 0x58B141C VA: 0x58B141C Slot: 6
	protected override void OnDispose() { }

	// RVA: 0x58B14E4 Offset: 0x58B14E4 VA: 0x58B14E4 Slot: 4
	public override bool CheckCompletion() { }

	// RVA: 0x58B1540 Offset: 0x58B1540 VA: 0x58B1540
	private void OnWheelPick(int data0, string data1) { }

	// RVA: 0x58B1324 Offset: 0x58B1324 VA: 0x58B1324
	private static string NormalizeHex(string hex) { }

	// RVA: 0x58B18C4 Offset: 0x58B18C4 VA: 0x58B18C4
	public void .ctor() { }
}
