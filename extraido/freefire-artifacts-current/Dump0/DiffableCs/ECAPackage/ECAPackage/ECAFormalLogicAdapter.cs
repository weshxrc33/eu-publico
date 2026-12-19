// Dll : ECAPackage.dll
// Namespace: ECAPackage
public class ECAFormalLogicAdapter : IFormalLogicAdapter // TypeDefIndex: 44049
{

	// Fields
	private ECADescriptionFile m_description; // 0x10

	// Methods

	// RVA: 0x7808BB4 Offset: 0x7808BB4 VA: 0x7808BB4
	public void .ctor(ECADescriptionFile descriptionFile) { }

	// RVA: 0x7813568 Offset: 0x7813568 VA: 0x7813568 Slot: 4
	public IFormalLogic CreateContainer() { }

	// RVA: 0x78135BC Offset: 0x78135BC VA: 0x78135BC Slot: 5
	public IFormalLogic CreateItem(string item) { }

	// RVA: 0x7813650 Offset: 0x7813650 VA: 0x7813650 Slot: 8
	public IFormalLogic PopFromContainer(IFormalLogic container) { }

	// RVA: 0x7813748 Offset: 0x7813748 VA: 0x7813748 Slot: 7
	public void PushToContainer(IFormalLogic container, IFormalLogic element) { }

	// RVA: 0x78138AC Offset: 0x78138AC VA: 0x78138AC Slot: 6
	public void SetContainerOperator(IFormalLogic container, FormalLogicOperator oper) { }

	// RVA: 0x7813940 Offset: 0x7813940 VA: 0x7813940 Slot: 9
	public IEnumerable<IFormalLogic> GetSubFormalLogics(IFormalLogic container) { }

	// RVA: 0x78139C8 Offset: 0x78139C8 VA: 0x78139C8 Slot: 10
	public void ClearContainer(IFormalLogic logic) { }

	// RVA: 0x7813A84 Offset: 0x7813A84 VA: 0x7813A84 Slot: 11
	public bool IsAcceptable(IFormalLogic defineType, IFormalLogic assignType) { }
}
