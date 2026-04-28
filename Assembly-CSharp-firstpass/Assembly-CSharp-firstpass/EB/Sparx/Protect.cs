using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001BE RID: 446
	public static class Protect
	{
		// Token: 0x06000DDE RID: 3550 RVA: 0x0003A2FC File Offset: 0x000384FC
		public static IEnumerator CalculateSha1(Action<string> cb)
		{
			if (!string.IsNullOrEmpty(Protect._sha1))
			{
				cb(Protect._sha1);
				yield break;
			}
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[] { '!' })[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateSHA1SignatureFromAPK(jarPath, delegate(string sha1)
			{
				Protect._sha1 = sha1;
			}));
			cb(Protect._sha1);
			yield break;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003A320 File Offset: 0x00038520
		public static IEnumerator CalculateHmac(string salt, Action<string> cb)
		{
			string chal = string.Empty;
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[] { '!' })[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateHMACSignatureFromAPK(jarPath, salt, delegate(string hmac)
			{
				chal = hmac;
			}));
			cb(chal);
			yield break;
		}

		// Token: 0x040007B7 RID: 1975
		private static string _sha1 = string.Empty;
	}
}
