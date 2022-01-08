using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace COMP2001_MVC_2.Data
{
    public static class Repository
    {
        public static async Task<bool> CreateProgramme(Programme programme)
        {
            try
            {
                var context = new COMP2001_HJenkinsContext();

                using (context)
                {
                    bool alreadyInDatabase = await context.Programmes.AnyAsync(b => b.ProgrammeCode == programme.ProgrammeCode);

                    await context.Database.ExecuteSqlRawAsync("EXECUTE Create_Programme @p0, @p1", parameters: new[] { programme.ProgrammeCode, programme.ProgrammeTitle });


                    return alreadyInDatabase;

                }


            }
            catch (Exception e)
            {
                Console.WriteLine("{0} Exception caught.", e);
                return false;
            }

        }

        public static async Task UpdateProgramme(string code, Programme programme)
        {
            try
            {
                var context = new COMP2001_HJenkinsContext();

                using (context)
                {
                    await context.Database.ExecuteSqlRawAsync("EXECUTE Update_Programme @p0, @p1", parameters: new[] { code, programme.ProgrammeTitle });
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("{0} Exception caught.", e);
            }

        }

        public static async Task DeleteProgramme(string code)
        {
            try
            {
                var context = new COMP2001_HJenkinsContext();

                using (context)
                {
                    await context.Database.ExecuteSqlRawAsync("EXECUTE Delete_Programme @p0", parameters: new[] { code });
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("{0} Exception caught.", e);
            }

        }
        public static async Task<IEnumerable<Programme>> GetProgrammes()
        {
            try
            {
                var context = new COMP2001_HJenkinsContext();

                using (context)
                {
                    var allProgrammes = await context.Programmes.ToArrayAsync();
                    return allProgrammes;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("{0} Exception caught.", e);
                return null;
            }

        }

        public static async Task<Programme> GetProgramme(string code)
        {
            try
            {
                var context = new COMP2001_HJenkinsContext();

                using (context)
                {
                    var programme = await context.Programmes.SingleAsync(b => b.ProgrammeCode == code);
                    return programme;
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("{0} Exception caught.", e);
                return null;
            }

        }
    }
}
