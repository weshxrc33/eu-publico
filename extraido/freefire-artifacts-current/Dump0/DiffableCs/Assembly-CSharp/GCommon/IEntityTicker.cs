// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal interface IEntityTicker // TypeDefIndex: 38783
{

	// Methods

	//  Slot: 0
	public abstract void OnFixedUpdate(float gameTime, float deltaTime);

	//  Slot: 1
	public abstract void OnUpdate(float gameTime, float deltaTime);

	//  Slot: 2
	public abstract void OnPaused();

	//  Slot: 3
	public abstract void OnResumed();
}
