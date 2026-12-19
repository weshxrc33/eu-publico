// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FMetropolisMessageData // TypeDefIndex: 26651
{

	// Fields
	public string NickName; // 0x10
	public IJMOAKEGACF Faction; // 0x18
	public uint HeadPic; // 0x1C
	public string TimeStr; // 0x20
	public string Message; // 0x28
	public FMetropolisMessageData.EStyle Style; // 0x30

	// Methods

	// RVA: 0x4AF2624 Offset: 0x4AF2624 VA: 0x4AF2624
	public void Clear() { }

	// RVA: 0x4AF26D8 Offset: 0x4AF26D8 VA: 0x4AF26D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EStyle // TypeDefIndex: 26650
{

	// Fields
	public int value__; // 0x0
	public const FMetropolisMessageData.EStyle Chat = 0;
	public const FMetropolisMessageData.EStyle System = 1;
	public const FMetropolisMessageData.EStyle Self = 2;
}
