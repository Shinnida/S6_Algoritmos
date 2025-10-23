using UnityEngine;
using UnityEngine.UI;

public class TaskManager : MonoBehaviour
{
    public Text taskText; 
    public PriorityQueue<Task> taskQueue = new PriorityQueue<Task>();

    private void Start()
    {
        InitTasks();
        ShowCurrentTask();
    }

    void InitTasks()
    {
        taskQueue.Enqueue(new Task(Task.TaskType.Buscar, "una llave antigua"), 3);
        taskQueue.Enqueue(new Task(Task.TaskType.Recolectar, "3 flores mágicas"), 1);
        taskQueue.Enqueue(new Task(Task.TaskType.Derrotar, "al jefe del bosque"), 5);
        taskQueue.Enqueue(new Task(Task.TaskType.Hablar, "con el sabio del pueblo"), 2);

        Debug.Log("Lista de tareas inicializada. Total: " + taskQueue.Count);
    }

    public void CompleteCurrentTask()
    {
        if (taskQueue.Count == 0)
        {
            taskText.text = "¡Todas las tareas completadas!";
            return;
        }

        Task current = taskQueue.Dequeue();
        Debug.Log("Tarea completada: " + current.Description);

        ShowCurrentTask();
    }

    void ShowCurrentTask()
    {
        if (taskQueue.Count > 0)
        {
            Task current = taskQueue.Peek();
            taskText.text = current.GetTaskMessage();
        }
        else
        {
            taskText.text = "No hay más tareas.";
        }
    }
}
