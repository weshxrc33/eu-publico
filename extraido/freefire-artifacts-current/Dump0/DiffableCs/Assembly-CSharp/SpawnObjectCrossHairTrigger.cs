// Dll : Assembly-CSharp.dll
// Namespace: 
public class SpawnObjectCrossHairTrigger : MonoBehaviour // TypeDefIndex: 160
{

	// Fields
	protected const uint FLAGID_VEHICLE = 1;
	protected const uint FLAGID_HUMAN = 2;
	public GameObject Model; // 0x20
	public static SpawnObjectCrossHairTrigger ActiveInstance; // 0x0
	public List<int> AgainstObjectTypeList; // 0x28
	public Vector3 BoxCenter; // 0x30
	public Vector3 BoxSize; // 0x3C
	protected float m_Offy; // 0x48
	private Dictionary<AttackableEntity, List<Collider>> m_EntityDic; // 0x50
	private List<AttackableEntity> m_RemoveList; // 0x58
	private Collider[] m_BaseColliders; // 0x60
	protected BitArray AgainstTypeFlag; // 0x68

	// Methods

	// RVA: 0x1556454 Offset: 0x1556454 VA: 0x1556454 Slot: 4
	protected virtual void OnEnable() { }

	// RVA: 0x1556688 Offset: 0x1556688 VA: 0x1556688 Slot: 5
	protected virtual void OnDisable() { }

	// RVA: 0x1556888 Offset: 0x1556888 VA: 0x1556888
	public string DescribeAgainstEntities() { }

	// RVA: 0x1556D24 Offset: 0x1556D24 VA: 0x1556D24
	private void InitLists() { }

	// RVA: 0x15567F0 Offset: 0x15567F0 VA: 0x15567F0
	private void ClearLists() { }

	// RVA: 0x1556E0C Offset: 0x1556E0C VA: 0x1556E0C Slot: 6
	public virtual Vector3 GetSpawnPosition() { }

	// RVA: 0x1556E5C Offset: 0x1556E5C VA: 0x1556E5C Slot: 7
	public virtual bool HasAgainstEntities() { }

	// RVA: 0x1557288 Offset: 0x1557288 VA: 0x1557288
	private void OnTriggerEnter(Collider other) { }

	// RVA: 0x1557580 Offset: 0x1557580 VA: 0x1557580
	private void OnTriggerExit(Collider other) { }

	// RVA: 0x15576F8 Offset: 0x15576F8 VA: 0x15576F8 Slot: 8
	public virtual void UpdateOffYWithDeg(float deg) { }

	// RVA: 0x15576FC Offset: 0x15576FC VA: 0x15576FC Slot: 9
	public virtual bool NeedUpdateOffY() { }

	// RVA: 0x1557704 Offset: 0x1557704 VA: 0x1557704 Slot: 10
	public virtual void TryChangeColor(bool valid) { }

	// RVA: 0x1557708 Offset: 0x1557708 VA: 0x1557708 Slot: 11
	public virtual bool NeedChangeActive(bool value) { }

	// RVA: 0x1557710 Offset: 0x1557710 VA: 0x1557710 Slot: 12
	public virtual bool ActiveStateChange(bool value) { }

	// RVA: 0x1557718 Offset: 0x1557718 VA: 0x1557718
	public void .ctor() { }
}
