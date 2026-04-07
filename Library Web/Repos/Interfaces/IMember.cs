using Library_Web.Models;

namespace Library_Web.Repos.Interfaces
{
    public interface IMember
    {
        public List<Member> GetAllMembers();
        public void AddMember(Member member);
        public void UpdateMember(Member member);
        public void DeleteMember(int Id);
    }
}
