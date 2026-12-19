// Dll : ECAPackage.dll
// Namespace: ECAPackage
public class FormalLogicAdapter : IFormalLogicAdapter // TypeDefIndex: 44060
{

	// Fields
	private static Dictionary<string, FormalLogic> s_dicts; // 0x0

	// Methods

	// RVA: 0x7814F44 Offset: 0x7814F44 VA: 0x7814F44 Slot: 10
	public void ClearContainer(IFormalLogic logic) { }

	// RVA: 0x781506C Offset: 0x781506C VA: 0x781506C Slot: 4
	public IFormalLogic CreateContainer() { }

	// RVA: 0x7815130 Offset: 0x7815130 VA: 0x7815130 Slot: 5
	public IFormalLogic CreateItem(string item) { }

	// RVA: 0x7815284 Offset: 0x7815284 VA: 0x7815284 Slot: 9
	public IEnumerable<IFormalLogic> GetSubFormalLogics(IFormalLogic container) { }

	// RVA: 0x781530C Offset: 0x781530C VA: 0x781530C Slot: 8
	public IFormalLogic PopFromContainer(IFormalLogic container) { }

	// RVA: 0x781555C Offset: 0x781555C VA: 0x781555C Slot: 7
	public void PushToContainer(IFormalLogic container, IFormalLogic element) { }

	// RVA: 0x7815674 Offset: 0x7815674 VA: 0x7815674 Slot: 6
	public void SetContainerOperator(IFormalLogic container, FormalLogicOperator oper) { }

	// RVA: 0x7815708 Offset: 0x7815708 VA: 0x7815708 Slot: 11
	public bool IsAcceptable(IFormalLogic defineType, IFormalLogic assignType) { }

	// RVA: 0x7815714 Offset: 0x7815714 VA: 0x7815714
	public void .ctor() { }

	// RVA: 0x781571C Offset: 0x781571C VA: 0x781571C
	private static void .cctor() { }
}
