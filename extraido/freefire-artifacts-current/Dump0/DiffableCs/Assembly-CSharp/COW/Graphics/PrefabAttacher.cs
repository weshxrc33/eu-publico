// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class PrefabAttacher : MonoBehaviour // TypeDefIndex: 32506
{

	// Fields
	public PrefabAttacher.PrefabAttacherType type; // 0x20
	public string TargetResourceID; // 0x28
	public bool HideInEvent; // 0x30
	private GameObject m_Inst; // 0x38

	// Methods

	// RVA: 0x562A288 Offset: 0x562A288 VA: 0x562A288
	private void Start() { }

	// RVA: 0x562A510 Offset: 0x562A510 VA: 0x562A510
	private void OnLoaded(uint tid, bool ret, Object res) { }

	// RVA: 0x562A688 Offset: 0x562A688 VA: 0x562A688
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PrefabAttacherType // TypeDefIndex: 32505
{

	// Fields
	public int value__; // 0x0
	public const PrefabAttacher.PrefabAttacherType Type_Snow = 0;
	public const PrefabAttacher.PrefabAttacherType Type_None = 1;
}
