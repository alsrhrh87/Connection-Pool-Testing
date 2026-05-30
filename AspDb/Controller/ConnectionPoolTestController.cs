using AspDb.Models;
using Microsoft.AspNetCore.Mvc;
 
namespace AspDb.Controllers
{
    public class ConnectionPoolTestController : Controller
    {
       
        public ActionResult Index()
        {
            ConnectionPoolTestModel model = new ConnectionPoolTestModel();

            return View("Index", model);
        }

        [HttpPost]
        [Route("/ConnectionPoolTest/Add")]
        public ActionResult AddData(ConnectionPoolTestModel model)
        {
            model.PoolTest();
            return View("Index", model);
        }

    }
}