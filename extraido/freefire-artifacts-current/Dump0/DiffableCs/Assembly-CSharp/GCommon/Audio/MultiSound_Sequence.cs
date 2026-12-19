// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
[CreateAssetMenu(fileName = "MultiSound_Sequence_New", menuName = "GAudio/MultiSound/Sequence")]
public class MultiSound_Sequence : MultiSound // TypeDefIndex: 39534
{

	// Fields
	[Tooltip("True shares one queue. False keeps a queue for each emitter GameObject.")]
	public bool isGlobal; // 0x38
	[Tooltip("True plays ABCABC. False plays ABCCCC.")]
	public bool restartFromTop; // 0x39

	// Methods

	// RVA: 0x732A014 Offset: 0x732A014 VA: 0x732A014 Slot: 6
	public override ResourceID ChooseResource(GameObject emitter, bool isLowMemory = false) { }

	// RVA: 0x732A2BC Offset: 0x732A2BC VA: 0x732A2BC Slot: 7
	public override void ResetChoice(GameObject emitter) { }

	// RVA: 0x732A22C Offset: 0x732A22C VA: 0x732A22C
	private void GetNextChoice(ref int choice) { }

	// RVA: 0x732A398 Offset: 0x732A398 VA: 0x732A398
	public void .ctor() { }
}
