using System;



public class PriorityQueueNode
{
    public string Name { get; set; }
    public int Priority { get; set; }   

    public PriorityQueueNode(string name, int priority)
    {
        Name = name;
        Priority = priority;
    }
}
public class MinHeapPriorityQueue
{
    private List<PriorityQueueNode> heap = new List<PriorityQueueNode>();
    public void Insert(string name,int priority)
    {
        var newNode = new PriorityQueueNode(name, priority);
        heap.Add(newNode);
        HeapifyUp(heap.Count - 1);
    }

    public PriorityQueueNode ExtractMin()
    {
        if (heap.Count == 0) throw new InvalidOperationException("Heap is empty.");
        var minNode = heap[0];
        heap[0] = heap[heap.Count - 1];
        heap.RemoveAt(heap.Count - 1);
        HeapifyDown(0);

        return minNode;

    }

    public PriorityQueueNode Peek()
    {
        if(heap.Count == 0) throw new InvalidOperationException("Heap is empty.");
        return heap[0];
    }


    
    private void HeapifyUp(int index)
    {
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            if (heap[index].Priority >= heap[parentIndex].Priority) break;
            (heap[index], heap[parentIndex]) = (heap[parentIndex], heap[index]); // Swap
            index = parentIndex;
        }
    }
    private void HeapifyDown(int index)
    {
    
        while (index < heap.Count)
        {
            int leftChildIndex = 2 * index + 1;
            int rightChildIndex = 2 * index + 2;
            int smallestIndex = index;

            if (leftChildIndex < heap.Count && heap[leftChildIndex].Priority < heap[smallestIndex].Priority)
                smallestIndex = leftChildIndex;

            if (rightChildIndex < heap.Count && heap[rightChildIndex].Priority < heap[smallestIndex].Priority)
                smallestIndex = rightChildIndex;

            if (smallestIndex == index) break;

            (heap[index], heap[smallestIndex]) = (heap[smallestIndex], heap[index]);
            index = smallestIndex;
        }
    }
   
}

public class Program
{
    public static void Main()
    {
        MinHeapPriorityQueue pq = new MinHeapPriorityQueue();

        Console.WriteLine("Inserting elements into the Priority Queue...\n");

        Console.WriteLine("Inserting (Task 1, 5)");
        Console.WriteLine("Inserting (Task 2, 3)");
        Console.WriteLine("Inserting (Task 3, 4)");
        Console.WriteLine("Inserting (Task 4, 1)");
        Console.WriteLine("Inserting (Task 5, 2)");

        pq.Insert("Task 1", 5);
        pq.Insert("Task 2", 3);
        pq.Insert("Task 3", 4);
        pq.Insert("Task 4", 1);
        pq.Insert("Task 5", 2);

        // Peek the minimum priority element
        Console.WriteLine("\nPeek Minimum Priority Element: Name = " + pq.Peek().Name + ", Priority = " + pq.Peek().Priority);

        // Extract elements based on priority
        Console.WriteLine("\nExtracting elements from the Priority Queue:");
        var extractedNode = pq.ExtractMin();
        Console.WriteLine("\nExtracted Element: Name = " + extractedNode.Name + ", Priority = " + extractedNode.Priority);

        extractedNode = pq.ExtractMin();
        Console.WriteLine("Extracted Element: Name = " + extractedNode.Name + ", Priority = " + extractedNode.Priority);

        extractedNode = pq.ExtractMin();
        Console.WriteLine("Extracted Element: Name = " + extractedNode.Name + ", Priority = " + extractedNode.Priority);

        extractedNode = pq.ExtractMin();
        Console.WriteLine("Extracted Element: Name = " + extractedNode.Name + ", Priority = " + extractedNode.Priority);

        extractedNode = pq.ExtractMin();
        Console.WriteLine("Extracted Element: Name = " + extractedNode.Name + ", Priority = " + extractedNode.Priority);



        Console.ReadKey();
    }
}
