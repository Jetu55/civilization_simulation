using System;
using System.Collections.Generic;

public class EventProperty<T>
{
    T _value;
    public event Action<T> OnValueChanged;
    public T Value
    {
        get => _value;
        set
        {
            if (EqualityComparer<T>.Default.Equals(_value, value)) return;
            _value = value;
            OnValueChanged?.Invoke(_value);
        }
    }

    public EventProperty() { }

    public EventProperty(T value)
    {
        Value = value;
    }
}
