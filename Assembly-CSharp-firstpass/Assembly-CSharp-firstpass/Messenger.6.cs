using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003D RID: 61
public static class Messenger<Type1, Type2, Type3, Type4, Type5>
{
	// Token: 0x06000244 RID: 580 RVA: 0x0000CE30 File Offset: 0x0000B030
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4, Type5> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000245 RID: 581 RVA: 0x0000CE54 File Offset: 0x0000B054
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4, Type5> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x0000CE78 File Offset: 0x0000B078
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, ref Type5 Argument5, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2, Type3, Type4, Type5> callback = @delegate as Callback<Type1, Type2, Type3, Type4, Type5>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2, Type3, Type4, Type5>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000247 RID: 583 RVA: 0x0000CF74 File Offset: 0x0000B174
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, ref Type5 Argument5)
	{
		return Messenger<Type1, Type2, Type3, Type4, Type5>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5, false);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x0000CF94 File Offset: 0x0000B194
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, ref Type5 Argument5)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2, Type3, Type4, Type5> callback = (Callback<Type1, Type2, Type3, Type4, Type5>)obj;
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5);
			}
			flag = true;
		}
		return flag;
	}
}
