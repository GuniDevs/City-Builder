// DELIBERATELY VULNERABLE CODE, only for testing the security scan. Do not use it, and do not merge it.
// The #if keeps it out of the game: SECURITY_SCAN_SAMPLES is never defined.
#if SECURITY_SCAN_SAMPLES
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;

public class InsecureSamples
{
    // CWE-78: OS command injection
    public void RunTool(string command)
    {
        Process.Start("/bin/bash", "-c '" + command + "'");
    }

    // CWE-89: SQL injection
    public void FindPlayer(string name, SqlConnection connection)
    {
        SqlCommand query = new SqlCommand("SELECT * FROM Players WHERE Name = '" + name + "'", connection);
        query.ExecuteReader();
    }

    // CWE-502: insecure deserialization
    public object LoadSave(Stream data)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        return formatter.Deserialize(data);
    }

    // CWE-327: broken cipher
    public object WeakCipher()
    {
        return DES.Create();
    }

    // CWE-918: server-side request forgery
    public string Download(string url)
    {
        WebClient client = new WebClient();
        return client.DownloadString(url);
    }
}
#endif
