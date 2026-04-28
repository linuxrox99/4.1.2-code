using System;
using System.Collections;
using EB.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x0200005F RID: 95
	public static class Debug
	{
		// Token: 0x0600038E RID: 910 RVA: 0x00011340 File Offset: 0x0000F540
		public static string Format(object message, params object[] args)
		{
			if (args.Length == 0)
			{
				return message.ToString();
			}
			return string.Format(Debug._provider, message.ToString(), args);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00011370 File Offset: 0x0000F570
		public static void LogIf(bool condition, object message, params object[] args)
		{
			if (condition)
			{
				Debug.Log(message, args);
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00011380 File Offset: 0x0000F580
		public static void Log(object message, params object[] args)
		{
			try
			{
				string text = Debug.Format(message, args);
				Debug.Log(text);
				DebugFileReport.PushToLogFile(text, DebugFileReport.Type.Log);
			}
			catch
			{
			}
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " I:" + Debug.Format(message, args));
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00011424 File Offset: 0x0000F624
		public static void LogWarning(object message, params object[] args)
		{
			try
			{
				string text = Debug.Format(message, args);
				Debug.LogWarning(text);
				DebugFileReport.PushToLogFile(text, DebugFileReport.Type.Warning);
			}
			catch
			{
			}
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " W:" + Debug.Format(message, args));
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000114C8 File Offset: 0x0000F6C8
		public static void LogError(object message, params object[] args)
		{
			try
			{
				string text = Debug.Format(message, args);
				Debug.LogError(text);
				DebugFileReport.PushToLogFile(text, DebugFileReport.Type.Error);
			}
			catch
			{
			}
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(DateTime.UtcNow.ToString() + " E:" + Debug.Format(message, args));
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001156C File Offset: 0x0000F76C
		public static void Dump(Hashtable table)
		{
			ArrayList arrayList = new ArrayList();
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				foreach (object obj in Debug._buffer)
				{
					string text = (string)obj;
					arrayList.Add(text);
				}
			}
			table["log"] = arrayList;
		}

		// Token: 0x040001F0 RID: 496
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x040001F1 RID: 497
		private static Debug.FormatProvider _provider = new Debug.FormatProvider();

		// Token: 0x02000060 RID: 96
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x06000395 RID: 917 RVA: 0x00011628 File Offset: 0x0000F828
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x06000396 RID: 918 RVA: 0x0001162C File Offset: 0x0000F82C
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
					if (arg is ICollection)
					{
						text = JSON.Stringify(arg) ?? text;
					}
				}
				else
				{
					text = "null";
				}
				return text;
			}
		}
	}
}
