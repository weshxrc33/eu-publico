// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AccumulateDamageEvent : GEvent // TypeDefIndex: 14709
{

	// Fields
	public bool NeedShow; // 0x10
	public int PelletCount; // 0x14
	public int HeadShotCount; // 0x18
	public float HitTime; // 0x1C
	public float FireInterval; // 0x20

	// Methods

	// RVA: 0x16E00FC Offset: 0x16E00FC VA: 0x16E00FC
	public GEvent Reset(bool needShow, int pelletCount, int headShotCount, float hitTime, float fireInterval) { }

	// RVA: 0x16E0300 Offset: 0x16E0300 VA: 0x16E0300
	public void Copy(AccumulateDamageEvent damageEvent) { }

	// RVA: 0x16E02F8 Offset: 0x16E02F8 VA: 0x16E02F8
	public void .ctor() { }
}
