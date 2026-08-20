using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond.Rest
{
	// Token: 0x02000040 RID: 64
	[DataContract]
	[Serializable]
	public sealed class RestResponse : RestData
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00005378 File Offset: 0x00003578
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00005380 File Offset: 0x00003580
		[DataMember]
		public bool Successful { get; private set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00005389 File Offset: 0x00003589
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00005391 File Offset: 0x00003591
		[DataMember]
		public string SuccessfulReason { get; private set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000539A File Offset: 0x0000359A
		// (set) Token: 0x06000199 RID: 409 RVA: 0x000053A2 File Offset: 0x000035A2
		[DataMember]
		public RestFunctionResult FunctionResult { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000053AB File Offset: 0x000035AB
		// (set) Token: 0x0600019B RID: 411 RVA: 0x000053B3 File Offset: 0x000035B3
		[DataMember]
		public byte[] UserCertificate { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600019C RID: 412 RVA: 0x000053BC File Offset: 0x000035BC
		// (set) Token: 0x0600019D RID: 413 RVA: 0x000053C4 File Offset: 0x000035C4
		[DataMember]
		public bool Polled { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600019E RID: 414 RVA: 0x000053CD File Offset: 0x000035CD
		// (set) Token: 0x0600019F RID: 415 RVA: 0x000053D5 File Offset: 0x000035D5
		[DataMember]
		public string ErrorDetail { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000053DE File Offset: 0x000035DE
		public int RemainingMessageCount
		{
			get
			{
				if (this._responseMessages != null)
				{
					return this._responseMessages.Count;
				}
				return 0;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000053F5 File Offset: 0x000035F5
		public RestResponse()
		{
			this._responseMessages = new List<RestResponseMessage>();
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00005408 File Offset: 0x00003608
		public void SetSuccessful(bool successful, string successfulReason)
		{
			this.Successful = successful;
			this.SuccessfulReason = successfulReason;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00005418 File Offset: 0x00003618
		public static RestResponse Create(bool successful, string successfulReason)
		{
			RestResponse restResponse = new RestResponse();
			restResponse.SetSuccessful(successful, successfulReason);
			return restResponse;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00005427 File Offset: 0x00003627
		public static RestResponse CreateFailure(string reason, string errorDetail = null)
		{
			RestResponse restResponse = new RestResponse();
			restResponse.SetSuccessful(false, reason);
			restResponse.ErrorDetail = errorDetail;
			return restResponse;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000543D File Offset: 0x0000363D
		public RestResponseMessage TryDequeueMessage()
		{
			if (this._responseMessages != null && this._responseMessages.Count > 0)
			{
				RestResponseMessage result = this._responseMessages[0];
				this._responseMessages.RemoveAt(0);
				return result;
			}
			return null;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000546F File Offset: 0x0000366F
		public void ClearMessageQueue()
		{
			this._responseMessages.Clear();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x0000547C File Offset: 0x0000367C
		public void EnqueueMessage(RestResponseMessage message)
		{
			this._responseMessages.Add(message);
		}

		// Token: 0x04000099 RID: 153
		[DataMember]
		private List<RestResponseMessage> _responseMessages;
	}
}
