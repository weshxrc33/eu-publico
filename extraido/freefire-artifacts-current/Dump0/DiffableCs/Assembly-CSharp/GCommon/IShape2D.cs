// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IShape2D // TypeDefIndex: 38838
{

	// Methods

	//  Slot: 0
	public abstract Vector3 GetPosition();

	//  Slot: 1
	public abstract Vector3 GetCenter();

	//  Slot: 2
	public abstract Vector3 GetSize();

	//  Slot: 3
	public abstract bool IsPointInside(Vector3 v, float margin = 0);

	//  Slot: 4
	public abstract Vector3 GetRandomPoint(float margin = 0);

	//  Slot: 5
	public abstract Vector3 ClampPoint(Vector3 v, float margin = 0);
}
