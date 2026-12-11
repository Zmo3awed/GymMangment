using AutoMapper;
using GymMangment.Repository.Interfaces;
using GymMangment.Services.Interfaces;
using GymMangment.ViewModels.Member;

namespace GymMangment.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepositry _repo;
        private readonly IMapper _mapper;
        private readonly IMembershipRepositry _membership;
        private readonly IAttachmentService _attachment;
        private const string Folder = "MembersFolder";

        public MemberService(IMemberRepositry repo, IMapper mapper, IMembershipRepositry membership, IAttachmentService attachment)
        {
            _repo = repo;
            _mapper = mapper;
            _membership = membership;
            _attachment = attachment;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct)
        {
            var oldEnough = member.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!oldEnough)
                return false;
            if (await _repo.AnyAsync(m => m.Email == member.Email, ct))
                return false;
            if (await _repo.AnyAsync(m => m.Phone == member.Phone, ct))
                return false;
            if (member.PhotoFile == null) return false;
            // open stream to send it to attachment
            var path = await _attachment
                .UploadAsync(member.PhotoFile.OpenReadStream(), member.PhotoFile.FileName, Folder, ct);
            var entity = _mapper.Map<Entityes.Member>(member);
            entity.Photo = path;
            entity.JoinDate = DateTime.Now;
            var result = await _repo.SaveCreationAsync(entity, ct) > 0;
            if (!result)
            {
                _attachment.DeleteAttachment(FileName: member.PhotoFile.FileName, Folder);
                return false;
            }
            return true;




        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct)
        {
            var now = DateTime.Now.Date;

            var member = await _repo.FirstOrDeafultAsync(m => m.Id == id, ct, true);
            if (member == null) return false;

            var hasActive = await _membership.HasAnyMembershipAsync(
                m => m.MemberId == id && m.StartDate.Date <= now && m.EndDate.Date > now, ct);
            if (hasActive) return false;

            var result = await _repo.DeleteAsync(member, ct) > 0;

            if (result && member.Photo is not null)
                _attachment.DeleteAttachment(member.Photo, Folder);

            return result;
        }

        public async Task<bool> EditMemberAsync(MemberEditViewModel member, CancellationToken ct)
        {
            var Entity = await _repo.FirstOrDeafultAsync(m => m.Id == member.Id, ct, true);
            if (Entity == null)
                return false;
            if (await _repo.AnyAsync(m => m.Email == member.Email && m.Id != member.Id, ct))
                return false;
            if (await _repo.AnyAsync(m => m.Phone == member.Phone && m.Id != member.Id, ct))
                return false;
            _mapper.Map(member, Entity);
            return await _repo.SaveEditedChangesAsync(ct) > 0;


        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct)
        {

            var now = DateTime.Now;
            var member = await _repo.GetMemberByIdWithActiveMembershipAsync(id, now, ct);
            if (member == null)
                return null;
            var membership = member.MemberSupscription.FirstOrDefault();

            var result = _mapper.Map<MemberDetailsViewModel>(member);
            if (membership != null)
            {
                result.MembershipStatus = membership.StartDate <= now ? "Active" : "Upcoming";

            }

            return result;



        }



        public async Task<MemberEditViewModel?> GetMemberForEditAsync(int id, CancellationToken ct)
        {
            var member = await _repo.FirstOrDeafultAsync(m => m.Id == id, ct: ct);

            return member is null ? null : _mapper.Map<MemberEditViewModel>(member);

        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct)
        {
            var result = await _repo.GetAllAsync(ct);
            if (result == null)
                return null!;

            var members = result.Select(m => new MemberViewModel()
            {
                Name = m.Name,
                Id = m.Id,
                Phone = m.Phone,
                Email = m.Email,
                Gender = m.Gender.ToString()
            });

            return members;

        }

        public async Task<string?> GetMemberPhotoAsync(int id, CancellationToken ct)
        {
            return await _repo.GetPhotoPathAsync(id, ct);

        }
    }
}
