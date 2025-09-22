using UnityEngine;

public class Node<T>
{
    private T value;
    private int priority;
    private Node<T> next;
    private Node<T> prev;

    public Node(T _value , int _priority = 0)
    {
        value = _value;
        priority = _priority;
        next = null;
        prev = null;
    }
    public void SetNext(Node<T> next)
    {
        this.next = next;
    }
    public void SetPrev(Node<T> prev)
    {
        this.prev = prev;
    }
    public void Clear()
    {
        next = null; 
        prev = null;
    }
    public T Value => value;
    public Node<T> Next => next;
    public Node<T> Prev => prev;
    public int Priority => priority;
}
