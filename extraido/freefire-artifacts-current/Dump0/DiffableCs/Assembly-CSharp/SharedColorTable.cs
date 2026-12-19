// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class SharedColorTable : ScriptableObject, ISerializationCallbackReceiver // TypeDefIndex: 659
{

	// Fields
	public int channelCount; // 0x18
	public string sharedColorName; // 0x20
	public float colorNormalized; // 0x28
	public OverlayColorData[] colors; // 0x30

	// Methods

	// RVA: 0x62B3A34 Offset: 0x62B3A34 VA: 0x62B3A34 Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x62B3A38 Offset: 0x62B3A38 VA: 0x62B3A38 Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x62B3ABC Offset: 0x62B3ABC VA: 0x62B3ABC
	public void .ctor() { }
}
