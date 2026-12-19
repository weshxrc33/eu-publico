// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HDFireEffectDataManager : SingletonModule<HDFireEffectDataManager> // TypeDefIndex: 11511
{

	// Fields
	private Dictionary<uint, HDFireEffectData> m_HDFireEffectDic; // 0x18

	// Methods

	// RVA: 0x49BAEA4 Offset: 0x49BAEA4 VA: 0x49BAEA4 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x49BB110 Offset: 0x49BB110 VA: 0x49BB110 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x49BB198 Offset: 0x49BB198 VA: 0x49BB198
	public ResourceID GetEffectIndexByRandom(uint weaponType, float num) { }

	// RVA: 0x49BB30C Offset: 0x49BB30C VA: 0x49BB30C
	private int CalculateIndex(List<float> list, float num) { }

	// RVA: 0x49BB418 Offset: 0x49BB418 VA: 0x49BB418
	public void .ctor() { }
}
