// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public abstract class AudioGameSyncManager // TypeDefIndex: 39529
{

	// Methods

	//  Slot: 4
	public abstract bool SetState<TGroupType>(TGroupType value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-AudioGameSyncManager.SetState<__Il2CppFullySharedGenericType>
	*/

	//  Slot: 5
	public abstract bool SetState(string groupName, string value);

	//  Slot: 6
	public abstract bool SetState(string groupName, uint value);

	//  Slot: 7
	public abstract TGroupType GetState<TGroupType>();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-AudioGameSyncManager.GetState<__Il2CppFullySharedGenericType>
	*/

	//  Slot: 8
	public abstract bool SetSwitch<TGroupType>(TGroupType value, GameObject emitter);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-AudioGameSyncManager.SetSwitch<__Il2CppFullySharedGenericType>
	*/

	//  Slot: 9
	public abstract bool SetSwitch(string groupName, string value, GameObject emitter);

	//  Slot: 10
	public abstract bool SetSwitch(string groupName, uint value, GameObject emitter);

	//  Slot: 11
	public abstract TGroupType GetSwitch<TGroupType>(GameObject emitter);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-AudioGameSyncManager.GetSwitch<__Il2CppFullySharedGenericType>
	*/

	//  Slot: 12
	public abstract void SetParameter(uint parameterID, float value, GameObject emitter);

	//  Slot: 13
	public abstract float GetParameter(uint parameterID, GameObject emitter);

	// RVA: 0x73285B4 Offset: 0x73285B4 VA: 0x73285B4
	protected void .ctor() { }
}
