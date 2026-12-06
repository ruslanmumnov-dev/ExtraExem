public class MyQueue : IMyQueue<T>
{
    public int Count => throw new NotImplementedException();
    List <int> counts =[];

    public T Dequeue()
    {
        int i;
        return i= counts.IndexOf(0);
        counts.Remove(i)

    }

    public void Enqueue(T item)
    {
      counts.Add(item);  
    }

    public T Peek()
    {
        return counts.IndexOf(0);

    }
}