// Dll : Assembly-CSharp.dll
// Namespace: UMA.Simple
public class SlotOverlayHashPair // TypeDefIndex: 1193
{

	// Fields
	public int SlotHash; // 0x10
	public int OverlayHash; // 0x14
	public bool NullOverlay; // 0x18
	private static List<SlotOverlayHashPair> s_SharedList; // 0x0

	// Methods

	// RVA: 0x1BDBC20 Offset: 0x1BDBC20 VA: 0x1BDBC20
	public void .ctor(int s, int o, bool n) { }

	// RVA: 0x1BDBC60 Offset: 0x1BDBC60 VA: 0x1BDBC60
	public static List<SlotOverlayHashPair> GetSharedList(bool clear = true) { }
}
