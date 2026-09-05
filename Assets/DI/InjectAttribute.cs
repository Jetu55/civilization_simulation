using System;
using UnityEngine;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class InjectAttribute: Attribute
{
    public string Id { get; }
    public InjectAttribute(string id = null) => Id = id;
}
