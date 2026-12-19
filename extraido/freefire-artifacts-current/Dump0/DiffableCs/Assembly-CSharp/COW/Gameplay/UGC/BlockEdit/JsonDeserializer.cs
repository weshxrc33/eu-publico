// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC.BlockEdit
public class JsonDeserializer : IBlockDeserializer<JsonData> // TypeDefIndex: 33653
{

	// Methods

	// RVA: 0x5A1116C Offset: 0x5A1116C VA: 0x5A1116C Slot: 4
	public string ToJson(JsonData data) { }

	// RVA: 0x5A111DC Offset: 0x5A111DC VA: 0x5A111DC Slot: 5
	public bool TryGetStringValue(JsonData data, string key, out string result) { }

	// RVA: 0x5A112D0 Offset: 0x5A112D0 VA: 0x5A112D0 Slot: 6
	public bool TryGetBoolValue(JsonData data, string key, out bool result) { }

	// RVA: 0x5A113AC Offset: 0x5A113AC VA: 0x5A113AC Slot: 7
	public bool TryGetIntValue(JsonData data, string key, out int result) { }

	// RVA: 0x5A114A0 Offset: 0x5A114A0 VA: 0x5A114A0 Slot: 8
	public bool TryGetLongValue(JsonData data, string key, out long result) { }

	// RVA: 0x5A1157C Offset: 0x5A1157C VA: 0x5A1157C Slot: 9
	public bool TryGetFloatValue(JsonData data, string key, out float result) { }

	// RVA: 0x5A11658 Offset: 0x5A11658 VA: 0x5A11658 Slot: 10
	public bool TryGetVector3Value(JsonData data, string key, out Vector3 result) { }

	// RVA: 0x5A11770 Offset: 0x5A11770 VA: 0x5A11770 Slot: 11
	public bool TryGetArrayValue(JsonData data, string key, out IList result) { }

	// RVA: 0x5A1185C Offset: 0x5A1185C VA: 0x5A1185C Slot: 13
	public bool TryGetTypeInfoValue(JsonData data, string key, out TypeInfo result) { }

	// RVA: 0x5A11938 Offset: 0x5A11938 VA: 0x5A11938 Slot: 12
	public bool TryGetObjectValue(JsonData data, string key, out JsonData result) { }

	// RVA: 0x5A11A2C Offset: 0x5A11A2C VA: 0x5A11A2C
	public void .ctor() { }
}
