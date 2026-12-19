// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCPropertyFormulaMgr // TypeDefIndex: 33535
{

	// Fields
	private UGCEntityDataStore m_EntityModule; // 0x10
	private Dictionary<string, Dictionary<long, UGCPropertyFormulaRepItem>> m_PropertyFormulaMap; // 0x18
	private Dictionary<string, UGCPropertyFormulaRepItem> m_FormulaMap; // 0x20
	private Dictionary<string, Action> m_OnFormulaChangeEvent; // 0x28

	// Methods

	// RVA: 0x59B6978 Offset: 0x59B6978 VA: 0x59B6978
	public void .ctor(UGCEntityDataStore entityModule) { }

	// RVA: 0x59B6B7C Offset: 0x59B6B7C VA: 0x59B6B7C
	public void OnDestroy() { }

	// RVA: 0x59B6CBC Offset: 0x59B6CBC VA: 0x59B6CBC
	private void OnAddEntity(string formulaID) { }

	// RVA: 0x59B6FCC Offset: 0x59B6FCC VA: 0x59B6FCC
	private void OnRemoveEntity(string formulaID) { }

	// RVA: 0x59B7214 Offset: 0x59B7214 VA: 0x59B7214
	private void OnFormulaChangeByFormulaID(string formulaID) { }

	// RVA: 0x59B6EF0 Offset: 0x59B6EF0 VA: 0x59B6EF0
	private void OnFormulaChangeByBindEntityID(string bindEntityID) { }

	// RVA: 0x59B72EC Offset: 0x59B72EC VA: 0x59B72EC
	private UGCPropertyFormulaRepItem GetFormula(string entityID, long propertyID) { }

	// RVA: 0x59B7404 Offset: 0x59B7404 VA: 0x59B7404
	private float InternalCalcPropertyValue(float baseValue, string entityID, long propertyID) { }

	// RVA: 0x59B7560 Offset: 0x59B7560 VA: 0x59B7560
	public void RegisterFormulaChangeEvent(string bindEntityID, Action handler) { }

	// RVA: 0x59B7698 Offset: 0x59B7698 VA: 0x59B7698
	public void UnRegisterFormulaChangeEvent(string bindEntityID, Action handler) { }

	// RVA: 0x59B77D0 Offset: 0x59B77D0 VA: 0x59B77D0
	public float CalcPropertyValueForFloat32(float baseValue, string entityID, int propertyID, bool forcePositive = true) { }

	// RVA: 0x59B78E0 Offset: 0x59B78E0 VA: 0x59B78E0
	public int CalcPropertyValueForInt(int baseValue, string entityID, int propertyID, bool forcePositive = true) { }
}
