using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000103 RID: 259
[MenuItem(Path = "Actions/Spawn")]
public class SequenceAction_Spawn : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000663 RID: 1635 RVA: 0x00027730 File Offset: 0x00025930
	[Entry]
	public void Spawn()
	{
		GameObject prefab = this.GetPrefab();
		if (prefab == null)
		{
			global::EB.Debug.LogError(string.Concat(new object[]
			{
				"Invalid prefab on node ",
				base.Id,
				" parent: ",
				base.Parent.name
			}), new object[0]);
			return;
		}
		bool flag = this.locatorTarget != null && this.locatorTarget != string.Empty;
		GameObject gameObject = null;
		if (flag)
		{
			gameObject = GameObject.Find(this.locatorTarget);
			if (gameObject == null)
			{
				global::EB.Debug.Log("Creating new GameObject: " + this.locatorTarget, new object[0]);
				gameObject = new GameObject(this.locatorTarget);
			}
		}
		if (gameObject != null)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position + new Vector3(this.X, this.Y, this.Z), gameObject.transform.rotation) as GameObject;
			gameObject2.hideFlags = HideFlags.DontSave;
			gameObject2.transform.parent = gameObject.transform;
			if (this._useXYZLocally)
			{
				gameObject2.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			}
			this.Spawned.Value = gameObject2;
		}
		else if (!flag)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
			gameObject3.transform.localPosition = new Vector3(this.X, this.Y, this.Z);
			this.Spawned.Value = gameObject3;
		}
		else
		{
			global::EB.Debug.LogError("Cannot find a suitable locator for spawning Object " + prefab.name, new object[0]);
		}
		this.Finished.Invoke();
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x00027908 File Offset: 0x00025B08
	private GameObject GetPrefab()
	{
		return this.Prefab;
	}

	// Token: 0x040005EA RID: 1514
	[Property]
	public GameObject Prefab;

	// Token: 0x040005EB RID: 1515
	[Property]
	public string locatorTarget;

	// Token: 0x040005EC RID: 1516
	[Property]
	public float X;

	// Token: 0x040005ED RID: 1517
	[Property]
	public float Y;

	// Token: 0x040005EE RID: 1518
	[Property]
	public float Z;

	// Token: 0x040005EF RID: 1519
	[Property]
	public bool _useXYZLocally;

	// Token: 0x040005F0 RID: 1520
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x040005F1 RID: 1521
	[Trigger]
	public Trigger Finished = new Trigger();
}
