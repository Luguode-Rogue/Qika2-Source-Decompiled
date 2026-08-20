using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Diamond;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000127 RID: 295
	public class LobbyClientConnectResult
	{
		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0000B8B4 File Offset: 0x00009AB4
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x0000B8BC File Offset: 0x00009ABC
		public bool Connected { get; private set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0000B8C5 File Offset: 0x00009AC5
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x0000B8CD File Offset: 0x00009ACD
		public TextObject Error { get; private set; }

		// Token: 0x06000795 RID: 1941 RVA: 0x0000B8D6 File Offset: 0x00009AD6
		public LobbyClientConnectResult(bool connected, TextObject error)
		{
			this.Connected = connected;
			this.Error = error;
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x0000B8EC File Offset: 0x00009AEC
		public static LobbyClientConnectResult FromServerConnectResult(string errorCode, Dictionary<string, string> parameters)
		{
			TextObject textObject = GameTexts.FindText("str_login_error", errorCode);
			if (textObject == null)
			{
				Debug.FailedAssert("Error text is not handled: " + errorCode, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Diamond\\LobbyClient.cs", "FromServerConnectResult", 2358);
				textObject = new TextObject("{=tzQxtv27}Unknown error.", null);
			}
			else if (parameters != null)
			{
				foreach (string text in parameters.Keys)
				{
					if (text == "BANREASON")
					{
						if (parameters[text].StartsWith("Custom:"))
						{
							textObject.SetTextVariable(text, parameters[text].Substring("Custom:".Length));
						}
						else
						{
							TextObject textObject2 = GameTexts.FindText("str_ban_reason", parameters[text]);
							textObject.SetTextVariable(text, textObject2.ToString());
						}
					}
					else if (text == "ACCESSERROR")
					{
						TextObject textObject3 = GameTexts.FindText("str_access_error", parameters[text]);
						textObject.SetTextVariable(text, textObject3.ToString());
					}
					else
					{
						textObject.SetTextVariable(text, parameters[text]);
					}
				}
			}
			return new LobbyClientConnectResult(errorCode == LoginErrorCode.None.ToString(), textObject);
		}
	}
}
