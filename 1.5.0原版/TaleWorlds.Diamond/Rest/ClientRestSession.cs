using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TaleWorlds.Library;
using TaleWorlds.Library.Http;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000039 RID: 57
	public class ClientRestSession : IClientSession
	{
		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000143 RID: 323 RVA: 0x00003F50 File Offset: 0x00002150
		// (remove) Token: 0x06000144 RID: 324 RVA: 0x00003F88 File Offset: 0x00002188
		public event MessageHandledDelegate MessageReceived;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000145 RID: 325 RVA: 0x00003FC0 File Offset: 0x000021C0
		// (remove) Token: 0x06000146 RID: 326 RVA: 0x00003FF8 File Offset: 0x000021F8
		public event ConnectedDelegate Connected;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000147 RID: 327 RVA: 0x00004030 File Offset: 0x00002230
		// (remove) Token: 0x06000148 RID: 328 RVA: 0x00004068 File Offset: 0x00002268
		public event DisconnectedDelegate Disconnected;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000149 RID: 329 RVA: 0x000040A0 File Offset: 0x000022A0
		// (remove) Token: 0x0600014A RID: 330 RVA: 0x000040D8 File Offset: 0x000022D8
		public event OnCantConnectDelegate ConnectionFailed;

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000410D File Offset: 0x0000230D
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00004115 File Offset: 0x00002315
		public bool IsConnected { get; private set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000411E File Offset: 0x0000231E
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00004126 File Offset: 0x00002326
		public int AliveCheckInterval { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000412F File Offset: 0x0000232F
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00004137 File Offset: 0x00002337
		public int MaxConsecutiveFailuresBeforeDisconnect { get; set; } = 3;

		// Token: 0x06000151 RID: 337 RVA: 0x00004140 File Offset: 0x00002340
		public ClientRestSession(string address, IHttpDriver platformNetworkClient, int aliveCheckInterval)
		{
			this.AliveCheckInterval = aliveCheckInterval;
			this._sessionInitialized = false;
			this._platformNetworkClient = platformNetworkClient;
			this.ResetTimer();
			this._address = address;
			this._messageTaskQueue = new Queue<ClientRestSessionTask>();
			this._restDataJsonConverter = new RestDataJsonConverter();
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00004192 File Offset: 0x00002392
		private void ResetTimer()
		{
			this._timer = new Stopwatch();
			this._timer.Start();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x000041AC File Offset: 0x000023AC
		private void AssignRequestJob(ClientRestSessionTask requestMessageTask)
		{
			RestRequestMessage restRequestMessage = requestMessageTask.RestRequestMessage;
			bool flag = false;
			if (restRequestMessage is ConnectMessage)
			{
				if (!this.IsConnected)
				{
					flag = true;
				}
			}
			else if (restRequestMessage is DisconnectMessage)
			{
				if (this.IsConnected)
				{
					flag = true;
				}
			}
			else if (this.IsConnected)
			{
				flag = true;
			}
			if (flag)
			{
				this._currentMessageTask = requestMessageTask;
				this._currentMessageTask.SetRequestData(this._userCertificate, this._address, this._platformNetworkClient);
				return;
			}
			Debug.Print("Setting new request message as failed because can't assign it", 0, Debug.DebugColor.White, 17592186044416UL);
			requestMessageTask.SetFinishedAsFailed();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004238 File Offset: 0x00002438
		private void RemoveRequestJob()
		{
			this._lastRequestOperationTime = this._timer.ElapsedMilliseconds;
			string format = "[AliveChannel] Main-channel response complete ({0}) — alive timer reset at {1}ms.";
			RestRequestMessage restRequestMessage = this._currentMessageTask.RestRequestMessage;
			Debug.Print(string.Format(format, (restRequestMessage != null) ? restRequestMessage.TypeName : null, this._lastRequestOperationTime), 0, Debug.DebugColor.White, 17592186044416UL);
			this._currentMessageTask = null;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000429C File Offset: 0x0000249C
		void IClientSession.Tick()
		{
			this.TryAssignJob();
			if (this._currentMessageTask != null)
			{
				this._currentMessageTask.Tick();
				if (this._currentMessageTask.IsCompletelyFinished)
				{
					this.ProcessCompletedMessageTask(this._currentMessageTask);
					if (this._currentMessageTask != null && this._currentMessageTask.Finished)
					{
						this.RemoveRequestJob();
					}
				}
			}
			this.TryAssignAliveJob();
			if (this._aliveTask != null)
			{
				this._aliveTask.Tick();
				if (this._aliveTask.IsCompletelyFinished)
				{
					ClientRestSessionTask aliveTask = this._aliveTask;
					this._aliveTask = null;
					this.ProcessCompletedAliveTask(aliveTask);
				}
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00004334 File Offset: 0x00002534
		[return: TupleElementNames(new string[]
		{
			"result",
			"response"
		})]
		private ValueTuple<ClientRestSession.RequestResult, RestResponse> ClassifyRequestResult(ClientRestSessionTask task)
		{
			if (!task.Request.Successful)
			{
				return new ValueTuple<ClientRestSession.RequestResult, RestResponse>(ClientRestSession.RequestResult.TransientFailure, null);
			}
			string responseData = task.Request.ResponseData;
			if (string.IsNullOrEmpty(responseData))
			{
				return new ValueTuple<ClientRestSession.RequestResult, RestResponse>(ClientRestSession.RequestResult.TransientFailure, null);
			}
			RestResponse restResponse = JsonConvert.DeserializeObject<RestResponse>(responseData, new JsonConverter[]
			{
				this._restDataJsonConverter
			});
			if (restResponse.Successful)
			{
				return new ValueTuple<ClientRestSession.RequestResult, RestResponse>(ClientRestSession.RequestResult.Success, restResponse);
			}
			string successfulReason = restResponse.SuccessfulReason;
			if (ClientRestSession.IsSessionFatal(successfulReason))
			{
				return new ValueTuple<ClientRestSession.RequestResult, RestResponse>(ClientRestSession.RequestResult.SessionFatal, restResponse);
			}
			RestObjectRequestMessage restObjectRequestMessage;
			if (successfulReason == "HandlerFailed" && (restObjectRequestMessage = (task.RestRequestMessage as RestObjectRequestMessage)) != null && restObjectRequestMessage.MessageType == MessageType.Function)
			{
				return new ValueTuple<ClientRestSession.RequestResult, RestResponse>(ClientRestSession.RequestResult.HandlerRejected, restResponse);
			}
			return new ValueTuple<ClientRestSession.RequestResult, RestResponse>(ClientRestSession.RequestResult.TransientFailure, restResponse);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000043E4 File Offset: 0x000025E4
		private static bool IsSessionFatal(string reason)
		{
			if (string.IsNullOrEmpty(reason))
			{
				return false;
			}
			using (IEnumerator<string> enumerator = ClientRestSession.SessionFatalReasons.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == reason)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00004444 File Offset: 0x00002644
		private void ProcessCompletedMessageTask(ClientRestSessionTask task)
		{
			if (task.RestRequestMessage is ConnectMessage)
			{
				if (!task.Request.Successful)
				{
					Debug.Print("[Resilience] ConnectMessage HTTP transport failure.", 0, Debug.DebugColor.White, 17592186044416UL);
					task.SetFinishedAsFailed();
					this._userCertificate = null;
					this.ResetTimer();
					OnCantConnectDelegate connectionFailed = this.ConnectionFailed;
					if (connectionFailed == null)
					{
						return;
					}
					connectionFailed();
					return;
				}
				else
				{
					task.SetFinishedAsSuccessful(null);
					this.IsConnected = true;
					ConnectedDelegate connected = this.Connected;
					if (connected == null)
					{
						return;
					}
					connected();
					return;
				}
			}
			else
			{
				if (task.RestRequestMessage is DisconnectMessage)
				{
					task.SetFinishedAsSuccessful(null);
					this.OnDisconnected();
					return;
				}
				ValueTuple<ClientRestSession.RequestResult, RestResponse> valueTuple = this.ClassifyRequestResult(task);
				ClientRestSession.RequestResult item = valueTuple.Item1;
				RestResponse item2 = valueTuple.Item2;
				RestRequestMessage restRequestMessage = task.RestRequestMessage;
				string text = (restRequestMessage != null) ? restRequestMessage.TypeName : null;
				switch (item)
				{
				case ClientRestSession.RequestResult.Success:
					this._consecutiveFailures = 0;
					this._userCertificate = item2.UserCertificate;
					task.SetFinishedAsSuccessful(item2);
					this.DrainSessionMessages(item2);
					return;
				case ClientRestSession.RequestResult.SessionFatal:
					Debug.Print(string.Concat(new string[]
					{
						"[Resilience] Session-fatal (",
						(item2 != null) ? item2.SuccessfulReason : null,
						") for ",
						text,
						" — disconnecting."
					}), 0, Debug.DebugColor.White, 17592186044416UL);
					task.SetFinishedAsFailed(item2);
					this.OnDisconnected();
					return;
				case ClientRestSession.RequestResult.TransientFailure:
					if (task.Request.Successful && task.RetryCount < 1)
					{
						Debug.Print(string.Format("[Resilience] Retrying {0} (app retry {1}/{2}).", text, task.RetryCount + 1, 1), 0, Debug.DebugColor.White, 17592186044416UL);
						task.ResetForRetry();
						return;
					}
					task.SetFinishedAsFailed(item2);
					this._consecutiveFailures++;
					Debug.Print(string.Format("[Resilience] Consecutive failures: {0}/{1}", this._consecutiveFailures, this.MaxConsecutiveFailuresBeforeDisconnect) + string.Format(" — {0}, total HTTP attempts: {1}.", text, task.TotalHttpAttempts), 0, Debug.DebugColor.White, 17592186044416UL);
					if (this._consecutiveFailures >= this.MaxConsecutiveFailuresBeforeDisconnect)
					{
						Debug.Print("[Resilience] Threshold reached — disconnecting.", 0, Debug.DebugColor.White, 17592186044416UL);
						this.OnDisconnected();
					}
					return;
				case ClientRestSession.RequestResult.HandlerRejected:
					Debug.Print(string.Concat(new string[]
					{
						"[Resilience] Handler rejected ",
						text,
						" (",
						(item2 != null) ? item2.SuccessfulReason : null,
						") — caller will handle."
					}), 0, Debug.DebugColor.White, 17592186044416UL);
					task.SetFinishedAsFailed(item2);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x000046BC File Offset: 0x000028BC
		private void ProcessCompletedAliveTask(ClientRestSessionTask task)
		{
			ValueTuple<ClientRestSession.RequestResult, RestResponse> valueTuple = this.ClassifyRequestResult(task);
			ClientRestSession.RequestResult item = valueTuple.Item1;
			RestResponse item2 = valueTuple.Item2;
			switch (item)
			{
			case ClientRestSession.RequestResult.Success:
				this._consecutiveFailures = 0;
				this._userCertificate = item2.UserCertificate;
				if (item2.Polled)
				{
					this._lastRequestOperationTime = this._timer.ElapsedMilliseconds;
					Debug.Print(string.Format("[AliveChannel] Polled — timer reset. Messages: {0}.", item2.RemainingMessageCount), 0, Debug.DebugColor.White, 17592186044416UL);
				}
				else
				{
					Debug.Print("[AliveChannel] Polled=false (old server?) — timer not reset.", 0, Debug.DebugColor.White, 17592186044416UL);
				}
				this.DrainSessionMessages(item2);
				return;
			case ClientRestSession.RequestResult.SessionFatal:
				Debug.Print("[Resilience][AliveChannel] Session-fatal (" + ((item2 != null) ? item2.SuccessfulReason : null) + ") — disconnecting.", 0, Debug.DebugColor.White, 17592186044416UL);
				this.OnDisconnected();
				return;
			case ClientRestSession.RequestResult.TransientFailure:
			case ClientRestSession.RequestResult.HandlerRejected:
				this._consecutiveFailures++;
				Debug.Print(string.Format("[Resilience][AliveChannel] Transient failure — consecutive: {0}/{1}", this._consecutiveFailures, this.MaxConsecutiveFailuresBeforeDisconnect) + string.Format(", total HTTP attempts: {0}.", task.TotalHttpAttempts), 0, Debug.DebugColor.White, 17592186044416UL);
				if (this._consecutiveFailures >= this.MaxConsecutiveFailuresBeforeDisconnect)
				{
					Debug.Print("[Resilience][AliveChannel] Threshold reached — disconnecting.", 0, Debug.DebugColor.White, 17592186044416UL);
					this.OnDisconnected();
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000481C File Offset: 0x00002A1C
		private void DrainSessionMessages(RestResponse restResponse)
		{
			int num = 0;
			while (restResponse.RemainingMessageCount > 0)
			{
				RestResponseMessage restResponseMessage = restResponse.TryDequeueMessage();
				try
				{
					Message message = restResponseMessage.GetMessage();
					if (message != null)
					{
						this.HandleMessage(message);
						num++;
					}
				}
				catch (Exception ex)
				{
					Debug.Print("[SessionMessages] Failed to deliver session message (" + ex.Message + "); skipping.", 0, Debug.DebugColor.White, 17592186044416UL);
				}
			}
			if (num > 0)
			{
				Debug.Print(string.Format("[SessionMessages] Delivered {0} session message(s).", num), 0, Debug.DebugColor.White, 17592186044416UL);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000048B4 File Offset: 0x00002AB4
		private void OnDisconnected()
		{
			this.IsConnected = false;
			this.ClearMessageTaskQueueDueToDisconnect();
			this._sessionCredentials = null;
			this._sessionInitialized = false;
			this._userCertificate = null;
			this._aliveTask = null;
			this.ResetTimer();
			DisconnectedDelegate disconnected = this.Disconnected;
			if (disconnected == null)
			{
				return;
			}
			disconnected();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00004900 File Offset: 0x00002B00
		private void TryAssignJob()
		{
			if (this._currentMessageTask == null && this._messageTaskQueue.Count > 0)
			{
				ClientRestSessionTask requestMessageTask = this._messageTaskQueue.Dequeue();
				this.AssignRequestJob(requestMessageTask);
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00004938 File Offset: 0x00002B38
		private void TryAssignAliveJob()
		{
			if (this._aliveTask != null)
			{
				return;
			}
			if (!this.IsConnected)
			{
				return;
			}
			if (!this._sessionInitialized)
			{
				return;
			}
			if (this._userCertificate == null)
			{
				return;
			}
			long num = this._timer.ElapsedMilliseconds - this._lastRequestOperationTime;
			if (num > (long)this.AliveCheckInterval)
			{
				Debug.Print(string.Format("[AliveChannel] Firing AliveMessage — idle {0}ms > interval {1}ms. MainTask in-flight: {2}. Queue depth: {3}.", new object[]
				{
					num,
					this.AliveCheckInterval,
					this._currentMessageTask != null,
					this._messageTaskQueue.Count
				}), 0, Debug.DebugColor.White, 17592186044416UL);
				this._aliveTask = new ClientRestSessionTask(new AliveMessage(this._sessionCredentials), new CancellationTokenSource().Token, true);
				this._aliveTask.SetRequestData(this._userCertificate, this._address, this._platformNetworkClient);
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00004A24 File Offset: 0x00002C24
		private void ClearMessageTaskQueueDueToDisconnect()
		{
			foreach (ClientRestSessionTask clientRestSessionTask in this._messageTaskQueue)
			{
				clientRestSessionTask.SetFinishedAsFailed();
			}
			this._messageTaskQueue.Clear();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00004A80 File Offset: 0x00002C80
		public void Connect()
		{
			this.ResetTimer();
			this.SendMessage(new ConnectMessage());
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00004A93 File Offset: 0x00002C93
		public void Disconnect()
		{
			this._messageTaskQueue.Enqueue(new ClientRestSessionTask(new DisconnectMessage(), CancellationToken.None, false));
			this.ResetTimer();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00004AB6 File Offset: 0x00002CB6
		private void SendMessage(RestRequestMessage message)
		{
			this._messageTaskQueue.Enqueue(new ClientRestSessionTask(message, CancellationToken.None, true));
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00004AD0 File Offset: 0x00002CD0
		async Task<LoginResult> IClientSession.Login(LoginMessage message)
		{
			ClientRestSessionTask clientRestSessionTask = new ClientRestSessionTask(new RestObjectRequestMessage(null, message, MessageType.Login), CancellationToken.None, true);
			this._messageTaskQueue.Enqueue(clientRestSessionTask);
			await clientRestSessionTask.WaitUntilFinished();
			LoginResult result;
			if (!clientRestSessionTask.Successful && !clientRestSessionTask.Request.Successful)
			{
				result = new LoginResult(LoginErrorCode.LoginRequestFailed.ToString(), null);
			}
			else
			{
				RestFunctionResult functionResult = clientRestSessionTask.RestResponse.FunctionResult;
				LoginResult loginResult = null;
				if (functionResult != null)
				{
					loginResult = (LoginResult)functionResult.GetFunctionResult();
					if (clientRestSessionTask.Successful)
					{
						this._sessionCredentials = new SessionCredentials(loginResult.PeerId, loginResult.SessionKey);
						this._sessionInitialized = true;
					}
				}
				result = loginResult;
			}
			return result;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00004B1D File Offset: 0x00002D1D
		void IClientSession.SendMessage(Message message)
		{
			this.SendMessage(new RestObjectRequestMessage(this._sessionCredentials, message, MessageType.Message));
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004B34 File Offset: 0x00002D34
		async Task<CallResult> IClientSession.CallFunction<TResult>(Message message)
		{
			ClientRestSessionTask clientRestSessionTask = new ClientRestSessionTask(new RestObjectRequestMessage(this._sessionCredentials, message, MessageType.Function), CancellationToken.None, true);
			this._messageTaskQueue.Enqueue(clientRestSessionTask);
			await clientRestSessionTask.WaitUntilFinished();
			CallResult result;
			if (clientRestSessionTask.Successful)
			{
				RestFunctionResult functionResult = clientRestSessionTask.RestResponse.FunctionResult;
				result = new CallResult(true, (functionResult != null) ? functionResult.GetFunctionResult() : null, null);
			}
			else
			{
				RestResponse restResponse = clientRestSessionTask.RestResponse;
				string successfulReason = (restResponse != null) ? restResponse.SuccessfulReason : null;
				result = new CallResult(false, null, successfulReason);
			}
			return result;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00004B81 File Offset: 0x00002D81
		private void HandleMessage(Message message)
		{
			MessageHandledDelegate messageReceived = this.MessageReceived;
			if (messageReceived == null)
			{
				return;
			}
			messageReceived(message);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00004B94 File Offset: 0x00002D94
		async Task<bool> IClientSession.CheckConnection()
		{
			bool result;
			try
			{
				string url = this._address + "/Data/Ping";
				await this._platformNetworkClient.HttpGetString(url, false);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400006A RID: 106
		private readonly Queue<ClientRestSessionTask> _messageTaskQueue;

		// Token: 0x0400006B RID: 107
		private readonly string _address;

		// Token: 0x0400006C RID: 108
		private byte[] _userCertificate;

		// Token: 0x0400006D RID: 109
		private ClientRestSessionTask _currentMessageTask;

		// Token: 0x0400006E RID: 110
		private ClientRestSessionTask _aliveTask;

		// Token: 0x04000070 RID: 112
		private Stopwatch _timer;

		// Token: 0x04000071 RID: 113
		private long _lastRequestOperationTime;

		// Token: 0x04000072 RID: 114
		private bool _sessionInitialized;

		// Token: 0x04000073 RID: 115
		private SessionCredentials _sessionCredentials;

		// Token: 0x04000074 RID: 116
		private RestDataJsonConverter _restDataJsonConverter;

		// Token: 0x04000075 RID: 117
		private IHttpDriver _platformNetworkClient;

		// Token: 0x04000077 RID: 119
		private const int MaxMessageRetries = 1;

		// Token: 0x04000078 RID: 120
		private int _consecutiveFailures;

		// Token: 0x0400007A RID: 122
		private static readonly ReadOnlyCollection<string> SessionFatalReasons = new ReadOnlyCollection<string>(new string[]
		{
			"SessionNotFound",
			"InvalidCredentials",
			"InvalidCertificate",
			"UnknownMessageType",
			"FeatureNotSupported",
			"PeerTypeMismatch"
		});

		// Token: 0x02000055 RID: 85
		private enum RequestResult
		{
			// Token: 0x040000EA RID: 234
			Success,
			// Token: 0x040000EB RID: 235
			SessionFatal,
			// Token: 0x040000EC RID: 236
			TransientFailure,
			// Token: 0x040000ED RID: 237
			HandlerRejected
		}
	}
}
