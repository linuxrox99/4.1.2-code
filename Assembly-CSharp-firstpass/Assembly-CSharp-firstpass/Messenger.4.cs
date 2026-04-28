using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003B RID: 59
public static class Messenger<Type1, Type2, Type3>
{
	// Token: 0x0600023A RID: 570 RVA: 0x0000CA88 File Offset: 0x0000AC88
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x0600023B RID: 571 RVA: 0x0000CAAC File Offset: 0x0000ACAC
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0000CAD0 File Offset: 0x0000ACD0
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2, Type3> callback = @delegate as Callback<Type1, Type2, Type3>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2, ref Argument3);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2, Type3>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2, ref Argument3);
				}
			}
		}
		return flag;
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3)
	{
		return Messenger<Type1, Type2, Type3>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, ref Argument3, false);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000CBD4 File Offset: 0x0000ADD4
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2, Type3> callback = (Callback<Type1, Type2, Type3>)obj;
				callback(ref Argument1, ref Argument2, ref Argument3);
			}
			flag = true;
		}
		return flag;
	}
}
