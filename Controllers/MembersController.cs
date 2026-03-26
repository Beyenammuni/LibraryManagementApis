using AutoMapper;
using LibraryManagementTask.Data.CategoriesDtos;
using LibraryManagementTask.Dtos.MembersDtos;
using LibraryManagementTask.Models;
using LibraryManagementTask.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementTask.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MembersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IMembersService _membersService;
        public MembersController(IMapper mapper, IMembersService membersService)
        {
            _mapper = mapper;
            _membersService = membersService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _membersService.GetAllMembersAsync();
            var dto = _mapper.Map<IEnumerable<MembersDetailsDto>>(members);
            return Ok(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] MembersCreateDto members)
        {
            var newDto = _mapper.Map<MembersCreateDto, Member>(members);
            await _membersService.AddMemberAsync(newDto);
            return Ok(newDto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] MembersDetailsDto member)
        {
            var existingMember = await _membersService.GetMemberByIdAsync(id);
            if (existingMember == null)
            {
                return NotFound();
            }
            var updatedMember = _mapper.Map(member, existingMember);
            await _membersService.UpdateMemberAsync(updatedMember);
            return Ok(updatedMember);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingMember = await _membersService.GetMemberByIdAsync(id);
            if (existingMember == null)
            {
                return NotFound();
            }
           
            await _membersService.DeleteMemberAsync(existingMember);
            return Ok(existingMember);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var member = await _membersService.GetMemberByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return Ok(member);
        }
    }
}

