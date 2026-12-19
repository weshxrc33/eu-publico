// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class WeRunGameZone // TypeDefIndex: 189
{

	// Fields
	public uint AutoID; // 0x10
	public MHDHIJFMCHE GroupMode; // 0x14
	public Transform Center; // 0x18
	public ESafeZoneType SafeZoneType; // 0x20
	public float ZoneRadius; // 0x24
	public uint Damage; // 0x28
	public uint RetreatPointCnt; // 0x2C
	public List<WeRunSpawnData> TeamSpawnInfo; // 0x30
	public List<WeRunBoxData> BoxData; // 0x38
	public List<WeRunBotData> BotData; // 0x40

	// Methods

	// RVA: 0x1559D40 Offset: 0x1559D40 VA: 0x1559D40
	public void .ctor() { }
}
