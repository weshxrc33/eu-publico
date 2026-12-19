// Dll : ECAPackage.dll
// Namespace: ECAPackage
public interface IFormalLogicAdapter // TypeDefIndex: 44057
{

	// Methods

	//  Slot: 0
	public abstract IFormalLogic CreateContainer();

	//  Slot: 1
	public abstract IFormalLogic CreateItem(string item);

	//  Slot: 2
	public abstract void SetContainerOperator(IFormalLogic container, FormalLogicOperator oper);

	//  Slot: 3
	public abstract void PushToContainer(IFormalLogic container, IFormalLogic element);

	//  Slot: 4
	public abstract IFormalLogic PopFromContainer(IFormalLogic container);

	//  Slot: 5
	public abstract IEnumerable<IFormalLogic> GetSubFormalLogics(IFormalLogic container);

	//  Slot: 6
	public abstract void ClearContainer(IFormalLogic logic);

	//  Slot: 7
	public abstract bool IsAcceptable(IFormalLogic defineType, IFormalLogic assignType);
}
