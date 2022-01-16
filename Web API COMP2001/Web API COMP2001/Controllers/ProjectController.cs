using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using COMP2001_MVC_2.Models;

namespace COMP2001_MVC_2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProjectController : ControllerBase { 
        [HttpPost]
        public async Task<IActionResult> Create(Project project)
        {
            bool alreadyAdded = await Data.Repository.CreateProject(project);

            if (alreadyAdded)
            {
                return StatusCode(208);
            }
            else {
                return Created("", project.ProjectTitle);
            };

        }

        [Route("{code}")]
        [HttpPut]
        public async Task<IActionResult> Update(int code, Project project)
        {

            await Data.Repository.UpdateProject(code, project);

            return NoContent();
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(Project project)
        {

            await Data.Repository.DeleteProject(project);

            return NoContent();
        }

        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Programme>>> Get()
        //{

        //    try
        //    {
        //        var programmesList = await Data.Repository.GetProgrammes();
        //        return Ok(programmesList);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(418);
        //    }
        //}

        //[Route("{code}")]
        //[HttpGet]
        //public async Task<ActionResult<Programme>> GetProgramme(string code)
        //{

        //    try
        //    {
        //        var programmes = await Data.Repository.GetProgramme(code);
        //        if (programmes == null)
        //        {

        //            return NotFound();

        //        } else { 

        //            return Ok(programmes);  
                
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(418);
        //    }
        //}

    }
}
