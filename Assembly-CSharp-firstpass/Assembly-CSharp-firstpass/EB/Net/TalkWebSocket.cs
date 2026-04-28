using System;
using System.Collections;
using System.IO;

namespace EB.Net
{
	// Token: 0x020000D4 RID: 212
	public class TalkWebSocket : WebSocket
	{
		// Token: 0x06000659 RID: 1625 RVA: 0x00020460 File Offset: 0x0001E660
		public TalkWebSocket()
		{
			this._nextId = 1;
			base.OnMessage += this.MessageHandler;
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x0600065A RID: 1626 RVA: 0x00020498 File Offset: 0x0001E698
		// (remove) Token: 0x0600065B RID: 1627 RVA: 0x000204B4 File Offset: 0x0001E6B4
		public event Action<string, ArrayList, Action<string, object>> OnRPC;

		// Token: 0x0600065C RID: 1628 RVA: 0x000204D0 File Offset: 0x0001E6D0
		public override void Dispose()
		{
			base.Dispose();
			this._callbacks.Clear();
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x000204E4 File Offset: 0x0001E6E4
		public void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			int num = 0;
			Hashtable callbacks = this._callbacks;
			lock (callbacks)
			{
				num = this._nextId++;
				this._callbacks[num] = callback;
			}
			this.SendMsg(new object[] { 0, num, name, args });
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00020574 File Offset: 0x0001E774
		protected override void Error(string error)
		{
			Hashtable callbacks = this._callbacks;
			Hashtable callbacks2;
			lock (callbacks)
			{
				callbacks2 = this._callbacks;
				this._callbacks = new Hashtable();
			}
			foreach (object obj in callbacks2)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log("Doing Error Callbacks", new object[0]);
				Action<string, object> action = (Action<string, object>)dictionaryEntry.Value;
				action(error, null);
			}
			base.Error(error);
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0002064C File Offset: 0x0001E84C
		private void MessageHandler(string message)
		{
			try
			{
				object obj = JSON.Parse(message);
				if (obj is ArrayList)
				{
					ArrayList arrayList = obj as ArrayList;
					if (arrayList.Count != 4)
					{
						throw new IOException("Invalid message: " + message);
					}
					Debug.Log("<-N " + message, new object[0]);
					int num = (int)((double)arrayList[0]);
					int id = (int)((double)arrayList[1]);
					if (num == 0)
					{
						string text = arrayList[2] as string;
						ArrayList arrayList2 = arrayList[3] as ArrayList;
						Action<string, object> action = delegate(string error, object result)
						{
							this.SendMsg(new object[] { 1, id, error, result });
						};
						if (this.OnRPC != null)
						{
							this.OnRPC(text, arrayList2, action);
						}
						else
						{
							action("no handler for rpc", null);
						}
					}
					else
					{
						if (num != 1)
						{
							throw new IOException("Unknown message type " + num);
						}
						object obj2 = arrayList[2];
						string text2 = ((obj2 == null) ? null : obj2.ToString());
						object obj3 = arrayList[3];
						object obj4 = null;
						Hashtable callbacks = this._callbacks;
						lock (callbacks)
						{
							obj4 = this._callbacks[id];
							this._callbacks.Remove(id);
						}
						if (obj4 != null)
						{
							((Action<string, object>)obj4)(text2, obj3);
						}
						else
						{
							Debug.LogError("Callback missing for id " + id, new object[0]);
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.Error("wstalk exception: " + ex);
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00020860 File Offset: 0x0001EA60
		private void SendMsg(object data)
		{
			string text = JSON.Stringify(data);
			Debug.Log("->N " + text, new object[0]);
			base.SendUTF8(text);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x00020894 File Offset: 0x0001EA94
		protected override void DidClose(WebSocket.Impl impl)
		{
			base.DidClose(impl);
			ArrayList arrayList = new ArrayList();
			Hashtable callbacks = this._callbacks;
			lock (callbacks)
			{
				foreach (object obj in this._callbacks.Values)
				{
					arrayList.Add(obj);
				}
				this._callbacks.Clear();
			}
			foreach (object obj2 in arrayList)
			{
				Action<string, object> action = (Action<string, object>)obj2;
				if (action != null)
				{
					action("Lost connection", null);
				}
			}
		}

		// Token: 0x040003D1 RID: 977
		private const int TYPE_CALL = 0;

		// Token: 0x040003D2 RID: 978
		private const int TYPE_RESULT = 1;

		// Token: 0x040003D3 RID: 979
		private int _nextId;

		// Token: 0x040003D4 RID: 980
		private Hashtable _callbacks = new Hashtable();
	}
}
