using Library_Web.Models;
using Library_Web.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Web.Controllers
{
    public class MemberController : Controller
    {
        readonly IMember member;
        public MemberController(IMember member)
        {
            this.member = member;
        }
        // GET: MemberController
        public ActionResult Index()
        {
            var members = member.GetAllMembers()
                .Select(m => new MemberViewModel
                {
                    MemberId = m.MemberId,
                    Name = m.Name,
                    Email = m.Email
                })
                .ToList();

            return View(members);
        }

        // GET: MemberController/Details/5
        public ActionResult Details(int id)
        {
            var m = member.GetAllMembers().FirstOrDefault(x => x.MemberId == id);
            if (m is null) return NotFound();

            var vm = new MemberViewModel
            {
                MemberId = m.MemberId,
                Name = m.Name,
                Email = m.Email
            };

            return View(vm);
        }

        // GET: MemberController/Create
        public ActionResult Create()
        {
            return View(new MemberViewModel());
        }

        // POST: MemberController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MemberViewModel vm, IFormCollection collection)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                member.AddMember(new Member
                {
                    Name = vm.Name,
                    Email = vm.Email
                });

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(vm);
            }
        }

        // GET: MemberController/Edit/5
        public ActionResult Edit(int id)
        {
            var m = member.GetAllMembers().FirstOrDefault(x => x.MemberId == id);
            if (m is null) return NotFound();

            var vm = new MemberViewModel
            {
                MemberId = m.MemberId,
                Name = m.Name,
                Email = m.Email
            };

            return View(vm);
        }

        // POST: MemberController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MemberViewModel vm, IFormCollection collection)
        {
            if (id != vm.MemberId) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            try
            {
                member.UpdateMember(new Member
                {
                    MemberId = vm.MemberId,
                    Name = vm.Name,
                    Email = vm.Email
                });
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(vm);
            }
        }

        // GET: MemberController/Delete/5
        public ActionResult Delete(int id)
        {
            var m = member.GetAllMembers().FirstOrDefault(x => x.MemberId == id);
            if (m is null) return NotFound();

            var vm = new MemberViewModel
            {
                MemberId = m.MemberId,
                Name = m.Name,
                Email = m.Email
            };

            return View(vm);
        }

        // POST: MemberController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                member.DeleteMember(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
