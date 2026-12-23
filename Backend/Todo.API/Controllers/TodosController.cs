using MediatR;
using Microsoft.AspNetCore.Mvc;
using Todo.Application.Features;

namespace Todo.API.Controllers;

[ApiController]
[Route("api/todos")]
public class TodosController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await mediator.Send(new GetTodosQuery()));

    [HttpPost]
    public async Task<IActionResult> Create(CreateTodoCommand command)
    {
        var item = await mediator.Send(command);
        return Created($"/api/todos/{item.Id}", item);                 // 201
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTodoCommand command) =>
        await mediator.Send(command with { Id = id }) ? NoContent() : NotFound();

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) =>
        await mediator.Send(new DeleteTodoCommand(id)) ? NoContent() : NotFound();
}