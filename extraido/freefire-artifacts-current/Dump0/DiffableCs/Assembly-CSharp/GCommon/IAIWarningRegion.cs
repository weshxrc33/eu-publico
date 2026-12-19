// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IAIWarningRegion // TypeDefIndex: 38597
{

	// Properties
	public abstract Transform transform { get; }

	// Methods

	//  Slot: 0
	public abstract void OnInit();

	//  Slot: 1
	public abstract void OnRecycle();

	//  Slot: 2
	public abstract GameObject GetGameObject();

	//  Slot: 3
	public abstract Transform get_transform();
}
