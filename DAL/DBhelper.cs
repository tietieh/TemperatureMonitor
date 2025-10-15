using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace DBhelp
{
    /// <summary>
    /// 数据库操作辅助类
    /// 提供数据库连接、SQL执行、参数设置等基础功能
    /// </summary>
    internal class DBhelper
    {
        // 数据库连接字符串
        public static string connstr = "server=.;database=TemperatureMonitor;uid=sa;pwd=123456;TrustServerCertificate=True";
        // 数据库连接对象
        public static SqlConnection conn = null;
        // 数据适配器对象
        public static SqlDataAdapter adp = null;
        // 建立数据库连接
        public static void OpenConn()
        {
            // 如果连接对象为空，创建新连接
            if (conn == null)
            {
                conn = new SqlConnection(connstr);
                conn.Open();
            }
            // 如果连接已关闭，重新打开
            if (conn.State == System.Data.ConnectionState.Closed)
            {
                conn.Open();
            }
            // 如果连接已断开，重新建立连接
            if (conn.State == System.Data.ConnectionState.Broken)
            {
                conn.Close();
            }
        }
        // 准备SQL查询语句
        public static void PrepareSql(string sql)
        {
            OpenConn();
            adp = new SqlDataAdapter(sql, conn);
        }
        // 准备存储过程调用
        public static void PrepareProc(string sql)
        {
            OpenConn();
            adp = new SqlDataAdapter(sql, conn);
            adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        }
        //设置SQL语句参数
        public static void SetParameter(string parameterName, object parameterValue)
        {
            parameterName = "@" + parameterName.Trim();
            if (parameterValue == null)
            {
                parameterValue = DBNull.Value;
            }
            adp.SelectCommand.Parameters.Add(new SqlParameter(parameterName,parameterValue));
        }
        //设置输出参数(非字符串类型)
        public static void SetOutParameter(string parameterName,SqlDbType dbType)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName,dbType);
            sqlParameter.Direction = ParameterDirection.Output;//参数方向：输出
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置输出参数(字符串类型)
        public static void SetOutParameter(string parameterName, SqlDbType dbType,int Size)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
            sqlParameter.Direction = ParameterDirection.Output;//参数方向：输出
            sqlParameter.Size = Size;//字符串长度
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置输入输出参数(非字符串类型)
        public static void SetInOutParameter(string parameterName, object parameterValue, SqlDbType dbType)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
            sqlParameter.Direction = ParameterDirection.InputOutput;//参数方向：输入输出
            sqlParameter.Value = parameterValue;
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置输入输出参数(字符串类型)
        public static void SetInOutParameter(string parameterName, object parameterValue, SqlDbType dbType, int Size)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter(parameterName, dbType);
            sqlParameter.Direction = ParameterDirection.InputOutput;//参数方向：输入输出
            sqlParameter.Size = Size;//字符串长度
            sqlParameter.Value = parameterValue;
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //设置返回值参数
        public static void SetReturnParameter(string parameterName)
        {
            parameterName = "@" + parameterName.Trim();
            SqlParameter sqlParameter = new SqlParameter();
            sqlParameter.ParameterName = parameterName;
            sqlParameter.Direction = ParameterDirection.ReturnValue;
            adp.SelectCommand.Parameters.Add(sqlParameter);
        }
        //获取输出参数的值
        public static object GetParameter(string parameterName)
        {
            parameterName = "@" + parameterName.Trim();
            return adp.SelectCommand.Parameters[parameterName].Value;
        }
        //执行SQL语句
        //非查询
        public static int ExecNonQuery()
        {
            int count = adp.SelectCommand.ExecuteNonQuery();
            conn.Close();
            return count;
        }
        //查询
        public static DataTable ExecQuery()
        {
            DataTable dt = new DataTable();
            adp.Fill(dt);
            conn.Close();
            return dt;
        }
        //查询返回一行一行数据（连接式）
        public static SqlDataReader ExecDataReader()
        {
            return adp.SelectCommand.ExecuteReader(CommandBehavior.CloseConnection);
        }
        //查询表格中第一行第一列数据
        public static object ExecSclar()
        {
            object obj = adp.SelectCommand.ExecuteScalar();
            conn.Close();
            return obj;
        }
    }
}
