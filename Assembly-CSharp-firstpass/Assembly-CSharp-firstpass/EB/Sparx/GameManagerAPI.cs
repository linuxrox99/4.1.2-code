using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000132 RID: 306
	public class GameManagerAPI : IDisposable
	{
		// Token: 0x060008AA RID: 2218 RVA: 0x00029FD0 File Offset: 0x000281D0
		public GameManagerAPI(EndPoint api)
		{
			this._api = api;
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00029FEC File Offset: 0x000281EC
		public void DisconnectEndPoints()
		{
			Coroutines.NextFrame(delegate
			{
				foreach (KeyValuePair<string, EndPoint> keyValuePair in this._masterServerEndpoints)
				{
					keyValuePair.Value.Dispose();
				}
				this._masterServerEndpoints.Clear();
			});
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0002A000 File Offset: 0x00028200
		private EndPoint GetEndPoint(MasterServer server)
		{
			EndPoint endPoint;
			if (this._masterServerEndpoints.TryGetValue(server.EndPoint, out endPoint))
			{
				return endPoint;
			}
			endPoint = server.CreateEndPoint();
			this._masterServerEndpoints.Add(server.EndPoint, endPoint);
			return endPoint;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0002A044 File Offset: 0x00028244
		public MasterServer[] ParseMasterServers(ArrayList arrayList)
		{
			List<MasterServer> list = new List<MasterServer>();
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					list.Add(new MasterServer(obj));
				}
			}
			return list.ToArray();
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0002A0C0 File Offset: 0x000282C0
		public void GetMasterServers(Action<string, MasterServer[]> callback)
		{
			Request request = this._api.Get("/master/list");
			this._api.Service(request, delegate(Response r)
			{
				if (r.sucessful)
				{
					callback(null, this.ParseMasterServers(r.arrayList));
				}
				else
				{
					callback(r.localizedError, null);
				}
			});
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0002A10C File Offset: 0x0002830C
		public void PingMasterServer(MasterServer server, Action<string, MasterServer> callback)
		{
			QosProbe qosProbe = new QosProbe(4, 2000, 128, server.Hostname, server.PingPort);
			qosProbe.OnComplete += delegate
			{
				Debug.Log("Probes complete " + qosProbe.AvgPing, new object[0]);
				server.Ping = qosProbe.AvgPing;
				if (qosProbe.Data != null && qosProbe.Data.Length > 0)
				{
					try
					{
						string @string = Encoding.GetString(qosProbe.Data);
						object obj2 = JSON.Parse(@string);
						server.GameCount = Dot.Integer("g", obj2, 0);
						server.PlayerCount = Dot.Integer("p", obj2, 0);
					}
					catch
					{
					}
				}
				callback(null, server);
				qosProbe.Dispose();
			};
			qosProbe.OnError += delegate(string obj)
			{
				callback(obj, server);
				qosProbe.Dispose();
			};
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0002A188 File Offset: 0x00028388
		public void JoinGame(MasterServer server, long gameId, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("joinGame", new ArrayList { gameId, playerAttributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0002A1E0 File Offset: 0x000283E0
		public void FindPrivateGame(string name, Action<string, Hashtable> callback)
		{
			Request request = this._api.Post("/push/key-get");
			request.AddData("key", name);
			this._api.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null, result.hashtable);
				}
				else
				{
					callback(result.localizedError, null);
				}
			});
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0002A230 File Offset: 0x00028430
		public void ResetServer(MasterServer server, int maxPlayers, Hashtable attributes, Hashtable playerAttributes, string privateKey, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("resetServer", new ArrayList
			{
				new Hashtable
				{
					{ "max_players", maxPlayers },
					{ "attributes", attributes },
					{ "private", privateKey }
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0002A2B4 File Offset: 0x000284B4
		public void ListGames(MasterServer server, Hashtable attributes, Action<string, MasterServerGame[]> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("listGames", new ArrayList { attributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					Debug.LogError("List Games Error:" + err, new object[0]);
					callback(err, null);
					return;
				}
				List<MasterServerGame> list = new List<MasterServerGame>();
				ArrayList arrayList = (ArrayList)obj;
				foreach (object obj2 in arrayList)
				{
					list.Add(new MasterServerGame(obj2));
				}
				callback(null, list.ToArray());
			});
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0002A2FC File Offset: 0x000284FC
		public void FindGame(MasterServer server, Hashtable queryAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("find", new ArrayList { queryAttributes, playerAttributes }, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0002A350 File Offset: 0x00028550
		public void FindOrCreateGame(MasterServer server, Hashtable queryAttributes, int maxPlayers, Hashtable resetAttributes, Hashtable playerAttributes, Action<string, object> callback)
		{
			EndPoint endPoint = this.GetEndPoint(server);
			endPoint.RPC("findOrCreate", new ArrayList
			{
				queryAttributes,
				new Hashtable
				{
					{ "max_players", maxPlayers },
					{ "attributes", resetAttributes }
				},
				playerAttributes
			}, delegate(string err, object obj)
			{
				if (!string.IsNullOrEmpty(err))
				{
					callback(err, null);
					return;
				}
				callback(null, obj);
			});
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0002A3D0 File Offset: 0x000285D0
		public void Dispose()
		{
			foreach (EndPoint endPoint in this._masterServerEndpoints.Values)
			{
				endPoint.Dispose();
			}
			this._masterServerEndpoints.Clear();
		}

		// Token: 0x0400056B RID: 1387
		private EndPoint _api;

		// Token: 0x0400056C RID: 1388
		private Dictionary<string, EndPoint> _masterServerEndpoints = new Dictionary<string, EndPoint>();
	}
}
