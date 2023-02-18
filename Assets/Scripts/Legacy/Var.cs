using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class Var<T>
{
    public class OnValueChangedEventArgs
	{
        public Var<T> Sender;
        public T PreviousValue;
	}

    // should I use args in current project or can handle without it

    public event Action OnValueChanged = null;

    [SerializeField] private T m_Value = default;

    public T Value
	{
        get => m_Value;
        set
		{
            if (!m_Value.Equals(value))
			{
                m_Value = value;
                OnValueChanged?.Invoke();
            }
		}
    }
}
