#if NET20
using System.Runtime.CompilerServices;

// Types that .NET Framework 2.0 doesn't have. They stay out of the System namespace so that
// they can't clash with the real ones in applications that run on newer versions.
namespace Eto.Net20
{
	public delegate void Action();
	public delegate void Action<in T1, in T2>(T1 arg1, T2 arg2);
	public delegate void Action<in T1, in T2, in T3>(T1 arg1, T2 arg2, T3 arg3);
	public delegate void Action<in T1, in T2, in T3, in T4>(T1 arg1, T2 arg2, T3 arg3, T4 arg4);
	public delegate TResult Func<out TResult>();
	public delegate TResult Func<in T, out TResult>(T arg);
	public delegate TResult Func<in T1, in T2, out TResult>(T1 arg1, T2 arg2);
	public delegate TResult Func<in T1, in T2, in T3, out TResult>(T1 arg1, T2 arg2, T3 arg3);
	public delegate TResult Func<in T1, in T2, in T3, in T4, out TResult>(T1 arg1, T2 arg2, T3 arg3, T4 arg4);
	public delegate TResult Func<in T1, in T2, in T3, in T4, in T5, out TResult>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5);
	public delegate TResult Func<in T1, in T2, in T3, in T4, in T5, in T6, out TResult>(T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6);

	public interface ICommand
	{
		event EventHandler CanExecuteChanged;
		bool CanExecute(object parameter);
		void Execute(object parameter);
	}

	public class Lazy<T>
	{
		readonly object sync = new object();
		Func<T> valueFactory;
		T value;

		public Lazy(Func<T> valueFactory)
		{
			this.valueFactory = valueFactory;
		}

		public bool IsValueCreated
		{
			get { lock (sync) return valueFactory == null; }
		}

		public T Value
		{
			get
			{
				lock (sync)
				{
					if (valueFactory != null)
					{
						value = valueFactory();
						valueFactory = null;
					}
					return value;
				}
			}
		}
	}

	public class ThreadLocal<T>
	{
		class Box
		{
			public T Value;
		}

		readonly LocalDataStoreSlot slot = Thread.AllocateDataSlot();
		readonly Func<T> valueFactory;

		public ThreadLocal(Func<T> valueFactory)
		{
			this.valueFactory = valueFactory;
		}

		public bool IsValueCreated => Thread.GetData(slot) != null;

		public T Value
		{
			get
			{
				Box box = (Box)Thread.GetData(slot);
				if (box == null)
				{
					box = new Box { Value = valueFactory() };
					Thread.SetData(slot, box);
				}
				return box.Value;
			}
			set
			{
				Box box = (Box)Thread.GetData(slot);
				if (box == null)
					Thread.SetData(slot, new Box { Value = value });
				else
					box.Value = value;
			}
		}
	}

	public class Tuple<T1> : IEquatable<Tuple<T1>>
	{
		public T1 Item1 { get; }

		public Tuple(T1 item1)
		{
			Item1 = item1;
		}

		public bool Equals(Tuple<T1> other) => other != null && EqualityComparer<T1>.Default.Equals(Item1, other.Item1);
		public override bool Equals(object obj) => Equals(obj as Tuple<T1>);
		public override int GetHashCode() => Tuple.Hash(Item1);
	}

	public class Tuple<T1, T2> : IEquatable<Tuple<T1, T2>>
	{
		public T1 Item1 { get; }
		public T2 Item2 { get; }

		public Tuple(T1 item1, T2 item2)
		{
			Item1 = item1;
			Item2 = item2;
		}

		public bool Equals(Tuple<T1, T2> other) => other != null
			&& EqualityComparer<T1>.Default.Equals(Item1, other.Item1)
			&& EqualityComparer<T2>.Default.Equals(Item2, other.Item2);
		public override bool Equals(object obj) => Equals(obj as Tuple<T1, T2>);
		public override int GetHashCode() => Tuple.Hash(Item1) * 31 + Tuple.Hash(Item2);
	}

	public class Tuple<T1, T2, T3> : IEquatable<Tuple<T1, T2, T3>>
	{
		public T1 Item1 { get; }
		public T2 Item2 { get; }
		public T3 Item3 { get; }

		public Tuple(T1 item1, T2 item2, T3 item3)
		{
			Item1 = item1;
			Item2 = item2;
			Item3 = item3;
		}

		public bool Equals(Tuple<T1, T2, T3> other) => other != null
			&& EqualityComparer<T1>.Default.Equals(Item1, other.Item1)
			&& EqualityComparer<T2>.Default.Equals(Item2, other.Item2)
			&& EqualityComparer<T3>.Default.Equals(Item3, other.Item3);
		public override bool Equals(object obj) => Equals(obj as Tuple<T1, T2, T3>);
		public override int GetHashCode() => (Tuple.Hash(Item1) * 31 + Tuple.Hash(Item2)) * 31 + Tuple.Hash(Item3);
	}

	public class Tuple<T1, T2, T3, T4> : IEquatable<Tuple<T1, T2, T3, T4>>
	{
		public T1 Item1 { get; }
		public T2 Item2 { get; }
		public T3 Item3 { get; }
		public T4 Item4 { get; }

		public Tuple(T1 item1, T2 item2, T3 item3, T4 item4)
		{
			Item1 = item1;
			Item2 = item2;
			Item3 = item3;
			Item4 = item4;
		}

		public bool Equals(Tuple<T1, T2, T3, T4> other) => other != null
			&& EqualityComparer<T1>.Default.Equals(Item1, other.Item1)
			&& EqualityComparer<T2>.Default.Equals(Item2, other.Item2)
			&& EqualityComparer<T3>.Default.Equals(Item3, other.Item3)
			&& EqualityComparer<T4>.Default.Equals(Item4, other.Item4);
		public override bool Equals(object obj) => Equals(obj as Tuple<T1, T2, T3, T4>);
		public override int GetHashCode() => ((Tuple.Hash(Item1) * 31 + Tuple.Hash(Item2)) * 31 + Tuple.Hash(Item3)) * 31 + Tuple.Hash(Item4);
	}

	public static class Tuple
	{
		public static Tuple<T1, T2> Create<T1, T2>(T1 item1, T2 item2) => new Tuple<T1, T2>(item1, item2);

		internal static int Hash<T>(T value) => value == null ? 0 : value.GetHashCode();
	}

	public class HashSet<T> : ICollection<T>
	{
		readonly Dictionary<T, bool> items;

		public HashSet()
		{
			items = new Dictionary<T, bool>();
		}

		public HashSet(IEqualityComparer<T> comparer)
		{
			items = new Dictionary<T, bool>(comparer);
		}

		public HashSet(IEnumerable<T> collection) : this()
		{
			foreach (T item in collection)
				Add(item);
		}

		public int Count => items.Count;

		public bool Add(T item)
		{
			if (items.ContainsKey(item))
				return false;
			items.Add(item, true);
			return true;
		}

		public bool Contains(T item) => items.ContainsKey(item);
		public bool Remove(T item) => items.Remove(item);
		public void Clear() => items.Clear();
		public void CopyTo(T[] array, int arrayIndex) => items.Keys.CopyTo(array, arrayIndex);
		public IEnumerator<T> GetEnumerator() => items.Keys.GetEnumerator();

		bool ICollection<T>.IsReadOnly => false;
		void ICollection<T>.Add(T item) => Add(item);
		IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
	}

	public enum NotifyCollectionChangedAction
	{
		Add,
		Remove,
		Replace,
		Move,
		Reset
	}

	public delegate void NotifyCollectionChangedEventHandler(object sender, NotifyCollectionChangedEventArgs e);

	public interface INotifyCollectionChanged
	{
		event NotifyCollectionChangedEventHandler CollectionChanged;
	}

	public class NotifyCollectionChangedEventArgs : EventArgs
	{
		public NotifyCollectionChangedAction Action { get; }
		public IList NewItems { get; }
		public IList OldItems { get; }
		public int NewStartingIndex { get; } = -1;
		public int OldStartingIndex { get; } = -1;

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action)
		{
			Action = action;
		}

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem)
			: this(action, new object[] { changedItem }, -1)
		{
		}

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index)
			: this(action, new object[] { changedItem }, index)
		{
		}

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems)
			: this(action, changedItems, -1)
		{
		}

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList changedItems, int startingIndex)
		{
			Action = action;
			if (action == NotifyCollectionChangedAction.Remove)
			{
				OldItems = changedItems;
				OldStartingIndex = startingIndex;
			}
			else if (action == NotifyCollectionChangedAction.Add)
			{
				NewItems = changedItems;
				NewStartingIndex = startingIndex;
			}
		}

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object newItem, object oldItem, int index)
		{
			Action = action;
			NewItems = new object[] { newItem };
			OldItems = new object[] { oldItem };
			NewStartingIndex = OldStartingIndex = index;
		}

		public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index, int oldIndex)
		{
			Action = action;
			NewItems = OldItems = new object[] { changedItem };
			NewStartingIndex = index;
			OldStartingIndex = oldIndex;
		}
	}

	public class ObservableCollection<T> : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged
	{
		public ObservableCollection()
		{
		}

		public ObservableCollection(IEnumerable<T> collection)
		{
			foreach (T item in collection)
				Items.Add(item);
		}

		public virtual event NotifyCollectionChangedEventHandler CollectionChanged;

		protected virtual event PropertyChangedEventHandler PropertyChanged;

		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			add { PropertyChanged += value; }
			remove { PropertyChanged -= value; }
		}

		public void Move(int oldIndex, int newIndex) => MoveItem(oldIndex, newIndex);

		protected virtual void MoveItem(int oldIndex, int newIndex)
		{
			T item = this[oldIndex];
			base.RemoveItem(oldIndex);
			base.InsertItem(newIndex, item);
			OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Move, item, newIndex, oldIndex));
		}

		protected override void ClearItems()
		{
			base.ClearItems();
			OnCountChanged();
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}

		protected override void InsertItem(int index, T item)
		{
			base.InsertItem(index, item);
			OnCountChanged();
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Add, item, index));
		}

		protected override void RemoveItem(int index)
		{
			T item = this[index];
			base.RemoveItem(index);
			OnCountChanged();
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Remove, item, index));
		}

		protected override void SetItem(int index, T item)
		{
			T oldItem = this[index];
			base.SetItem(index, item);
			OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
			OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Replace, item, oldItem, index));
		}

		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e) => CollectionChanged?.Invoke(this, e);

		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e) => PropertyChanged?.Invoke(this, e);

		void OnCountChanged()
		{
			OnPropertyChanged(new PropertyChangedEventArgs("Count"));
			OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
		}
	}
}
#endif
