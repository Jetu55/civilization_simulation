using System.Reflection;
using UnityEngine;

public class ValidatedMonoBehaviour : MonoBehaviour
{
    protected void OnValidate()
    {
#if(UNITY_EDITOR)
        CheckNullReferences();
#endif
        OnValidate_();
    }

    protected void Awake()
    {
#if (UNITY_EDITOR)
        CheckNullReferences();
#endif
        Awake_();
    }

    /// <summary>
    /// Works as OnValidate()
    /// </summary>
    protected virtual void OnValidate_() { }

    /// <summary>
    /// Works as Awake()
    /// </summary>
    protected virtual void Awake_() { }

    private void CheckNullReferences()
    {
        FieldInfo[] fields = this.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        foreach(FieldInfo field in fields)
        {
            if(System.Attribute.IsDefined(field, typeof(SerializeField)))
            {
                object value = field.GetValue(this);

                bool isNull = value == null || (value is UnityEngine.Object unityObj && unityObj == null);

                if(isNull)
                {
                    Debug.LogWarning($"No references set to <color=orange><b>{field.Name}</b></color> in <color=orange><b>{this.GetType().Name}</b></color> MonoBehaviour in <color=orange><b>{this.gameObject.name}</b></color> GameObject.");
                }
            }
        }
    }
}
