using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class DIContainer_v2
{
    readonly Dictionary<Type, object> instances = new Dictionary<Type, object>();

    public T Resolve<T>() => (T)Resolve(typeof(T));

    public object Resolve(Type type)
    {
        if (TryGetInstance(type, out object existing)) return existing;

        Debug.LogError($"[DI] No type found for this type: {type.Name}");
        return null;
    }

    public void RegisterInstance(object instance)
    {
        if (instance == null)
        {
            Debug.LogError("[DI] instance cannot be null!");
            return;
        }

        Type type = instance.GetType();
        instances[type] = instance;
    }

    //public void RegisterInstanceAs<T>(T instance)
    //{
    //    if (instance == null)
    //    {
    //        Debug.LogError("[DI] instance cannot be null!");
    //        return;
    //    }

    //    instances[typeof(T)] = instance;
    //}

    public void FinalizeContainer()
    {
        CollectPocos();
        foreach (Type type in instances.Keys.ToArray())
        {
            if (instances.TryGetValue(type, out var instance))
                InjectFields(instance);
            else
                Debug.LogError($"[DI] No type found for: {type.Name}");
        }
    }

    void CollectPocos()
    {
        Queue<Type> pocosToVisit = new();

        foreach(Type registeredIntanceType in instances.Keys.ToArray())
        {
            InspectAndEnqueue(registeredIntanceType, pocosToVisit);
        }

        while (pocosToVisit.Count > 0)
        {
            Type currentPocoType = pocosToVisit.Dequeue();
            InspectAndEnqueue(currentPocoType, pocosToVisit);
        }
    }

    void InspectAndEnqueue(Type typeToInspect, Queue<Type> pocosToVisit)
    {
        foreach (FieldInfo field in DICache.GetInjectableFields(typeToInspect))
        {
            Type dependencyType = field.FieldType;

            if (instances.ContainsKey(dependencyType)) continue;
            if (typeof(MonoBehaviour).IsAssignableFrom(dependencyType)) continue;
            if (typeof(ScriptableObject).IsAssignableFrom(dependencyType)) continue;
            if (dependencyType.IsInterface || dependencyType.IsAbstract) continue;

            try
            {
                instances[dependencyType] = Activator.CreateInstance(
                    dependencyType,
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public,
                    binder: null,
                    args: null,
                    culture: null);

                pocosToVisit.Enqueue(dependencyType);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[DI] Couldnt create instance: {dependencyType.Name}. Does it have parameterless constructor? (You can create a private parameterless constructor) Err: {ex.Message}");
            }
        }
    }

    bool TryGetInstance(Type requestedType, out object instance)
    {
        if (instances.TryGetValue(requestedType, out instance)) return true;

        foreach(var (registeredType, registeredInstance) in instances)
        {
            if(requestedType.IsAssignableFrom(registeredType))
            {
                instance = registeredInstance;

                instances[requestedType] = instance;
                return true;
            }
        }

        instance = null;
        return false;
    }

    void InjectFields(object targetClass)
    {
        FieldInfo[] fields = DICache.GetInjectableFields(targetClass.GetType());

        foreach (FieldInfo field in fields)
        {
            Type dependencyType = field.FieldType;

            if (TryGetInstance(dependencyType, out object dependency))
            {
                field.SetValue(targetClass, dependency);
            }
            else
            {
                Debug.LogError($"[DI] Failed injection: {dependencyType.Name} not found in {targetClass.GetType().Name} class");
            }
        }
    }

    public void ScoutMonoBehaviours(MonoBehaviour mb)
    {
        foreach(MonoBehaviour monoB in mb.GetComponentsInChildren<MonoBehaviour>(true))
        {
            instances[monoB.GetType()] = monoB;
        }
    }
}
