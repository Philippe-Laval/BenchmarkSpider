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
        /// <summary>
        /// Shows that the parser can only parse JOIN but not LEFT JOIN
        /// </summary>
        /// <param name="pStr"></param>
        [TestMethod]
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


        /// <summary>
        /// Shows that the parser is not able to parse AS in : AVG(Age) AS average_age or CAST(c.Stadium_ID AS INTEGER)
        /// </summary>
        /// <param name="pStr"></param>
        [TestMethod]
        // GOLD
        [DataRow("SELECT avg(age) ,  min(age) ,  max(age) FROM singer WHERE country  =  'France'")]
        // PREDICTED
        [DataRow("SELECT AVG(Age) AS average_age, MIN(Age) AS minimum_age, MAX(Age) AS maximum_age FROM singer WHERE Country = 'France'")]
        [DataRow("SELECT AVG(Age), MIN(Age), MAX(Age) FROM singer WHERE Country = 'France'")]
        // PREDICTED
        [DataRow("SELECT s.Name, s.Capacity FROM stadium AS s JOIN concert AS c ON CAST(c.Stadium_ID AS INTEGER) = s.Stadium_ID WHERE CAST(c.Year AS INTEGER) > 2013 GROUP BY s.Stadium_ID, s.Name, s.Capacity ORDER BY count(*) DESC LIMIT 1")]
        public void Test2(string pStr)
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

        /// <summary>
        /// Shows that the parser can not parse IN operator : YEAR IN('2014', '2015') but can parse OR operator : YEAR = 2014 OR YEAR = 2015    
        /// </summary>
        /// <param name="pStr"></param>
        [TestMethod]
        // GOLD
        [DataRow("SELECT count(*) FROM concert WHERE YEAR = 2014 OR YEAR = 2015")]
        // PREDICTED
        [DataRow("SELECT count(*) FROM concert WHERE Year IN('2014', '2015')")]
        public void Test3(string pStr)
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

        /// <summary>
        /// Shows that the parser can not parse IN operator : YEAR IN('2014', '2015') but can parse OR operator : YEAR = 2014 OR YEAR = 2015    
        /// </summary>
        /// <param name="pStr"></param>
        [TestMethod]
        // GOLD
        [DataRow("SELECT country FROM singer WHERE age  >  40 INTERSECT SELECT country FROM singer WHERE age  <  30")]
        // PREDICTED
        [DataRow("SELECT Country FROM singer GROUP BY Country HAVING SUM(CASE WHEN Age > 40 THEN 1 ELSE 0 END) > 0 AND SUM(CASE WHEN Age < 30 THEN 1 ELSE 0 END) > 0")]
        public void Test4(string pStr)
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
