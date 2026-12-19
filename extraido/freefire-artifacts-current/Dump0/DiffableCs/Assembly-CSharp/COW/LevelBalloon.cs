// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LevelBalloon : MonoBehaviour // TypeDefIndex: 13701
{

	// Fields
	private LinkedListNode<LevelBalloon> m_node; // 0x20
	private bool isInit; // 0x28
	private readonly float upSpeed; // 0x2C
	private readonly float maxLifeTime; // 0x30
	private float lifeTime; // 0x34
	private ResourceID m_Resource; // 0x38

	// Methods

	// RVA: 0x68E7C80 Offset: 0x68E7C80 VA: 0x68E7C80
	private void Start() { }

	// RVA: 0x68E7CD4 Offset: 0x68E7CD4 VA: 0x68E7CD4
	private void Update() { }

	// RVA: 0x68E7F58 Offset: 0x68E7F58 VA: 0x68E7F58
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x68E8060 Offset: 0x68E8060 VA: 0x68E8060
	public void Init(LinkedListNode<LevelBalloon> node, ResourceID resource) { }

	// RVA: 0x68E7E40 Offset: 0x68E7E40 VA: 0x68E7E40
	public void BalloonDestroy() { }

	// RVA: 0x68E81F8 Offset: 0x68E81F8 VA: 0x68E81F8
	public void .ctor() { }
}
