using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Queue<string> Queue = new Queue<string>();
    public PriorityQueue<string> PriorityQueue = new PriorityQueue<string>();
    private void Start()
    {
        PriorityQueue.Enqueue("Carlo10", 10);
        PriorityQueue.Enqueue("Marlo6", 6);
        PriorityQueue.Enqueue("Talos8", 8);
        PriorityQueue.Enqueue("Calos1", 1);
        PriorityQueue.Enqueue("Roberto7", 7);
        PriorityQueue.Enqueue("Godofredo4", 4);
        print(PriorityQueue.count);

        print(PriorityQueue.Dequeue());
       print(PriorityQueue.Dequeue());
       print(PriorityQueue.Dequeue());
       print(PriorityQueue.Dequeue());
       print(PriorityQueue.Dequeue());
        print(PriorityQueue.Dequeue());

    }
}
