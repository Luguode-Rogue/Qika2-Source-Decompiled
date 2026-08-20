using System;

namespace TaleWorlds.Engine.Options
{
	// Token: 0x020000A5 RID: 165
	public interface IOptionData
	{
		// Token: 0x06000F52 RID: 3922
		float GetDefaultValue();

		// Token: 0x06000F53 RID: 3923
		void Commit();

		// Token: 0x06000F54 RID: 3924
		float GetValue(bool forceRefresh);

		// Token: 0x06000F55 RID: 3925
		void SetValue(float value);

		// Token: 0x06000F56 RID: 3926
		object GetOptionType();

		// Token: 0x06000F57 RID: 3927
		bool IsNative();

		// Token: 0x06000F58 RID: 3928
		bool IsAction();

		// Token: 0x06000F59 RID: 3929
		ValueTuple<string, bool> GetIsDisabledAndReasonID();
	}
}
