using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000CD RID: 205
	public static class TcpClientFactory
	{
		// Token: 0x06000625 RID: 1573 RVA: 0x0001F414 File Offset: 0x0001D614
		public static ITcpClient Create(bool secure)
		{
			return new TcpClientBouncy(secure);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001F41C File Offset: 0x0001D61C
		public static void AddCertificate(byte[] data)
		{
			TcpClientBouncy.AddCertificate(data);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001F424 File Offset: 0x0001D624
		public static void LoadCertStore(string path)
		{
			foreach (TextAsset textAsset in Assets.LoadAll(path, typeof(TextAsset)))
			{
				string[] array2 = textAsset.text.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
				List<byte> list = new List<byte>();
				foreach (string text in array2)
				{
					if (!text.StartsWith("-----"))
					{
						list.AddRange(Encoding.FromBase64String(text.Trim()));
					}
				}
				TcpClientFactory.AddCertificate(list.ToArray());
				Assets.Unload(textAsset);
			}
		}
	}
}
