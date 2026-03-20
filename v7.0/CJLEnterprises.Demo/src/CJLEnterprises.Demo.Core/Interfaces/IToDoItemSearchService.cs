using Ardalis.Result;
using CJLEnterprises.Demo.Core.ProjectAggregate;

namespace CJLEnterprises.Demo.Core.Interfaces;

public interface IToDoItemSearchService
{
  Task<Result<ToDoItem>> GetNextIncompleteItemAsync(int projectId);
  Task<Result<List<ToDoItem>>> GetAllIncompleteItemsAsync(int projectId, string searchString);
}
