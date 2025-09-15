using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba1systemPO;

public record class ProcessData
{
	public int ID;
	public string ProcessName = String.Empty;
	public Int64 Memory;
	public int Priority;
	public List<ThreadData> Threads = new();
	public string UserName = String.Empty;
	public string GetFormattedMemory()
	{
		if (Memory < 1_024)
			return Memory + " B";
		if (Memory < 1_024 * 1_024)
			return Memory / 1024 + " KB";
		if (Memory < 1_024 * 1_024 * 1_024)
			return Memory / 1024 / 1024 + " MB";

		if (Memory < (long)1_024 * 1_024 * 1_024 * 1_024)
			return $"{(Memory / 1024 / 1024 / 1024):F2} + GB";

		return Memory.ToString() + " B";
	}
}
