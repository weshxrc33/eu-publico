// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class AudioGameSyncManager_Unity : AudioGameSyncManager // TypeDefIndex: 39531
{

	// Fields
	private readonly Dictionary<string, object> m_CurrentStates; // 0x10
	private readonly Dictionary<string, Dictionary<int, object>> m_CurrentSwitches; // 0x18
	private readonly Dictionary<uint, float> m_GlobalParameters; // 0x20
	private readonly Dictionary<uint, Dictionary<int, float>> m_CurrentParameters; // 0x28

	// Methods

	// RVA: -1 Offset: -1 Slot: 4
	public override bool SetState<TGroupType>(TGroupType value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D0DD0 Offset: 0x78D0DD0 VA: 0x78D0DD0
	|-AudioGameSyncManager_Unity.SetState<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x73285BC Offset: 0x73285BC VA: 0x73285BC Slot: 5
	public override bool SetState(string groupName, string value) { }

	// RVA: 0x73287B0 Offset: 0x73287B0 VA: 0x73287B0 Slot: 6
	public override bool SetState(string groupName, uint value) { }

	// RVA: 0x7328628 Offset: 0x7328628 VA: 0x7328628
	private bool SetStateInternal(string groupName, object value) { }

	// RVA: -1 Offset: -1 Slot: 7
	public override TGroupType GetState<TGroupType>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D064C Offset: 0x78D064C VA: 0x78D064C
	|-AudioGameSyncManager_Unity.GetState<Int32Enum>
	|
	|-RVA: 0x78D076C Offset: 0x78D076C VA: 0x78D076C
	|-AudioGameSyncManager_Unity.GetState<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x7328854 Offset: 0x7328854 VA: 0x7328854
	public int GetState(string groupName) { }

	// RVA: -1 Offset: -1 Slot: 8
	public override bool SetSwitch<TGroupType>(TGroupType value, GameObject emitter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D0FEC Offset: 0x78D0FEC VA: 0x78D0FEC
	|-AudioGameSyncManager_Unity.SetSwitch<Int32Enum>
	|
	|-RVA: 0x78D10AC Offset: 0x78D10AC VA: 0x78D10AC
	|-AudioGameSyncManager_Unity.SetSwitch<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x7328A50 Offset: 0x7328A50 VA: 0x7328A50 Slot: 9
	public override bool SetSwitch(string groupName, string value, GameObject emitter) { }

	// RVA: 0x7328DF0 Offset: 0x7328DF0 VA: 0x7328DF0 Slot: 10
	public override bool SetSwitch(string groupName, uint value, GameObject emitter) { }

	// RVA: 0x7328AC4 Offset: 0x7328AC4 VA: 0x7328AC4
	private bool SetSwitchInternal(string groupName, object value, GameObject emitter) { }

	// RVA: -1 Offset: -1 Slot: 11
	public override TGroupType GetSwitch<TGroupType>(GameObject emitter) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D0914 Offset: 0x78D0914 VA: 0x78D0914
	|-AudioGameSyncManager_Unity.GetSwitch<Int32Enum>
	|
	|-RVA: 0x78D0B20 Offset: 0x78D0B20 VA: 0x78D0B20
	|-AudioGameSyncManager_Unity.GetSwitch<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x7328EA8 Offset: 0x7328EA8 VA: 0x7328EA8
	public int GetSwitch(string groupName, GameObject emitter) { }

	// RVA: 0x73288D4 Offset: 0x73288D4 VA: 0x73288D4
	private int GetIntValue(object value) { }

	// RVA: 0x732901C Offset: 0x732901C VA: 0x732901C Slot: 12
	public override void SetParameter(uint parameterID, float value, GameObject emitter) { }

	// RVA: 0x73291F4 Offset: 0x73291F4 VA: 0x73291F4 Slot: 13
	public override float GetParameter(uint parameterID, GameObject emitter) { }

	// RVA: -1 Offset: -1
	private static string GetGroupTypeName<TGroupType>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78D048C Offset: 0x78D048C VA: 0x78D048C
	|-AudioGameSyncManager_Unity.GetGroupTypeName<Int32Enum>
	|
	|-RVA: 0x78D056C Offset: 0x78D056C VA: 0x78D056C
	|-AudioGameSyncManager_Unity.GetGroupTypeName<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x732936C Offset: 0x732936C VA: 0x732936C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class TypeNameCache<T> // TypeDefIndex: 39530
{

	// Fields
	public static readonly string Value; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8631C44 Offset: 0x8631C44 VA: 0x8631C44
	|-AudioGameSyncManager_Unity.TypeNameCache<Int32Enum>..cctor
	|
	|-RVA: 0x8631E3C Offset: 0x8631E3C VA: 0x8631E3C
	|-AudioGameSyncManager_Unity.TypeNameCache<__Il2CppFullySharedGenericType>..cctor
	*/
}
