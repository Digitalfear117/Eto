#if NET20
namespace Eto.Net20
{
	/// <summary>
	/// The parts of LINQ that Eto uses
	/// </summary>
	public static class Enumerable
	{
		public static IEnumerable<T> Empty<T>() => new T[0];

		public static IEnumerable<int> Range(int start, int count)
		{
			for (int i = 0; i < count; i++)
				yield return start + i;
		}

		public static IEnumerable<T> Repeat<T>(T element, int count)
		{
			for (int i = 0; i < count; i++)
				yield return element;
		}

		public static IEnumerable<TResult> Select<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector)
		{
			foreach (T item in source)
				yield return selector(item);
		}

		public static IEnumerable<TResult> Select<T, TResult>(this IEnumerable<T> source, Func<T, int, TResult> selector)
		{
			int index = 0;
			foreach (T item in source)
				yield return selector(item, index++);
		}

		public static IEnumerable<TResult> SelectMany<T, TResult>(this IEnumerable<T> source, Func<T, IEnumerable<TResult>> selector)
		{
			foreach (T item in source)
				foreach (TResult child in selector(item))
					yield return child;
		}

		public static IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> predicate)
		{
			foreach (T item in source)
				if (predicate(item))
					yield return item;
		}

		public static IEnumerable<TResult> Cast<TResult>(this IEnumerable source) => source as IEnumerable<TResult> ?? CastIterator<TResult>(source);

		static IEnumerable<TResult> CastIterator<TResult>(IEnumerable source)
		{
			foreach (object item in source)
				yield return (TResult)item;
		}

		public static IEnumerable<TResult> OfType<TResult>(this IEnumerable source)
		{
			foreach (object item in source)
				if (item is TResult result)
					yield return result;
		}

		public static IEnumerable<T> Concat<T>(this IEnumerable<T> first, IEnumerable<T> second)
		{
			foreach (T item in first)
				yield return item;
			foreach (T item in second)
				yield return item;
		}

		public static IEnumerable<T> Distinct<T>(this IEnumerable<T> source) => source.Union(Empty<T>());

		public static IEnumerable<T> Union<T>(this IEnumerable<T> first, IEnumerable<T> second)
		{
			Set<T> seen = new Set<T>();
			foreach (T item in first.Concat(second))
				if (seen.Add(item))
					yield return item;
		}

		public static IEnumerable<T> Intersect<T>(this IEnumerable<T> first, IEnumerable<T> second)
		{
			Set<T> remaining = new Set<T>();
			foreach (T item in second)
				remaining.Add(item);
			foreach (T item in first)
				if (remaining.Remove(item))
					yield return item;
		}

		public static IEnumerable<T> Reverse<T>(this IEnumerable<T> source)
		{
			List<T> items = new List<T>(source);
			for (int i = items.Count - 1; i >= 0; i--)
				yield return items[i];
		}

		public static IEnumerable<T> Skip<T>(this IEnumerable<T> source, int count)
		{
			foreach (T item in source)
				if (count-- <= 0)
					yield return item;
		}

		public static IEnumerable<T> Take<T>(this IEnumerable<T> source, int count)
		{
			if (count <= 0)
				yield break;
			foreach (T item in source)
			{
				yield return item;
				if (--count == 0)
					yield break;
			}
		}

		public static IEnumerable<T> DefaultIfEmpty<T>(this IEnumerable<T> source, T defaultValue = default(T))
		{
			bool empty = true;
			foreach (T item in source)
			{
				empty = false;
				yield return item;
			}
			if (empty)
				yield return defaultValue;
		}

		public static IEnumerable<T> OrderBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector) => Sort(source, keySelector, Comparer<TKey>.Default, 1);

		public static IEnumerable<T> OrderBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector, IComparer<TKey> comparer) => Sort(source, keySelector, comparer, 1);

		public static IEnumerable<T> OrderByDescending<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector) => Sort(source, keySelector, Comparer<TKey>.Default, -1);

		static IEnumerable<T> Sort<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector, IComparer<TKey> comparer, int direction)
		{
			T[] items = source.ToArray();
			TKey[] keys = new TKey[items.Length];
			int[] order = new int[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				keys[i] = keySelector(items[i]);
				order[i] = i;
			}

			// Array.Sort doesn't keep the order of equal items, so compare their positions too
			Array.Sort(order, delegate (int x, int y)
			{
				int result = comparer.Compare(keys[x], keys[y]) * direction;
				return result != 0 ? result : x.CompareTo(y);
			});

			foreach (int index in order)
				yield return items[index];
		}

		public static IEnumerable<IGrouping<TKey, T>> GroupBy<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector) => source.ToLookup(keySelector);

		public static ILookup<TKey, T> ToLookup<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector)
		{
			Lookup<TKey, T> lookup = new Lookup<TKey, T>();
			foreach (T item in source)
				lookup.Add(keySelector(item), item);
			return lookup;
		}

		public static T[] ToArray<T>(this IEnumerable<T> source) => new List<T>(source).ToArray();

		public static List<T> ToList<T>(this IEnumerable<T> source) => new List<T>(source);

		public static Dictionary<TKey, T> ToDictionary<T, TKey>(this IEnumerable<T> source, Func<T, TKey> keySelector) => source.ToDictionary(keySelector, r => r);

		public static Dictionary<TKey, TValue> ToDictionary<T, TKey, TValue>(this IEnumerable<T> source, Func<T, TKey> keySelector, Func<T, TValue> valueSelector)
		{
			Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
			foreach (T item in source)
				dictionary.Add(keySelector(item), valueSelector(item));
			return dictionary;
		}

		public static bool Any<T>(this IEnumerable<T> source)
		{
			foreach (T item in source)
				return true;
			return false;
		}

		public static bool Any<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source.Where(predicate).Any();

		public static bool All<T>(this IEnumerable<T> source, Func<T, bool> predicate)
		{
			foreach (T item in source)
				if (!predicate(item))
					return false;
			return true;
		}

		public static bool Contains<T>(this IEnumerable<T> source, T value)
		{
			if (source is ICollection<T> collection)
				return collection.Contains(value);
			foreach (T item in source)
				if (EqualityComparer<T>.Default.Equals(item, value))
					return true;
			return false;
		}

		public static int Count<T>(this IEnumerable<T> source)
		{
			if (source is ICollection<T> collection)
				return collection.Count;
			int count = 0;
			foreach (T item in source)
				count++;
			return count;
		}

		public static int Count<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source.Where(predicate).Count();

		public static T First<T>(this IEnumerable<T> source)
		{
			foreach (T item in source)
				return item;
			throw new InvalidOperationException("Sequence contains no elements");
		}

		public static T First<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source.Where(predicate).First();

		public static T FirstOrDefault<T>(this IEnumerable<T> source)
		{
			foreach (T item in source)
				return item;
			return default(T);
		}

		public static T FirstOrDefault<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source.Where(predicate).FirstOrDefault();

		public static T Last<T>(this IEnumerable<T> source)
		{
			List<T> items = new List<T>(source);
			if (items.Count == 0)
				throw new InvalidOperationException("Sequence contains no elements");
			return items[items.Count - 1];
		}

		public static T LastOrDefault<T>(this IEnumerable<T> source)
		{
			T last = default(T);
			foreach (T item in source)
				last = item;
			return last;
		}

		public static T LastOrDefault<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source.Where(predicate).LastOrDefault();

		public static T Single<T>(this IEnumerable<T> source)
		{
			List<T> items = new List<T>(source.Take(2));
			if (items.Count != 1)
				throw new InvalidOperationException("Sequence doesn't contain exactly one element");
			return items[0];
		}

		public static T Single<T>(this IEnumerable<T> source, Func<T, bool> predicate) => source.Where(predicate).Single();

		public static T ElementAt<T>(this IEnumerable<T> source, int index)
		{
			if (source is IList<T> list)
				return list[index];
			if (index >= 0)
				foreach (T item in source)
					if (index-- == 0)
						return item;
			throw new ArgumentOutOfRangeException(nameof(index));
		}

		public static bool SequenceEqual<T>(this IEnumerable<T> first, IEnumerable<T> second)
		{
			using (IEnumerator<T> x = first.GetEnumerator())
			using (IEnumerator<T> y = second.GetEnumerator())
			{
				while (x.MoveNext())
					if (!y.MoveNext() || !EqualityComparer<T>.Default.Equals(x.Current, y.Current))
						return false;
				return !y.MoveNext();
			}
		}

		public static T Max<T>(this IEnumerable<T> source) => Best(source, 1);

		public static TResult Max<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector) => Best(source.Select(selector), 1);

		public static T Min<T>(this IEnumerable<T> source) => Best(source, -1);

		public static TResult Min<T, TResult>(this IEnumerable<T> source, Func<T, TResult> selector) => Best(source.Select(selector), -1);

		static T Best<T>(IEnumerable<T> source, int direction)
		{
			T best = default(T);
			bool found = false;
			foreach (T item in source)
			{
				if (item == null)
					continue;
				if (!found || Comparer<T>.Default.Compare(item, best) * direction > 0)
					best = item;
				found = true;
			}
			if (!found && default(T) != null)
				throw new InvalidOperationException("Sequence contains no elements");
			return best;
		}

		public static int Sum<T>(this IEnumerable<T> source, Func<T, int> selector)
		{
			int sum = 0;
			foreach (T item in source)
				sum += selector(item);
			return sum;
		}

		public static float Sum<T>(this IEnumerable<T> source, Func<T, float> selector)
		{
			double sum = 0;
			foreach (T item in source)
				sum += selector(item);
			return (float)sum;
		}

		// A dictionary can't have a null key, but these sequences can have a null item
		class Set<T>
		{
			readonly Dictionary<T, bool> items = new Dictionary<T, bool>();
			bool hasNull;

			public bool Add(T item)
			{
				if (item == null)
				{
					bool added = !hasNull;
					hasNull = true;
					return added;
				}
				if (items.ContainsKey(item))
					return false;
				items.Add(item, true);
				return true;
			}

			public bool Remove(T item)
			{
				if (item != null)
					return items.Remove(item);
				bool removed = hasNull;
				hasNull = false;
				return removed;
			}
		}

		class Lookup<TKey, T> : ILookup<TKey, T>
		{
			readonly List<Grouping> groups = new List<Grouping>();

			public void Add(TKey key, T item)
			{
				Grouping group = Find(key);
				if (group == null)
					groups.Add(group = new Grouping { Key = key });
				group.Items.Add(item);
			}

			Grouping Find(TKey key) => groups.Find(r => EqualityComparer<TKey>.Default.Equals(r.Key, key));

			public int Count => groups.Count;
			public bool Contains(TKey key) => Find(key) != null;
			public IEnumerable<T> this[TKey key] => Find(key) ?? Empty<T>();

			public IEnumerator<IGrouping<TKey, T>> GetEnumerator()
			{
				foreach (Grouping group in groups)
					yield return group;
			}

			IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

			class Grouping : IGrouping<TKey, T>
			{
				public readonly List<T> Items = new List<T>();
				public TKey Key { get; set; }
				public IEnumerator<T> GetEnumerator() => Items.GetEnumerator();
				IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
			}
		}
	}

	public interface IGrouping<TKey, T> : IEnumerable<T>
	{
		TKey Key { get; }
	}

	public interface ILookup<TKey, T> : IEnumerable<IGrouping<TKey, T>>
	{
		int Count { get; }
		bool Contains(TKey key);
		IEnumerable<T> this[TKey key] { get; }
	}
}
#endif
