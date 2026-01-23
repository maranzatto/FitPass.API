using FitPass.Api.Controllers.Admin.Requests;
using FitPass.Application.DTOs.Admin.Students;
using FitPass.Application.UseCases.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/v1/admin/students")]
[Authorize(Roles = "Admin")]
public class StudentController : ControllerBase
{
    private readonly CreateStudentUseCase _createStudentUseCase;
    private readonly GetByIdUseCase _getByIdUseCase;
    private readonly GetAllStudentsUseCase _getAllStudentsUseCase;
    private readonly DesactivateStudentUseCase _desactivateStudentUseCase;
    private readonly ReactiveStudentUseCase _reactiveStudentUseCase;

    public StudentController(
        CreateStudentUseCase createStudentUseCase,
        GetByIdUseCase getByIdUseCase,
        GetAllStudentsUseCase getAllStudentsUseCase,
        DesactivateStudentUseCase desactivateStudentUseCase,
        ReactiveStudentUseCase reactiveStudentUseCase)
    {
        _createStudentUseCase = createStudentUseCase ?? throw new ArgumentNullException(nameof(createStudentUseCase));
        _getByIdUseCase = getByIdUseCase ?? throw new ArgumentNullException(nameof(getByIdUseCase));
        _getAllStudentsUseCase = getAllStudentsUseCase ?? throw new ArgumentNullException(nameof(getAllStudentsUseCase));
        _desactivateStudentUseCase = desactivateStudentUseCase ?? throw new ArgumentNullException(nameof(desactivateStudentUseCase));
        _reactiveStudentUseCase = reactiveStudentUseCase ?? throw new ArgumentNullException(nameof(reactiveStudentUseCase));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var command = new CreateStudentCommand(
            request.Name,
            request.Email,
            request.Document,
            request.PhoneNumber,
            request.BirthDate,
            request.Gender
        );

        var id = await _createStudentUseCase.Execute(command);

        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var student = await _getByIdUseCase.Execute(id);
        return Ok(student);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _getAllStudentsUseCase.Execute();
        return Ok(students);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Desactivate(Guid id)
    {
        await _desactivateStudentUseCase.Execute(id);
        return NoContent();
    }

    [HttpPost("{id}/restore")]
    public async Task<IActionResult> Restore(Guid id)
    {
        await _reactiveStudentUseCase.Execute(id);
        return NoContent();
    }
}
