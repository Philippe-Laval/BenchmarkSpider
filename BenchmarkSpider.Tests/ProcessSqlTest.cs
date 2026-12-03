using Cyqwel;
using Parlot.Fluent;
using System;
using System.Collections.Generic;
using System.Text;

namespace BenchmarkSpider.Library.Tests
{
    [TestClass]
    public class ProcessSqlTest
    {
        [TestMethod]
        // GOLD
        [DataRow("SELECT count(*) FROM concert WHERE YEAR = 2014 OR YEAR = 2015")]
        // PREDICTED
        [DataRow("SELECT count(*) FROM concert WHERE Year IN('2014', '2015')")]
        // GOLD
        [DataRow("SELECT T2.name ,  count(*) FROM concert AS T1 JOIN stadium AS T2 ON T1.stadium_id  =  T2.stadium_id GROUP BY T1.stadium_id")]
        // PREDICTED
        [DataRow("SELECT s.Name, count(c.concert_ID) FROM stadium AS s LEFT JOIN concert AS c ON c.Stadium_ID = s.Stadium_ID GROUP BY s.Stadium_ID, s.Name")]
        [DataRow("SELECT s.Name, count(*) FROM stadium AS s LEFT JOIN concert AS c ON c.Stadium_ID = s.Stadium_ID GROUP BY s.Stadium_ID, s.Name")]
        [DataRow("SELECT s.Name, count(*) FROM stadium AS s LEFT JOIN concert AS c ON c.Stadium_ID = s.Stadium_ID GROUP BY s.Stadium_ID")]
        [DataRow("SELECT s.Name, count(c.concert_ID) FROM stadium AS s JOIN concert AS c ON c.Stadium_ID = s.Stadium_ID GROUP BY s.Stadium_ID, s.Name")]
        [DataRow("SELECT s.Name, count(*) FROM stadium AS s JOIN concert AS c ON c.Stadium_ID = s.Stadium_ID GROUP BY s.Stadium_ID, s.Name")]
        [DataRow("SELECT s.Name, count(*) FROM stadium AS s JOIN concert AS c ON c.Stadium_ID = s.Stadium_ID GROUP BY s.Stadium_ID")]
        public void Test1(string pStr)
        {
            string dbDir = @"C:\CodeGithubPerso\BenchmarkSpider\BenchmarkSpider.Library\spider\database";
            string dbId = "concert_singer";
            var dbPath = Path.Combine(dbDir, dbId, dbId + ".sqlite");

            SqlSchema schema = SqlSchema.GetSchemasFromSqlite(dbPath);

            ParsedSql? pSql = null;

            try
            {
                pSql = SqlParser.GetSql(schema, pStr);
            }
            catch (Exception e)
            {
                Assert.Fail($"Error parsing {pStr} : {e}");
            }

            Assert.IsNotNull(pSql);
        }

    }
}
