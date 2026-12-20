using System.Data;
using System.Configuration;
using Microsoft.Data.SqlClient;
namespace KutuphaneOtomasyonu;
internal static class Db
{
 static string Cs => ConfigurationManager.ConnectionStrings["KutuphaneDB"].ConnectionString;
 public static DataTable Tablo(string sp, params SqlParameter[] p)
 { using var c=new SqlConnection(Cs); using var a=new SqlCommand(sp,c){CommandType=CommandType.StoredProcedure}; a.Parameters.AddRange(p); using var d=new SqlDataAdapter(a); var t=new DataTable(); d.Fill(t); return t; }
 public static void Calistir(string sp, params SqlParameter[] p)
 { using var c=new SqlConnection(Cs); using var a=new SqlCommand(sp,c){CommandType=CommandType.StoredProcedure}; a.Parameters.AddRange(p); c.Open(); a.ExecuteNonQuery(); }
 public static SqlParameter P(string n,object v)=>new(n,v??DBNull.Value);
}