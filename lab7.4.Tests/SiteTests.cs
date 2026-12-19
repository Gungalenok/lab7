using System.Net;
using System.Text.RegularExpressions;

namespace Lab74.Tests;

public class SiteTests(TestSite site) : IClassFixture<TestSite>
{
    private const string Login = "/Identity/Account/Login";
    private const string Register = "/Identity/Account/Register";
    private const string Logout = "/Identity/Account/Logout";

    private static async Task<HttpResponseMessage> Submit(HttpClient client, string path,
        Dictionary<string, string> fields)
    {
        var html = await client.GetStringAsync(path);
        var token = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(token.Success, "В форме отсутствует защитный токен");
        fields["__RequestVerificationToken"] = token.Groups[1].Value;
        return await client.PostAsync(path, new FormUrlEncodedContent(fields));
    }

    private static async Task SignIn(HttpClient client, string email)
    {
        using var response = await Submit(client, Login, new() { ["Email"] = email, ["Password"] = "123456" });
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal("/", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Главная_ВыводитСписокИПоляФормы()
    {
        using var client = site.CreateClient();
        var html = WebUtility.HtmlDecode(await client.GetStringAsync("/"));
        Assert.Contains("Лабораторная работа №4", html);
        Assert.Contains("элемент 4 списка", html);
        Assert.Contains("type=\"checkbox\"", html);
        Assert.Contains("type=\"radio\"", html);
        Assert.Contains("type=\"password\"", html);
        Assert.Contains("Item 3", html);
    }

    [Fact]
    public async Task Форма_ВыбранныйПунктОстаётсяПослеОтправки()
    {
        using var client = site.CreateClient();
        using var result = await Submit(client, "/", new() { ["item"] = "2" });
        Assert.Equal(HttpStatusCode.Found, result.StatusCode);
        var html = await client.GetStringAsync(result.Headers.Location!);
        Assert.Matches(@"<option\b[^>]*\bselected\b[^>]*>Item 2</option>", html);
    }

    [Fact]
    public async Task Гость_ВидитСсылкиНаВходИРегистрациюНоНеКорзину()
    {
        using var client = site.CreateClient();
        var html = await client.GetStringAsync("/");
        Assert.Contains(Login, html);
        Assert.Contains(Register, html);
        Assert.DoesNotContain("fa-shopping-cart", html);
    }

    [Theory]
    [InlineData("/Product/UserProducts")]
    [InlineData("/Admin")]
    public async Task Гость_ПеренаправляетсяНаВход(string path)
    {
        using var client = site.CreateClient();
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal(Login, response.Headers.Location!.AbsolutePath);
    }

    [Fact]
    public async Task Пользователь_ВидитКорзинуИСвоиТоварыНоНеИмеетДоступаВАдминку()
    {
        using var client = site.CreateClient();
        await SignIn(client, "user@mail.ru");
        var html = await client.GetStringAsync("/Product/UserProducts");
        Assert.Contains("user@mail.ru", html);
        Assert.Contains("fa-shopping-cart", html);
        Assert.Contains(Logout, html);
        using var response = await client.GetAsync("/Admin");
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal("/Identity/Account/AccessDenied", response.Headers.Location!.AbsolutePath);
    }

    [Fact]
    public async Task Администратор_МожетОткрытьАдминку()
    {
        using var client = site.CreateClient();
        await SignIn(client, "admin@mail.ru");
        var html = await client.GetStringAsync("/Admin");
        Assert.Contains("admin@mail.ru", html);
        Assert.Contains("<h1>Администрирование</h1>", html);
    }

    [Fact]
    public async Task Регистрация_НовыйПользовательСразуВходитВСистему()
    {
        using var client = site.CreateClient();
        using var response = await Submit(client, Register, new()
        {
            ["Email"] = "student@example.test",
            ["Password"] = "Demo123!",
            ["ConfirmPassword"] = "Demo123!"
        });
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Contains("student@example.test", await client.GetStringAsync("/Product/UserProducts"));
    }

    [Fact]
    public async Task Регистрация_ПаролиДолжныСовпадать()
    {
        using var client = site.CreateClient();
        using var response = await Submit(client, Register, new()
        {
            ["Email"] = "another@example.test",
            ["Password"] = "Demo123!",
            ["ConfirmPassword"] = "Demo456!"
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Пароли должны совпадать", WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Выход_ВозвращаетНаУказаннуюСтраницуИЗавершаетСеанс()
    {
        using var client = site.CreateClient();
        await SignIn(client, "user@mail.ru");
        using var response = await Submit(client, Logout + "?returnUrl=/Product", new());
        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal("/Product", response.Headers.Location?.OriginalString);
        using var denied = await client.GetAsync("/Product/UserProducts");
        Assert.Equal(Login, denied.Headers.Location!.AbsolutePath);
    }
}
