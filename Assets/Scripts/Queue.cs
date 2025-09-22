using UnityEngine;

public class Queue<T>
{
    public Node<T> Head;
    public Node<T> Tail;
    public int count;

    public void Enqueue(T node)
    {
        Node<T> NewNode = new(node);

        //->Cuando esta vacio
        if(Head ==null && Tail == null)
        {
            Head = NewNode;
            Tail = NewNode;

            count++;
            return;
        }
        //->mas de uno
        NewNode.SetPrev(Tail);
        Tail.SetNext(NewNode);
        Tail = NewNode;
        count++;
    }
    public T Dequeue()
    {
        if (count == 0) return default;

        Node<T> temp = new(Head.Value,Head.Priority);

        if(count > 1)
        {
            Node<T> NewHead = Head.Next;
            NewHead.Prev.SetNext(null);
            NewHead.SetPrev(null);
            Head = NewHead;
        }
        else
        {
            Head.Clear();
            Head = null;
            Tail.Clear();
            Tail = null;
        }
        
        count--;

        return temp.Value;
    }
    public T Peek()
    {
        return Head.Value;
    }

    public int Count => count;
}
