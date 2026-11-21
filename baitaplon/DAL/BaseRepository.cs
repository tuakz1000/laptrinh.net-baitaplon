using System;
using System.Data;
using MySqlConnector;

namespace baitaplon.DAL
{
    /// <summary>
    /// Lớp cơ sở cho các DAL (OOP - Kế thừa).
    /// Gom các thao tác SQL dùng chung, giúp tầng DAL không bị lặp code.
    /// </summary>
    public abstract class BaseRepository
    {
        protected DataTable Query(string sql, params MySqlParameter[] parameters)
        {
            return DatabaseHelper.ExecuteReader(sql, parameters);
        }

        protected object Scalar(string sql, params MySqlParameter[] parameters)
        {
            return DatabaseHelper.ExecuteScalar(sql, parameters);
        }

        protected int Execute(string sql, params MySqlParameter[] parameters)
        {
            return DatabaseHelper.ExecuteNonQuery(sql, parameters);
        }

        /// <summary>Cắt ngắn chuỗi trước khi ghi log/trình bày.</summary>
        protected static string CatNgan(string text, int doDaiToiDa)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Length <= doDaiToiDa ? text : text.Substring(0, doDaiToiDa) + "...";
        }

        /// <summary>Chuyển object thành int an toàn (DBNull -> 0).</summary>
        protected static int ToInt(object value)
        {
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }
    }
}
