// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IAIChatDraggableItem // TypeDefIndex: 15837
{

	// Methods

	//  Slot: 0
	public abstract void SetContainerWidgetPosition(Vector3 location);

	//  Slot: 1
	public abstract Vector2 GetContainerWidgetSize();

	//  Slot: 2
	public abstract Transform GetContainerWidgetTransform();

	//  Slot: 3
	public abstract bool IsDragging();

	//  Slot: 4
	public abstract Vector2 GetBound();
}
