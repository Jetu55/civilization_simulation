using System.Collections.Generic;
using UnityEngine;

public class DIScope : MonoBehaviour
{
    [Header("MonoBehaviours to add to DI container")]

    [SerializeField]
    [Tooltip("List of the MonoBehaviours that you want to add to the DI Container")]
    List<MonoBehaviour> requiredMonoBehaviours = new List<MonoBehaviour>();

    [SerializeField]
    [Tooltip("A MonoBehaviour that implements IDIInitializer interface. You can use this to add POCO objects to the DI container")]
    MonoBehaviour initializerMb;

    DIContainer_v2 container = new();

    void OnValidate()
    {
        if (initializerMb != null && !(initializerMb is IDIInitializer))
        {
            Debug.LogWarning($"[DIScope] The initializer MonoBehaviour ({initializerMb.GetType().Name}) does not implement interface IDIInitializer");
        }
    }

    void Awake()
    {
        foreach(MonoBehaviour mb in requiredMonoBehaviours)
        {
            if (mb == null) continue;
            container.RegisterInstance(mb);
        }

        if(initializerMb != null && initializerMb is IDIInitializer initializer)
        {
            object[] pocosToRegister = initializer.InitializeDI();
            if(pocosToRegister != null)
            {
                foreach (object pocos in pocosToRegister)
                {
                    if (pocos == null) continue;
                    container.RegisterInstance(pocos);
                }
            }
        }

        container.FinalizeContainer();
    }

#if UNITY_EDITOR
    [ContextMenu("Auto-Collect Components From Children")]
    private void AutoCollect()
    {
        requiredMonoBehaviours.Clear();
        MonoBehaviour[] all = GetComponentsInChildren<MonoBehaviour>(true);

        foreach (var mb in all)
        {
            if (mb != this)
            {
                requiredMonoBehaviours.Add(mb);
            }
        }

        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
