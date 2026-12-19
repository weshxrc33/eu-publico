// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
[CreateAssetMenu(fileName = "MultiSound_Switch_New", menuName = "GAudio/MultiSound/Switch")]
public class MultiSound_Switch : MultiSound // TypeDefIndex: 39535
{

	// Fields
	[Tooltip("Need to match the type used to set switch.")]
	public string switchGroupName; // 0x38
	[Tooltip("If default value(index 0) is always used on low memory device.")]
	public bool useDefaultOnLowMemory; // 0x40

	// Methods

	// RVA: 0x732A434 Offset: 0x732A434 VA: 0x732A434 Slot: 6
	public override ResourceID ChooseResource(GameObject emitter, bool isLowMemory = false) { }

	// RVA: 0x732A5B4 Offset: 0x732A5B4 VA: 0x732A5B4 Slot: 7
	public override void ResetChoice(GameObject emitter) { }

	// RVA: 0x732A694 Offset: 0x732A694 VA: 0x732A694
	public void .ctor() { }
}
