// Dll : Assembly-CSharp.dll
// Namespace: 
public interface I_BE_BlockButton // TypeDefIndex: 367
{

	// Properties
	public abstract Transform Transform { get; }
	public abstract UIWidget Widget { get; }
	public abstract UIButton Btn { get; }
	public abstract BoxCollider Collider { get; }

	// Methods

	//  Slot: 0
	public abstract Transform get_Transform();

	//  Slot: 1
	public abstract UIWidget get_Widget();

	//  Slot: 2
	public abstract UIButton get_Btn();

	//  Slot: 3
	public abstract BoxCollider get_Collider();

	//  Slot: 4
	public abstract void UpdateDepth(int startDepth = 1);
}
