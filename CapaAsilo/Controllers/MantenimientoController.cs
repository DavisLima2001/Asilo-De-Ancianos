using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CapaEntidad1;
using CapaNegocio;

namespace CapaAsilo.Controllers
{
    public class MantenimientoController : Controller
    {
        // GET: Mantenimiento
        public ActionResult Usuarios()
        {
            return View();
        }
        public ActionResult Especialista()
        {
            return View();
        }
        public ActionResult Especialidad()
        {
            return View();
        }
        public ActionResult Turno()
        {
            return View();
        }
        public ActionResult EstadoCita()
        {
            return View();
        }
        public ActionResult Fundacion() { 
            return View();
        }
        public ActionResult Mes()
        {
            return View();
        }

        [HttpGet]
        public ActionResult ListarUsuarios()
        {

            List<Usuario> olista = new List<Usuario>();

            olista = new CN_Usuario().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }

        //Especialidad
        [HttpGet]
        public ActionResult ListarEspecialidad()
        {

            List<Especialidad> olista = new List<Especialidad>();

            olista = new CN_Especialidad().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }
        // especialista
        [HttpGet]
        public ActionResult ListarEspecialista()
        {

            List<Especialista> olista = new List<Especialista>();

            olista = new CN_Especialista().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }

        //Turno

        [HttpGet]
        public ActionResult ListarTurno()
        {

            List<Turno> olista = new List<Turno>();

            olista = new CN_Turno().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }

        //estados de citas
        [HttpGet]
        public ActionResult ListarEstados()
        {

            List<Estado> olista = new List<Estado>();

            olista = new CN_Estados().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public ActionResult ListarFundacion()
        {

            List<Fundacion> olista = new List<Fundacion>();

            olista = new CN_Fundacion().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult ListarMeses()
        {

            List<Mes> olista = new List<Mes>();

            olista = new CN_Mes().Listar();


            return Json(new { data = olista }, JsonRequestBehavior.AllowGet);
        }


    }
}