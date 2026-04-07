using Library_Web.Models;
using Library_Web.Repos.Interfaces;

namespace Library_Web.Repos
{
    public class MemberRepo : IMember
    {
        readonly AppDbContext _db;
        public MemberRepo(AppDbContext db)
        {
            _db = db;
        }
        public void AddMember(Member member)
        {
            _db.Members.Add(member);
            _db.SaveChanges();
        }

        public void DeleteMember(int Id)
        {
            var temp = _db.Members.Find(Id);
            if (temp != null) 
            _db.Members.Remove(temp);
            else
            _db.SaveChanges();
        }

        public List<Member> GetAllMembers()
        {
            return _db.Members.ToList();
        }

        public void UpdateMember(Member member)
        {
            _db.Members.Update(member);
            _db.SaveChanges();
        }
    }
}
