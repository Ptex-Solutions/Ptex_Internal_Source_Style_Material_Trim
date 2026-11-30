using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StyleInbound
{
    public class DataAccess
    {
        public SqlConnection conn { get; set; }
        public SqlCommand cmd { get; set; }
        public DataAccess(string conn)
        {
            this.conn = new SqlConnection(conn);
            this.cmd = new SqlCommand();
            if (this.conn != null && this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            this.cmd.Connection = this.conn;
        }
        public DataTable GetDataTable(string query)
        {
            DataTable dt = new DataTable();
            this.cmd.CommandText = query;
            SqlDataAdapter da = new SqlDataAdapter(this.cmd);
            this.cmd.CommandTimeout = 5000;
            da.Fill(dt);
            return dt;
        }
        public int ExecuteNonQuery(string query)
        {
            int rowsAffected = 0;
            this.cmd.CommandText = query;
            rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected;
        }
        public Object ExecuteScalar(string query)
        {
            Object scalarValue = 0;
            this.cmd = new SqlCommand(query);
            scalarValue = cmd.ExecuteScalar();
            return scalarValue;
        }
    }
}
