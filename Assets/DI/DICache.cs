using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public static class DICache
{
    private static readonly Dictionary<Type, FieldInfo[]> injectableFields = new();

    public static FieldInfo[] GetInjectableFields(Type type)
    {
        if(injectableFields.TryGetValue(type, out FieldInfo[] fieldInfos)) return fieldInfos;

        List<FieldInfo> list = new();
        Type currentType = type;

        while (currentType != null && currentType != typeof(MonoBehaviour) && currentType != typeof(object))
        {
            FieldInfo[] fields = currentType.GetFields(
                BindingFlags.Instance | 
                BindingFlags.Public | 
                BindingFlags.NonPublic | 
                BindingFlags.DeclaredOnly);

            foreach (FieldInfo field in fields)
            {
                if (field.GetCustomAttribute<InjectAttribute>() == null) continue;

                list.Add(field);
            }
            currentType = currentType.BaseType;
        }

        fieldInfos = list.ToArray();

        injectableFields[type] = fieldInfos;

        return fieldInfos;
    }
}
