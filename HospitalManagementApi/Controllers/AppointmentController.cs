using Asp.Versioning;
using HospitalManagementApi.DTOs.Appointment;
using HospitalManagementApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementApi.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(
            IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAll()
        {
            return Ok(await _appointmentService.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _appointmentService.GetByIdAsync(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateAppointmentDto dto)
        {
            return Ok(await _appointmentService.CreateAsync(dto));
        }

        [HttpPut("{id}/reschedule")]
        public async Task<IActionResult> Reschedule(
            int id,
            UpdateAppointmentDto dto)
        {
            return Ok(await _appointmentService.RescheduleAsync(id, dto));
        }

        [Authorize(Roles = "Admin,Doctor")]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            UpdateAppointmentStatusDto dto)
        {
            return Ok(
                await _appointmentService.UpdateStatusAsync(
                    id,
                    dto.Status));
        }

        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            return Ok(
                await _appointmentService.CancelAsync(id));
        }
    }
}
