using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services;

public interface ITaskService
{
    List<TaskItem> GetAll();
    TaskItem? GetById(int id);
    TaskItem Create(TaskItem task);
}