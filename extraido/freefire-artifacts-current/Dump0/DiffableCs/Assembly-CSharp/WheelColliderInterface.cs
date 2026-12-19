// Dll : Assembly-CSharp.dll
// Namespace: 
public interface WheelColliderInterface // TypeDefIndex: 681
{

	// Properties
	public abstract bool IsGrounded { get; }

	// Methods

	//  Slot: 0
	public abstract void AttachWheelModel(Transform wheelModel);

	//  Slot: 1
	public abstract bool get_IsGrounded();

	//  Slot: 2
	public abstract WheelHit UpdateGrounded();

	//  Slot: 3
	public abstract void ClearTorque();
}
