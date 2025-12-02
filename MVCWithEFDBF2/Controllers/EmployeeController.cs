using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Web;
using MVCWithEFDBF2.Models;
using System.Web.Mvc;

namespace MVCWithEFDBF2.Controllers
{
    public class EmployeeController : Controller
    {
        LinqDBEntities1 dc = new LinqDBEntities1();
        // GET: Employee
        public ViewResult DisplayEmployees()
        {
            var Emps = dc.Employees.Where(E => E.Status == true);
            return  View(Emps);

        }
        public ViewResult DisplayEmployee(int Eid)
        {
            var Emp = dc.Employees.Find(Eid);
            return View(Emp);
        }
        [HttpGet]
        public ViewResult AddEmployee()
        {

            ViewBag.Did = new SelectList(dc.Departments, "Did", "Dname");
            return View();
        }
        [HttpPost]
        public RedirectToRouteResult AddEmployee(Employee Emp)
        {
            Emp.Status = true;
            dc.Employees.Add(Emp);
            dc.SaveChanges();


            return RedirectToAction("DisplayEmployees");
        }
        public ViewResult EditEmployee(int Eid)
        {
            var Emp = dc.Employees.Find(Eid);
            ViewBag.Did = new SelectList(dc.Departments, "Did", "Dname", Emp.Did);
            return View(Emp);
        }
        public RedirectToRouteResult UpdateEmployee(Employee Emp)
        {

            Emp.Status = true;
            dc.Entry(Emp).State = EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayEmployees");
        }
        [HttpGet]
        public ViewResult DeleteEmployee(int Eid)
        {
            Employee Emp = dc.Employees.Find(Eid);
            return View(Emp);
        }
        [HttpPost]
        public RedirectToRouteResult DeleteEmployee(Employee Emp)
        {
            //If the requiremnet to the Peramanet Deletion
          //  dc.Employees.Remove(Emp);

            //if the requirement is changing status as false
            dc.Entry(Emp).State= EntityState.Modified;
            dc.SaveChanges();
            return RedirectToAction("DisplayEmployees");
        }

    }
}