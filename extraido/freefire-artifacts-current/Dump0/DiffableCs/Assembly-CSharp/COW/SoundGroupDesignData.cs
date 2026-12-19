// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SoundGroupDesignData : CSVBaseData // TypeDefIndex: 11901
{

	// Fields
	public int InstanceLimit3D; // 0x10
	public float PitchRandomRange; // 0x14
	public float VolumeRandomRange; // 0x18
	public float BaseVolume; // 0x1C
	public ResourceID Attenuation3P; // 0x20
	public ResourceID Attenuation1P; // 0x24
	public int Bus3P; // 0x28
	public int Bus2P; // 0x2C
	public int Bus1P; // 0x30
	public int Priority; // 0x34
	public int InstanceLimit2D; // 0x38
	public float MaxPlayDistance; // 0x3C
	public uint GroupID; // 0x40
	public byte DiscardLogic; // 0x44
	public bool SendToVirtualVoice; // 0x45

	// Methods

	// RVA: 0x50195CC Offset: 0x50195CC VA: 0x50195CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5019628 Offset: 0x5019628 VA: 0x5019628 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x50198BC Offset: 0x50198BC VA: 0x50198BC
	public void .ctor() { }

	// RVA: 0x5019944 Offset: 0x5019944 VA: 0x5019944
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5019990 Offset: 0x5019990 VA: 0x5019990
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
