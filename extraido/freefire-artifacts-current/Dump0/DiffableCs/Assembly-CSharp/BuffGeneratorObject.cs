// Dll : Assembly-CSharp.dll
// Namespace: 
public class BuffGeneratorObject : MonoBehaviour // TypeDefIndex: 439
{

	// Fields
	public uint Guid; // 0x20
	public GameObject model; // 0x28
	public GameObject countdownmodel; // 0x30
	private Vector3 position; // 0x38
	private Quaternion rotation; // 0x44
	private Vector3 scale; // 0x54

	// Properties
	public Vector3 Position { get; set; }
	public Quaternion Rotation { get; set; }

	// Methods

	// RVA: 0x3531164 Offset: 0x3531164 VA: 0x3531164
	public Vector3 get_Position() { }

	// RVA: 0x3531260 Offset: 0x3531260 VA: 0x3531260
	public void set_Position(Vector3 value) { }

	// RVA: 0x3531354 Offset: 0x3531354 VA: 0x3531354
	public Quaternion get_Rotation() { }

	// RVA: 0x3531450 Offset: 0x3531450 VA: 0x3531450
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x353154C Offset: 0x353154C VA: 0x353154C
	public void InitObject(uint id, Vector3 _position, Quaternion _rotation, Vector3 _scale) { }

	// RVA: 0x3531574 Offset: 0x3531574 VA: 0x3531574
	public void ShowModel(GameObject go, GameObject countdownGo) { }

	// RVA: 0x3531860 Offset: 0x3531860 VA: 0x3531860
	public void SetStatus(bool enable, float refreshTime) { }

	// RVA: 0x353196C Offset: 0x353196C VA: 0x353196C
	public void .ctor() { }
}
