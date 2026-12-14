using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace SimpleJson.Reflection;

internal class ReflectionUtils
{
	public delegate object GetDelegate(object source);

	public delegate void SetDelegate(object source, object value);

	public delegate object ConstructorDelegate(params object[] args);

	public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

	public sealed class ThreadSafeDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		private readonly object _lock;

		private readonly ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;

		private Dictionary<TKey, TValue> _dictionary;

		public ICollection<TKey> Keys => null;

		public ICollection<TValue> Values => null;

		// C# has no syntax for parameterized property 'Item'.
		public TValue get_Item(TKey key)
		{
			return default;
		}

		public void set_Item(TKey key, TValue value)
		{
		}

		public int Count => 0;

		public bool IsReadOnly => false;

		public ThreadSafeDictionary(ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
		{
		}

		private TValue Get(TKey key)
		{
			return default;
		}

		private TValue AddValue(TKey key)
		{
			return default;
		}

		public void Add(TKey key, TValue value)
		{
		}

		public void Add(KeyValuePair<TKey, TValue> item)
		{
		}

		public void Clear()
		{
		}

		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
		}

		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			return false;
		}

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private static readonly object[] EmptyObjects;

	public static IEnumerable<ConstructorInfo> GetConstructors(Type type)
	{
		return null;
	}

	public static ConstructorInfo GetConstructorInfo(Type type, params Type[] argsType)
	{
		return null;
	}

	public static IEnumerable<PropertyInfo> GetProperties(Type type)
	{
		return null;
	}

	public static IEnumerable<FieldInfo> GetFields(Type type)
	{
		return null;
	}

	public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
	{
		return null;
	}

	public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
	{
		return null;
	}

	public static ConstructorDelegate GetContructor(Type type, params Type[] argsType)
	{
		return null;
	}

	public static ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo)
	{
		return null;
	}

	public static ConstructorDelegate GetConstructorByReflection(Type type, params Type[] argsType)
	{
		return null;
	}

	public static GetDelegate GetGetMethod(PropertyInfo propertyInfo)
	{
		return null;
	}

	public static GetDelegate GetGetMethod(FieldInfo fieldInfo)
	{
		return null;
	}

	public static GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
	{
		return null;
	}

	public static GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
	{
		return null;
	}

	public static SetDelegate GetSetMethod(PropertyInfo propertyInfo)
	{
		return null;
	}

	public static SetDelegate GetSetMethod(FieldInfo fieldInfo)
	{
		return null;
	}

	public static SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
	{
		return null;
	}

	public static SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
	{
		return null;
	}
}
