using System;
using System.Collections.Generic;
using System.Reflection;
using EB.Sequence.Runtime;
using EB.Sequence.Serialization;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x020000DE RID: 222
	public class Component : MonoBehaviour
	{
		// Token: 0x060006DC RID: 1756 RVA: 0x000233B8 File Offset: 0x000215B8
		public EB.Sequence.Serialization.Node FindById(int id)
		{
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				if (node.id == id)
				{
					return node;
				}
			}
			return null;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00023430 File Offset: 0x00021630
		public void Clear()
		{
			this.Nodes.Clear();
			this.Links.Clear();
			this.NextId = 1;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00023450 File Offset: 0x00021650
		public EB.Sequence.Serialization.Node AddNode(Type type, bool addToNodes = true)
		{
			EB.Sequence.Serialization.Node node = Utils.CreateSerializationNode(type, this.NextId++);
			if (addToNodes)
			{
				this.Nodes.Add(node);
			}
			return node;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00023488 File Offset: 0x00021688
		public EB.Sequence.Serialization.Node AddNode(EB.Sequence.Serialization.Node node)
		{
			node.id = this.NextId++;
			this.Nodes.Add(node);
			return node;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x000234BC File Offset: 0x000216BC
		public void RemoveNode(int nodeId)
		{
			EB.Sequence.Serialization.Node node = this.FindById(nodeId);
			if (node != null)
			{
				this.Nodes.Remove(node);
				this.Links.RemoveAll(new Predicate<Link>(new Component.LinkFinder(nodeId).Find));
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00023504 File Offset: 0x00021704
		public void OnDestroy()
		{
			this.EndSequence();
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002350C File Offset: 0x0002170C
		public Link AddLink(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			if (Utils.ValidateLink(outNode, outName, inNode, inName) == Utils.ValidateLinkResult.Ok)
			{
				return this.AddLink(outNode.id, outName, inNode.id, inName);
			}
			return null;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00023540 File Offset: 0x00021740
		private Link AddLink(int outId, string outName, int inId, string inName)
		{
			if (this.FindLink(outId, outName, inId, inName) != null)
			{
				return null;
			}
			Link link = new Link();
			link.outId = outId;
			link.outName = outName;
			link.inId = inId;
			link.inName = inName;
			this.Links.Add(link);
			return link;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00023590 File Offset: 0x00021790
		public Link FindLink(int outId, string outName, int inId, string inName)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == outId && link.inId == inId && link.outName == outName && link.inName == inName)
				{
					return link;
				}
			}
			return null;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00023634 File Offset: 0x00021834
		public void RmvLink(Link link)
		{
			this.Links.Remove(link);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00023644 File Offset: 0x00021844
		private static string GoName(GameObject go)
		{
			return (!(go != null)) ? "null" : go.name;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00023664 File Offset: 0x00021864
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EB.Sequence.Runtime.Event.Activate(instigator, target, eventType);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00023670 File Offset: 0x00021870
		public void AddToUpdate(Operation node)
		{
			if (!this._activeOperations.Contains(node))
			{
				this._activeOperations.Add(node);
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00023690 File Offset: 0x00021890
		public void VariableChanged(Variable variable)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == variable.Id)
				{
					EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
					if (node != null)
					{
						node.OnInputChanged();
					}
				}
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0002371C File Offset: 0x0002191C
		public EB.Sequence.Runtime.Node GetNode(int id)
		{
			EB.Sequence.Runtime.Node node;
			if (this._allNodes.TryGetValue(id, out node))
			{
				return node;
			}
			return null;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00023740 File Offset: 0x00021940
		protected void Update()
		{
			if (this._activeOperations.Count > 0)
			{
				for (int i = 0; i < this._activeOperations.Count; i++)
				{
					Operation operation = this._activeOperations[i];
					if (!operation.Update())
					{
						this._removeList.Add(operation);
					}
				}
				if (this._removeList.Count > 0)
				{
					foreach (Operation operation2 in this._removeList)
					{
						operation2.IsActive = false;
						this._activeOperations.Remove(operation2);
					}
					this._removeList.Clear();
				}
			}
			if (this._kill)
			{
				this.EndSequence();
				this.DestroyMe();
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00023840 File Offset: 0x00021A40
		protected virtual void DestroyMe()
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00023850 File Offset: 0x00021A50
		public void KillSequence()
		{
			if (!this._kill)
			{
				this._kill = true;
				Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceKilled));
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0002388C File Offset: 0x00021A8C
		protected void AllocateNodes()
		{
			if (this._allNodes.Count > 0)
			{
				return;
			}
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				this._allNodes[node.id] = Utils.CreateRuntimeNode(node, this);
			}
			Component._numNodes += this._allNodes.Count;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002392C File Offset: 0x00021B2C
		public virtual void StartSequence()
		{
			if (this._dontDestroyOnLoad)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			this.AllocateNodes();
			this.LinkNodes();
			this.ActivateVariables();
			Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceStarted));
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0002397C File Offset: 0x00021B7C
		protected void ActivateVariables()
		{
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				if (node is Variable)
				{
					this.VariableChanged((Variable)node);
				}
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x000239F8 File Offset: 0x00021BF8
		protected void LinkNodes()
		{
			foreach (Link link in this.Links)
			{
				EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
				EB.Sequence.Runtime.Node node2 = this.GetNode(link.outId);
				if (node == null)
				{
					Debug.LogError(string.Concat(new object[] { "Invalid Link: inNode is null ", link.inId, " ", base.name }), new object[0]);
				}
				else if (node2 == null)
				{
					Debug.LogError(string.Concat(new object[] { "Invalid Link: outNode is null ", link.outId, " ", base.name }), new object[0]);
				}
				else
				{
					LinkFieldInfo linkFieldInfo = Utils.ParseField(link.inName);
					LinkFieldInfo linkFieldInfo2 = Utils.ParseField(link.outName);
					if (node2 is Variable && (link.outName == "Value" || link.outName == string.Empty))
					{
						FieldInfo field = node.GetType().GetField(linkFieldInfo.field);
						if (field != null)
						{
							if (field.FieldType.IsArray)
							{
								List<Variable> list = new List<Variable>();
								Variable[] array = (Variable[])field.GetValue(node);
								if (array != null)
								{
									foreach (Variable variable in array)
									{
										list.Add(variable);
									}
								}
								if (linkFieldInfo.index == -1)
								{
									list.Add((Variable)node2);
								}
								else
								{
									while (list.Count <= linkFieldInfo.index)
									{
										list.Add(Variable.Null);
									}
									list[linkFieldInfo.index] = (Variable)node2;
								}
								field.SetValue(node, list.ToArray());
							}
							else
							{
								field.SetValue(node, node2);
							}
						}
						else
						{
							Debug.LogWarning("Failed to find variable link: " + link.inName, new object[0]);
						}
					}
					else
					{
						FieldInfo field2 = node2.GetType().GetField(linkFieldInfo2.field);
						if (field2 != null)
						{
							Trigger trigger2;
							if (field2.FieldType.IsArray)
							{
								List<Trigger> list2 = new List<Trigger>();
								Trigger[] array3 = (Trigger[])field2.GetValue(node2);
								if (array3 != null)
								{
									foreach (Trigger trigger in array3)
									{
										list2.Add(trigger);
									}
								}
								if (linkFieldInfo2.index == -1)
								{
									trigger2 = new Trigger();
									list2.Add(trigger2);
								}
								else
								{
									while (list2.Count <= linkFieldInfo2.index)
									{
										list2.Add(new Trigger());
									}
									trigger2 = list2[linkFieldInfo2.index];
								}
								field2.SetValue(node2, list2.ToArray());
							}
							else
							{
								trigger2 = (Trigger)field2.GetValue(node2);
							}
							MethodInfo method = node.GetType().GetMethod(link.inName);
							if (method != null)
							{
								Delegate @delegate = Delegate.CreateDelegate(typeof(EB.Action), node, method, false);
								if (@delegate != null)
								{
									trigger2.trigger += (EB.Action)@delegate;
								}
								else
								{
									Debug.LogError("Failed to create delegate for function {0} on type {1}", new object[]
									{
										link.inName,
										node.GetType()
									});
								}
							}
							else
							{
								Debug.LogError("Failed to get methodInfo for function {0} on type {1}", new object[]
								{
									link.inName,
									node.GetType()
								});
							}
						}
						else
						{
							Debug.LogWarning("Failed to find link: " + link.outName, new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00023E04 File Offset: 0x00022004
		public virtual void EndSequence()
		{
			Component._numNodes -= this._allNodes.Count;
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				node.Dispose();
			}
			this._allNodes.Clear();
			this._activeOperations.Clear();
		}

		// Token: 0x0400042D RID: 1069
		[HideInInspector]
		public int NextId = 1;

		// Token: 0x0400042E RID: 1070
		public List<EB.Sequence.Serialization.Node> Nodes = new List<EB.Sequence.Serialization.Node>();

		// Token: 0x0400042F RID: 1071
		public List<Link> Links = new List<Link>();

		// Token: 0x04000430 RID: 1072
		public bool _dontDestroyOnLoad = true;

		// Token: 0x04000431 RID: 1073
		protected List<Operation> _activeOperations = new List<Operation>();

		// Token: 0x04000432 RID: 1074
		protected Dictionary<int, EB.Sequence.Runtime.Node> _allNodes = new Dictionary<int, EB.Sequence.Runtime.Node>();

		// Token: 0x04000433 RID: 1075
		private List<Operation> _removeList = new List<Operation>();

		// Token: 0x04000434 RID: 1076
		private bool _kill;

		// Token: 0x04000435 RID: 1077
		private static int _numNodes;

		// Token: 0x020000DF RID: 223
		private class LinkFinder
		{
			// Token: 0x060006F3 RID: 1779 RVA: 0x00023E9C File Offset: 0x0002209C
			public LinkFinder(int id)
			{
				this._id = id;
			}

			// Token: 0x060006F4 RID: 1780 RVA: 0x00023EAC File Offset: 0x000220AC
			public bool Find(Link link)
			{
				return link.inId == this._id || link.outId == this._id;
			}

			// Token: 0x04000436 RID: 1078
			private int _id;
		}
	}
}
