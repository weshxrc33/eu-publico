// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface ICommonSettingDragParent // TypeDefIndex: 19066
{

	// Methods

	//  Slot: 0
	public abstract void OnItemDragMove(Vector3 pos);

	//  Slot: 1
	public abstract void OnItemDragStart(uint itemId, uint itemFromWhere);

	//  Slot: 2
	public abstract void OnItemDragRelease();

	//  Slot: 3
	public abstract GameObject GetDragItem(uint itemid);

	//  Slot: 4
	public abstract UIWidget GetDragBounds(uint itemId, uint itemType);

	//  Slot: 5
	public abstract void OnItemDragHover(int index);
}
