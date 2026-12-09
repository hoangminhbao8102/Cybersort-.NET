using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.SignalR;
using NhanVienRealtime.Models.DTO;

namespace NhanVienRealtime.Hubs;

public class NhanVienHub(IHttpClientFactory factory) : Hub
{
    private const string Api = "QuanLyNhanVienApi/";
    private static readonly SemaphoreSlim WritesAndSnapshots = new(1, 1);
    private readonly HttpClient http = factory.CreateClient("api-nhanvien");

    private static async Task InOrder(Func<Task> work)
    {
        await WritesAndSnapshots.WaitAsync();
        try { await work(); }
        finally { WritesAndSnapshots.Release(); }
    }

    private static void Check(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
            throw new HubException($"API nhân viên trả về HTTP {(int)response.StatusCode}.");
    }

    private static void Validate(NhanVienWSDTO nv)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(nv, new ValidationContext(nv), errors, true))
            throw new HubException(string.Join(" ", errors.Select(e => e.ErrorMessage)));
        var factor = NhanVienWSDTO.HeSo(nv.ChucVu);
        if (factor > 0)
            nv.HeSoChucVu = factor;
    }

    private async Task BroadcastList()
    {
        using var response = await http.GetAsync(Api + "LayDanhSachNhanVien");
        Check(response);
        var rows = await response.Content.ReadFromJsonAsync<NhanVienWSDTO[]>();
        await Clients.All.SendAsync("ReceiveAllNhanVien", rows ?? []);
    }

    private async Task BroadcastDetail(int ma)
    {
        using var response = await http.GetAsync(Api + $"LayThongTinNhanVien?maNhanVien={ma}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            await Clients.All.SendAsync("NhanVienNotFound", ma);
            return;
        }
        Check(response);
        var nv = await response.Content.ReadFromJsonAsync<NhanVienWSDTO>();
        if (nv is null) throw new HubException("API trả về dữ liệu trống.");
        await Clients.All.SendAsync("ReceiveNhanVien", nv);
    }

    public Task GetAllNhanVien() => InOrder(BroadcastList);
    public Task GetNhanVienById(int ma) => InOrder(() => BroadcastDetail(ma));

    public Task InsertNhanVien(NhanVienWSDTO nv) => InOrder(async () =>
    {
        Validate(nv);
        if (NhanVienWSDTO.HeSo(nv.ChucVu) == 0) throw new HubException("Chức vụ không hợp lệ.");
        using var existing = await http.GetAsync(Api + $"LayThongTinNhanVien?maNhanVien={nv.MaNhanVien}");
        if (existing.IsSuccessStatusCode) throw new HubException("Mã nhân viên đã tồn tại.");
        if (existing.StatusCode != HttpStatusCode.NotFound) Check(existing);
        using var response = await http.PostAsJsonAsync(Api + "ThemNhanVien", nv);
        Check(response);
        await BroadcastList();
    });

    public Task UpdateNhanVien(NhanVienWSDTO nv) => InOrder(async () =>
    {
        Validate(nv);
        using var response = await http.PutAsJsonAsync(Api + $"CapNhatThongTinNhanVien?maNhanVien={nv.MaNhanVien}", nv);
        if (response.StatusCode == HttpStatusCode.NotFound)
            await Clients.All.SendAsync("NhanVienNotFound", nv.MaNhanVien);
        Check(response);
        await BroadcastDetail(nv.MaNhanVien);
        await BroadcastList();
    });

    public Task DeleteNhanVien(int ma) => InOrder(async () =>
    {
        using var response = await http.DeleteAsync(Api + $"XoaNhanVien?maSinhVien={ma}");
        Check(response);
        await Clients.All.SendAsync("NhanVienDeleted", ma);
        await BroadcastList();
    });

    public Task EditingNhanVien(NhanVienWSDTO nv) =>
        Clients.All.SendAsync("ReceiveEditingNhanVien", Context.ConnectionId, nv);
}
