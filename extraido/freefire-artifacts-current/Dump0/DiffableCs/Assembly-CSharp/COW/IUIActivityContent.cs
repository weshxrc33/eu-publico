// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IUIActivityContent // TypeDefIndex: 14926
{

	// Properties
	public abstract GameObject Root { get; }

	// Methods

	//  Slot: 0
	public abstract GameObject get_Root();

	//  Slot: 1
	public abstract void SetData(object data);

	//  Slot: 2
	public abstract void Reload();

	//  Slot: 3
	public abstract void OnPopUpWindowListChange(bool isCovered);

	//  Slot: 4
	public abstract void OnVisibilityChange(bool isVisible, bool needRefresh);

	//  Slot: 5
	public abstract void HideContent();

	//  Slot: 6
	public abstract void CloseContent();

	//  Slot: 7
	public abstract void ShowContent();
}
