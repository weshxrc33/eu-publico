// Dll : Assembly-CSharp.dll
// Namespace: 
public class ObjectSelector : MonoBehaviour // TypeDefIndex: 241
{

	// Fields
	private ParticleSystem activeParticle; // 0x20
	public ObjectSelector.SelectorType SelectType; // 0x28
	public List<ObjectSelector.SelectionRule> Rules; // 0x30

	// Methods

	// RVA: 0x15648C8 Offset: 0x15648C8 VA: 0x15648C8
	private void Start() { }

	// RVA: 0x1564ED0 Offset: 0x1564ED0 VA: 0x1564ED0
	private void Update() { }

	// RVA: 0x1564FCC Offset: 0x1564FCC VA: 0x1564FCC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SelectorType // TypeDefIndex: 239
{

	// Fields
	public int value__; // 0x0
	public const ObjectSelector.SelectorType ByMasterRank = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SelectionRule // TypeDefIndex: 240
{

	// Fields
	public int threshold; // 0x10
	public GameObject selectedObject; // 0x18

	// Methods

	// RVA: 0x1565058 Offset: 0x1565058 VA: 0x1565058
	public void .ctor() { }
}
