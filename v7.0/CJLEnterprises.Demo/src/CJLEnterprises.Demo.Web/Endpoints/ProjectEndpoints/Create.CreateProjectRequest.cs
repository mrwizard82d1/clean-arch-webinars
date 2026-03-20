using System.ComponentModel.DataAnnotations;

namespace CJLEnterprises.Demo.Web.Endpoints.ProjectEndpoints;

public class CreateProjectRequest
{
  public const string Route = "/Projects";

  [Required]
  public string? Name { get; set; }
}
