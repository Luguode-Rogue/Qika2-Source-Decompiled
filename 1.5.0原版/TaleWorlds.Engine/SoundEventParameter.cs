using System;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;

namespace TaleWorlds.Engine
{
	// Token: 0x0200008E RID: 142
	[EngineStruct("Managed_sound_event_parameter", false, null)]
	public struct SoundEventParameter
	{
		// Token: 0x06000CCC RID: 3276 RVA: 0x0000E6F1 File Offset: 0x0000C8F1
		public SoundEventParameter(string paramName, float value)
		{
			this.ParamName = paramName;
			this.Value = value;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0000E701 File Offset: 0x0000C901
		public void Update(string paramName, float value)
		{
			this.ParamName = paramName;
			this.Value = value;
		}

		// Token: 0x040001C9 RID: 457
		[CustomEngineStructMemberData("str_id")]
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		internal string ParamName;

		// Token: 0x040001CA RID: 458
		internal float Value;
	}
}
