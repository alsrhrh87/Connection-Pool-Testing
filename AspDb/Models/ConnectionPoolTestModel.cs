using System.Diagnostics;
using Jp.Co.Spic.CommonLiblary.Db;

namespace AspDb.Models
{
	public class ConnectionPoolTestModel
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string LOC { get; set; }
        public string Message { get; set; }

        private IDBAccessor connection;

        public void Initialize()
        {
            EmployeeId = 0;
            EmployeeName = string.Empty;
            LOC = string.Empty;
            Message = string.Empty;
        }

        public void PoolTest()
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                string result = "";

                for (int i = 0; i < 100; i++)
                {
                    IDBAccessor db = new OracleDBAccessor();

                    sw.Restart();

                    db.Open("");

                    sw.Stop();

                    result += $"{i + 1}回目 : {sw.ElapsedMilliseconds} ms\n";

                    db.Close();
                }

                Message = result;
            }
            catch(Exception ex)
            {
                Message = ex.Message;
            }
        }


    }
}