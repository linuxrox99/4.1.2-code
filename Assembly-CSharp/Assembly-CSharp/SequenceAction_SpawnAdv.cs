using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000104 RID: 260
[MenuItem(Path = "Actions/Spawn Adv")]
public class SequenceAction_SpawnAdv : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000666 RID: 1638 RVA: 0x00027958 File Offset: 0x00025B58
	[Entry]
	public void Spawn()
	{
		global::EB.Debug.Log("Type: " + this.Transform.GetType(), new object[0]);
		GameObject[] transforms = this.GetTransforms();
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			throw new global::EB.Sequence.Runtime.Exception(this, "Invalid Prefab");
		}
		foreach (GameObject gameObject in transforms)
		{
			for (int j = 0; j < this.Count; j++)
			{
				GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position, gameObject.transform.rotation) as GameObject;
				if (gameObject2 != null)
				{
					this.Spawned.Value = gameObject2;
				}
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x00027A30 File Offset: 0x00025C30
	private GameObject GetPrefab()
	{
		if (!this.Prefab.IsNull)
		{
			return this.Prefab.Value as GameObject;
		}
		return null;
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x00027A60 File Offset: 0x00025C60
	private GameObject[] GetTransforms()
	{
		List<GameObject> list = new List<GameObject>();
		foreach (Variable variable in this.Transform)
		{
			GameObject[] objectList = Utils.GetObjectList<GameObject>(variable.Value);
			foreach (GameObject gameObject in objectList)
			{
				list.Add(gameObject);
			}
		}
		return list.ToArray();
	}

	// Token: 0x040005F2 RID: 1522
	[Property]
	public int Count = 1;

	// Token: 0x040005F3 RID: 1523
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable[] Transform = new Variable[0];

	// Token: 0x040005F4 RID: 1524
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Prefab = Variable.Null;

	// Token: 0x040005F5 RID: 1525
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x040005F6 RID: 1526
	[Trigger]
	public Trigger Finished = new Trigger();
}
