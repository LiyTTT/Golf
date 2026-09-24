using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public class ShowOnlyAttribute : PropertyAttribute
{
	public readonly bool onlyRuntime;

	public ShowOnlyAttribute()
	{
		onlyRuntime = false;
	}

	public ShowOnlyAttribute(bool isOnlyRuntime)
	{
		onlyRuntime = isOnlyRuntime;
	}
}
