using UnityEngine;

public class Task
{
    public enum TaskType
    {
        Buscar,
        Recolectar,
        Derrotar,
        Hablar
    }

    public TaskType Type { get; private set; }
    public string Description { get; private set; }

    public Task(TaskType type, string description)
    {
        Type = type;
        Description = description;
    }

    public string GetTaskMessage()
    {
        switch (Type)
        {
            case TaskType.Buscar:
                return $" Buscar: {Description}";
            case TaskType.Recolectar:
                return $" Recolectar: {Description}";
            case TaskType.Derrotar:
                return $" Derrotar: {Description}";
            case TaskType.Hablar:
                return $" Hablar: {Description}";
            default:
                return "Tarea desconocida.";
        }
    }
}
