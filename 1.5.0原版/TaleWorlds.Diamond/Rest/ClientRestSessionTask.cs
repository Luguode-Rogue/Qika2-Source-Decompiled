using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TaleWorlds.Library;
using TaleWorlds.Library.Http;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x0200003A RID: 58
	internal class ClientRestSessionTask
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00004C29 File Offset: 0x00002E29
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00004C31 File Offset: 0x00002E31
		public RestRequestMessage RestRequestMessage { get; private set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00004C3A File Offset: 0x00002E3A
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00004C42 File Offset: 0x00002E42
		public bool Finished { get; private set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00004C4B File Offset: 0x00002E4B
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00004C53 File Offset: 0x00002E53
		public bool Successful { get; private set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00004C5C File Offset: 0x00002E5C
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00004C64 File Offset: 0x00002E64
		public IHttpRequestTask Request { get; private set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00004C6D File Offset: 0x00002E6D
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00004C75 File Offset: 0x00002E75
		public CancellationToken CancellationToken { get; private set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00004C7E File Offset: 0x00002E7E
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00004C86 File Offset: 0x00002E86
		public RestResponse RestResponse { get; private set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00004C8F File Offset: 0x00002E8F
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00004C97 File Offset: 0x00002E97
		public int RetryCount { get; private set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00004CA0 File Offset: 0x00002EA0
		public int TotalHttpAttempts
		{
			get
			{
				return this._currentIterationCount + 1;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00004CAA File Offset: 0x00002EAA
		public bool IsCompletelyFinished
		{
			get
			{
				return !this._willTryAgain && this._resultExamined && this.Request.State == HttpRequestTaskState.Finished;
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00004CD0 File Offset: 0x00002ED0
		public ClientRestSessionTask(RestRequestMessage restRequestMessage, CancellationToken cancellationToken, bool retry = true)
		{
			if (!retry)
			{
				this._maxIterationCount = 0;
			}
			this.CancellationToken = cancellationToken;
			this.RestRequestMessage = restRequestMessage;
			this._taskCompletionSource = new TaskCompletionSource<bool>();
			this._sw = new Stopwatch();
			this._messageName = this.RestRequestMessage.TypeName;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00004D76 File Offset: 0x00002F76
		public void SetRequestData(byte[] userCertificate, string address, IHttpDriver networkClient)
		{
			this.RestRequestMessage.UserCertificate = userCertificate;
			this._requestAddress = address;
			this._postData = this.RestRequestMessage.SerializeAsJson();
			this._networkClient = networkClient;
			this.CreateAndSetRequest();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00004DAC File Offset: 0x00002FAC
		private void DetermineNextTry()
		{
			if (this._sw.ElapsedMilliseconds >= (long)ClientRestSessionTask.RequestRetryTimeout)
			{
				this._willTryAgain = false;
				Debug.Print(string.Format("[Resilience][Transport] {0} — issuing transport retry {1}/{2}.", this._messageName, this._currentIterationCount, this._maxIterationCount), 0, Debug.DebugColor.White, 17592186044416UL);
				this.CreateAndSetRequest();
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00004E10 File Offset: 0x00003010
		private static string GetCode(WebException webException)
		{
			if (webException.Response != null && webException.Response is HttpWebResponse)
			{
				return ((HttpWebResponse)webException.Response).StatusCode.ToString();
			}
			return "NoCode";
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00004E58 File Offset: 0x00003058
		private void ExamineResult()
		{
			if (!this.Request.Successful)
			{
				Exception exception = this.Request.Exception;
				string text = ((exception != null) ? exception.GetType().Name : null) ?? "null";
				if (this.Request.Exception != null && this.RetryableExceptions.Any((Type e) => e == this.Request.Exception.GetType()))
				{
					if (this._currentIterationCount < this._maxIterationCount)
					{
						this._sw.Restart();
						this._willTryAgain = true;
						this._currentIterationCount++;
						Debug.Print(string.Format("[Resilience][Transport] {0} failed ({1}) — retryable, transport retry {2}/{3} in {4}ms.", new object[]
						{
							this._messageName,
							text,
							this._currentIterationCount,
							this._maxIterationCount,
							ClientRestSessionTask.RequestRetryTimeout
						}), 0, Debug.DebugColor.White, 17592186044416UL);
					}
					else
					{
						this._willTryAgain = false;
						Debug.Print(string.Format("[Resilience][Transport] {0} — transport retries exhausted ({1}/{2}), surfacing to Layer 2.", this._messageName, this._maxIterationCount, this._maxIterationCount), 0, Debug.DebugColor.White, 17592186044416UL);
					}
				}
				else
				{
					this._willTryAgain = false;
					Debug.Print(string.Concat(new string[]
					{
						"[Resilience][Transport] ",
						this._messageName,
						" failed (",
						text,
						") — non-retryable exception type, surfacing to Layer 2."
					}), 0, Debug.DebugColor.White, 17592186044416UL);
				}
				if (this.Request.Exception != null)
				{
					this.PrintExceptions(this.Request.Exception);
				}
			}
			else if (this._currentIterationCount > 0)
			{
				Debug.Print(string.Format("[Resilience][Transport] {0} — succeeded after {1} transport retries.", this._messageName, this._currentIterationCount), 0, Debug.DebugColor.White, 17592186044416UL);
			}
			this._resultExamined = true;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00005038 File Offset: 0x00003238
		public void Tick()
		{
			switch (this.Request.State)
			{
			case HttpRequestTaskState.NotStarted:
				this.Request.Start();
				return;
			case HttpRequestTaskState.Working:
				break;
			case HttpRequestTaskState.Finished:
				if (!this._resultExamined)
				{
					this.ExamineResult();
					return;
				}
				this.DetermineNextTry();
				break;
			default:
				return;
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00005088 File Offset: 0x00003288
		public async Task WaitUntilFinished()
		{
			Debug.Print("ClientRestSessionTask::WaitUntilFinished::" + this._messageName, 0, Debug.DebugColor.White, 17592186044416UL);
			await this._taskCompletionSource.Task;
			Debug.Print("ClientRestSessionTask::WaitUntilFinished::" + this._messageName + " done", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000050D0 File Offset: 0x000032D0
		public void SetFinishedAsSuccessful(RestResponse restResponse)
		{
			Debug.Print("ClientRestSessionTask::SetFinishedAsSuccessful::" + this._messageName, 0, Debug.DebugColor.White, 17592186044416UL);
			this.RestResponse = restResponse;
			this.Successful = true;
			this.Finished = true;
			this._taskCompletionSource.SetResult(true);
			Debug.Print("ClientRestSessionTask::SetFinishedAsSuccessful::" + this._messageName + " done", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00005148 File Offset: 0x00003348
		public void ResetForRetry()
		{
			int retryCount = this.RetryCount;
			this.RetryCount = retryCount + 1;
			this._resultExamined = false;
			this.CreateAndSetRequest();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00005172 File Offset: 0x00003372
		public void SetFinishedAsFailed()
		{
			this.SetFinishedAsFailed(null);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000517C File Offset: 0x0000337C
		public void SetFinishedAsFailed(RestResponse restResponse)
		{
			Debug.Print("ClientRestSessionTask::SetFinishedAsFailed::" + this._messageName, 0, Debug.DebugColor.White, 17592186044416UL);
			this.RestResponse = restResponse;
			this.Successful = false;
			this.Finished = true;
			this._taskCompletionSource.SetResult(true);
			Debug.Print("ClientRestSessionTask::SetFinishedAsFailed:: " + this._messageName + " done", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000051F4 File Offset: 0x000033F4
		private void CreateAndSetRequest()
		{
			RestObjectRequestMessage restObjectRequestMessage;
			bool flag = (restObjectRequestMessage = (this.RestRequestMessage as RestObjectRequestMessage)) != null && restObjectRequestMessage.MessageType == MessageType.Login;
			string address = this._requestAddress + (flag ? "/Data/Login" : "/Data/ProcessMessage");
			this.Request = this._networkClient.CreateHttpPostRequestTask(address, this._postData, true, this.CancellationToken);
			this._resultExamined = false;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00005260 File Offset: 0x00003460
		private void PrintExceptions(Exception e)
		{
			if (e != null)
			{
				Exception ex = e;
				int num = 0;
				while (ex != null)
				{
					Debug.Print(string.Concat(new object[]
					{
						"Exception #",
						num,
						": ",
						ex.Message,
						" ||| StackTrace: ",
						ex.InnerException
					}), 0, Debug.DebugColor.White, 17592186044416UL);
					ex = ex.InnerException;
					num++;
				}
			}
		}

		// Token: 0x0400007B RID: 123
		private static readonly int RequestRetryTimeout = 1000;

		// Token: 0x0400007C RID: 124
		private readonly Type[] RetryableExceptions = new Type[]
		{
			typeof(HttpRequestException),
			typeof(TaskCanceledException),
			typeof(IOException),
			typeof(SocketException),
			typeof(InvalidOperationException)
		};

		// Token: 0x04000081 RID: 129
		public bool _willTryAgain;

		// Token: 0x04000085 RID: 133
		private string _requestAddress;

		// Token: 0x04000086 RID: 134
		private string _postData;

		// Token: 0x04000087 RID: 135
		private string _messageName;

		// Token: 0x04000088 RID: 136
		private int _maxIterationCount = 5;

		// Token: 0x04000089 RID: 137
		private int _currentIterationCount;

		// Token: 0x0400008A RID: 138
		private Stopwatch _sw;

		// Token: 0x0400008B RID: 139
		private TaskCompletionSource<bool> _taskCompletionSource;

		// Token: 0x0400008C RID: 140
		private IHttpDriver _networkClient;

		// Token: 0x0400008D RID: 141
		private bool _resultExamined;
	}
}
