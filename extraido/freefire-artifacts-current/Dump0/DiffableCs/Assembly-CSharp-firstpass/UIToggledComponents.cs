// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[ExecuteInEditMode]
[RequireComponent]
[AddComponentMenu("NGUI/Interaction/Toggled Components")]
public class UIToggledComponents : MonoBehaviour // TypeDefIndex: 41598
{

	// Fields
	public List<MonoBehaviour> activate; // 0x20
	public List<MonoBehaviour> deactivate; // 0x28
	[HideInInspector]
	[SerializeField]
	private MonoBehaviour target; // 0x30
	[HideInInspector]
	[SerializeField]
	private bool inverse; // 0x38

	// Methods

	// RVA: 0x14AD7C0 Offset: 0x14AD7C0 VA: 0x14AD7C0
	private void Awake() { }

	// RVA: 0x14ADBD8 Offset: 0x14ADBD8 VA: 0x14ADBD8
	public void Toggle() { }

	// RVA: 0x14ADD74 Offset: 0x14ADD74 VA: 0x14ADD74
	public void .ctor() { }
}
