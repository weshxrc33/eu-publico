// Dll : System.dll
// Namespace: System.Net.NetworkInformation
internal class AixNetworkInterfaceAPI : UnixNetworkInterfaceAPI // TypeDefIndex: 43350
{

	// Methods

	// RVA: 0x8CC3400 Offset: 0x8CC3400 VA: 0x8CC3400
	public static extern int socket(AixAddressFamily family, int type, int protocol) { }

	// RVA: 0x8CC34A4 Offset: 0x8CC34A4 VA: 0x8CC34A4
	public static extern int close(int fd) { }

	// RVA: 0x8CC3534 Offset: 0x8CC3534 VA: 0x8CC3534
	public static extern int ioctl(int fd, AixIoctlRequest request, ref int arg) { }

	// RVA: 0x8CC35D8 Offset: 0x8CC35D8 VA: 0x8CC35D8
	public static extern int ioctl(int fd, AixIoctlRequest request, ref ifconf arg) { }

	// RVA: 0x8CC367C Offset: 0x8CC367C VA: 0x8CC367C
	public static extern int ioctl(int fd, AixIoctlRequest request, ref ifreq_flags arg) { }

	// RVA: 0x8CC3720 Offset: 0x8CC3720 VA: 0x8CC3720
	public static extern int ioctl(int fd, AixIoctlRequest request, ref ifreq_mtu arg) { }

	// RVA: 0x8CC37C4 Offset: 0x8CC37C4 VA: 0x8CC37C4
	private static void ByteArrayCopy(byte* dst, byte* src, int elements) { }

	// RVA: 0x8CC3848 Offset: 0x8CC3848 VA: 0x8CC3848 Slot: 4
	public override NetworkInterface[] GetAllNetworkInterfaces() { }

	// RVA: 0x8CC4DB4 Offset: 0x8CC4DB4 VA: 0x8CC4DB4
	public void .ctor() { }
}
