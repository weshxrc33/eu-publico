// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class UIToggledObjects : MonoBehaviour // TypeDefIndex: 41599
{

	// Fields
	public List<GameObject> activate; // 0x20
	public List<GameObject> deactivate; // 0x28
	[SerializeField]
	[HideInInspector]
	private GameObject target; // 0x30
	[SerializeField]
	[HideInInspector]
	private bool inverse; // 0x38

	// Methods

	// RVA: 0x14ADD7C Offset: 0x14ADD7C VA: 0x14ADD7C
	private void Awake() { }

	// RVA: 0x14AE088 Offset: 0x14AE088 VA: 0x14AE088
	public void Toggle() { }

	// RVA: 0x14AE1D8 Offset: 0x14AE1D8 VA: 0x14AE1D8
	private void Set(GameObject go, bool state) { }

	// RVA: 0x14AE364 Offset: 0x14AE364 VA: 0x14AE364
	public void .ctor() { }
}
