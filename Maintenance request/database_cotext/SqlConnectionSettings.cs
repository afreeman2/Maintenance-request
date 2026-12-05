using Microsoft.Data.SqlClient;

namespace Maintenance_request.database_cotext;

internal static class SqlConnectionSettings
{
    #region تجهيز اتصال SQL وتحقق الشهادة
    // يضيف اعتماد SQL ويشترط TLS، ثم يمنع تجاوز شهادة الخادم البعيد.
    public static string Create(string connectionTemplate, string userName, string password)
    {
        var connection = new SqlConnectionStringBuilder(connectionTemplate)
        {
            UserID = userName,
            Password = password
        };
        return Normalize(connection.ConnectionString);
    }

    // يراجع الإعدادات المحفوظة أيضًا حتى لا يبقى تجاوز قديم لشهادة خادم بعيد.
    public static string Normalize(string connectionString)
    {
        var connection = new SqlConnectionStringBuilder(connectionString);
        if (string.IsNullOrWhiteSpace(connection.DataSource))
            throw new InvalidOperationException("لم يُحدّد خادم قاعدة البيانات في ملف الاتصال.");

        // نرفض تعطيل تشفير النقل حتى لو ورد ذلك في إعداد قديم.
        if (connection.Encrypt == SqlConnectionEncryptOption.Optional)
            connection.Encrypt = SqlConnectionEncryptOption.Mandatory;

        // الاستثناء للشهادة الذاتية محصور باتصال SQL على الجهاز نفسه.
        if (!IsLocalServer(connection.DataSource))
            connection.TrustServerCertificate = false;
        else if (!connection.ShouldSerialize("TrustServerCertificate")
            && connection.Encrypt != SqlConnectionEncryptOption.Strict)
            connection.TrustServerCertificate = true;

        return connection.ConnectionString;
    }

    // يتعرف على صيغ أسماء المضيف المحلي التي يدعمها SQL Server.
    private static bool IsLocalServer(string dataSource)
    {
        string host = dataSource.Trim();
        if (host.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase)) host = host[4..];
        host = host.Split('\\', ',')[0].Trim();
        return host.Equals(Environment.MachineName, StringComparison.OrdinalIgnoreCase)
            || host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || host.Equals("(local)", StringComparison.OrdinalIgnoreCase)
            || host == "." || host == "127.0.0.1" || host == "::1" || host == "[::1]";
    }
    #endregion
}
