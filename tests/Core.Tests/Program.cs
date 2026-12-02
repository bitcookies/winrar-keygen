using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using WinRarKeygenGui.Core;
using WinRarKeygenGui.Services;

static class Tests
{
    static int checks;
    static void Check(bool value, string message) { checks++; if (!value) throw new Exception(message); }
    static void Throws<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { checks++; return; }
        throw new Exception("Expected " + typeof(T).Name);
    }
    static BigInt Sample(BigInt order, params BigInteger[] values)
    {
        int index = 0;
        var result = WinRarKeygenCore.SampleNonzeroScalar(order, bytes => {
            Check(index < values.Length, "Sampler did not terminate");
            Array.Clear(bytes);
            Check(values[index++].TryWriteBytes(bytes, out _, isUnsigned: true), "Candidate too large");
        });
        Check(index == values.Length, "Invalid candidate accepted");
        return result;
    }
    static uint Crc(byte[] bytes)
    {
        uint crc = uint.MaxValue;
        foreach (byte b in bytes) { crc ^= b; for (int i=0;i<8;i++) crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xedb88320u : 0u); }
        return crc;
    }
    static readonly WinRarKeygenGui.Core.ECPoint PublicKey = WinRarConfig.G.Multiply(WinRarConfig.PrivateKey);
    static bool Verify(string item, string message)
    {
        var s = new BigInt(item.Substring(2,60)); var r = new BigInt(item.Substring(62,60));
        var digest = SHA1.HashData(Encoding.UTF8.GetBytes(message));
        byte[] hash = new byte[30];
        for(int i=0;i<20;i++) hash[i] = digest[i/4*4+3-i%4];
        new byte[]{0x43,0x8d,0xfd,0x0f,0x7c,0x3c,0xe3,0xb4,0xd1,0x1b}.CopyTo(hash,20);
        var point = WinRarConfig.G.Multiply(s).Add(PublicKey.Multiply(r));
        return (new BigInt(false,point.X.Dump(),true) + new BigInt(false,hash,true)) % WinRarConfig.Order == r;
    }
    static void Generation()
    {
        using var fixtures = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"fixtures.json")));
        foreach(var f in fixtures.RootElement.EnumerateArray())
        {
            string S(string key) => f.GetProperty(key).GetString()!;
            var mode = S("encoding") == "ascii" ? KeyEncoding.ASCII : KeyEncoding.UTF8;
            var input = WinRarKeygenCore.ProcessEncoding(S("input_user"),S("input_license"),mode);
            var info = WinRarKeygenCore.GenerateRegisterInfo(input.user,input.license);
            Check(info.UID == S("uid") && info.Items[0] == S("item0") && info.Items[3] == S("item3"),"CLI fixed fields differ");
            Check(info.Checksum == Crc(Encoding.UTF8.GetBytes(info.LicenseType+info.UserName+string.Concat(info.Items))),"CRC32 mismatch");
            Check(info.HexData.Length == 378 && info.HexData.EndsWith(info.Checksum.ToString("D10",CultureInfo.InvariantCulture)),"Record layout");
            Check(Verify(info.Items[1],info.LicenseType),"License signature");
            Check(Verify(info.Items[2],info.UserName+info.Items[0]),"User signature");
            Check(!Verify(info.Items[1],info.LicenseType+"tampered"),"Tampered license accepted");
            Check(!Verify(info.Items[2],info.UserName+"tampered"+info.Items[0]),"Tampered user accepted");
            var bytes = WinRarKeygenCore.BuildRegFileBytes(info,mode);
            string text = Encoding.UTF8.GetString(bytes);
            Check(!bytes.AsSpan().StartsWith(new byte[]{239,187,191}),"Unexpected BOM");
            var lines = text.Split("\r\n");
            Check(lines.Length == 12 && lines[1] == S("user") && lines[2] == S("license"),"File headers or CRLF");
            Check(lines.Skip(4).Take(7).All(l => l.Length == 54),"Line lengths");
            Check(WinRarKeygenCore.BuildDisplayText(info,input.displayUser,input.displayLicense).Contains(info.UID),"Display UID");
            var again = WinRarKeygenCore.GenerateRegisterInfo(input.user,input.license);
            Check(again.UID == info.UID && again.HexData != info.HexData,"Unexpected repeated signature");
        }
        Throws<InvalidOperationException>(()=>WinRarKeygenCore.ProcessEncoding("測試","License",KeyEncoding.ASCII));
        Throws<InvalidOperationException>(()=>WinRarKeygenCore.ProcessEncoding("User","測試",KeyEncoding.ASCII));
        Check(WinRarKeygenCore.ProcessEncoding("utf8:測試","utf8:授權",KeyEncoding.UTF8).user == "utf8:測試","Duplicate UTF8 prefix");
    }
    static void Languages()
    {
        var original = CultureInfo.CurrentUICulture;
        try {
            foreach(var locale in new[]{"zh-HK","zh-MO","zh-TW","zh-Hant","zh-Hant-HK"}) {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(locale);
                Check(AppSettings.ResolveSystemLanguageMode()=="zh-HK","Traditional locale "+locale);
            }
            foreach(var locale in new[]{"zh-CN","zh-SG","zh-Hans"}) {
                CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(locale);
                Check(AppSettings.ResolveSystemLanguageMode()=="zh-CN","Simplified locale");
            }
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("fr-FR");
            Check(AppSettings.ResolveSystemLanguageMode()=="en-US","English fallback");
        } finally { CultureInfo.CurrentUICulture=original; }
        Check(AppSettings.NormalizeLanguageMode("zh-HK")=="zh-HK","Saved HK preference");
        Check(AppSettings.NormalizeLanguageMode("unknown")=="System","Unknown preference");
        Check(AppText.FromLanguageMode("zh-HK")==AppText.HongKongChinese,"HK text selection");
        foreach(var text in new[]{AppText.English,AppText.SimplifiedChinese,AppText.HongKongChinese})
            foreach(var p in typeof(AppText).GetProperties().Where(p=>p.PropertyType==typeof(string)))
                Check(!string.IsNullOrWhiteSpace((string?)p.GetValue(text)),"Missing translation: "+p.Name);
        Check(AppText.HongKongChinese.Saved=="已儲存" && AppText.HongKongChinese.Username=="用戶名稱","Hong Kong terminology");
        var settings = JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(new AppSettings {LanguageMode="zh-HK"}));
        Check(settings?.LanguageMode=="zh-HK","Settings round trip");
    }
    public static int Main()
    {
        try {
            var n = WinRarConfig.Order;
            Check(Sample(n,0,n.Value,n.Value+1,n.Value-1)==new BigInt(n.Value-1),"Boundary sampling");
            Check(Sample(n,1)==new BigInt(BigInteger.One),"Lower boundary");
            Check(Sample(new BigInt(new BigInteger(17)),240)==new BigInt(new BigInteger(16)),"High bit mask");
            Check(Sample(new BigInt(new BigInteger(256)),255)==new BigInt(new BigInteger(255)),"Byte boundary");
            foreach(int invalid in new[]{-1,0,1}) Throws<ArgumentOutOfRangeException>(()=>WinRarKeygenCore.SampleNonzeroScalar(new BigInt(new BigInteger(invalid)),_=>throw new Exception("Source called")));
            Throws<CryptographicException>(()=>WinRarKeygenCore.SampleNonzeroScalar(n,_=>throw new CryptographicException()));
            Generation(); Languages(); Console.WriteLine($"Passed {checks} checks.");return 0;
        } catch(Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
