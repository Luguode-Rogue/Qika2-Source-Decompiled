using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public sealed class LoginResult : FunctionResult
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002ADC File Offset: 0x00000CDC
		// (set) Token: 0x0600008E RID: 142 RVA: 0x00002AE4 File Offset: 0x00000CE4
		[JsonProperty]
		public PeerId PeerId { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002AED File Offset: 0x00000CED
		// (set) Token: 0x06000090 RID: 144 RVA: 0x00002AF5 File Offset: 0x00000CF5
		[JsonProperty]
		public SessionKey SessionKey { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002AFE File Offset: 0x00000CFE
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00002B06 File Offset: 0x00000D06
		[JsonProperty]
		public bool Successful { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002B0F File Offset: 0x00000D0F
		// (set) Token: 0x06000094 RID: 148 RVA: 0x00002B17 File Offset: 0x00000D17
		[JsonProperty]
		public string ErrorCode { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002B20 File Offset: 0x00000D20
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00002B28 File Offset: 0x00000D28
		[JsonProperty]
		public Dictionary<string, string> ErrorParameters { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002B31 File Offset: 0x00000D31
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00002B39 File Offset: 0x00000D39
		[JsonProperty]
		public string ProviderResponse { get; private set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002B42 File Offset: 0x00000D42
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00002B4A File Offset: 0x00000D4A
		[JsonProperty]
		public LoginResultObject LoginResultObject { get; private set; }

		// Token: 0x0600009B RID: 155 RVA: 0x00002B53 File Offset: 0x00000D53
		public LoginResult()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00002B5B File Offset: 0x00000D5B
		public LoginResult(PeerId peerId, SessionKey sessionKey, LoginResultObject loginResultObject)
		{
			this.PeerId = peerId;
			this.SessionKey = sessionKey;
			this.Successful = true;
			this.ErrorCode = "";
			this.LoginResultObject = loginResultObject;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002B8A File Offset: 0x00000D8A
		public LoginResult(PeerId peerId, SessionKey sessionKey) : this(peerId, sessionKey, null)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002B95 File Offset: 0x00000D95
		public LoginResult(string errorCode, Dictionary<string, string> parameters = null)
		{
			this.ErrorCode = errorCode;
			this.Successful = false;
			this.ErrorParameters = parameters;
		}
	}
}
