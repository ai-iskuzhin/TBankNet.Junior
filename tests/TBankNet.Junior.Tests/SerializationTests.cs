using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TBankNet.Junior.Tests;

public sealed class SerializationTests
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    [Fact]
    public void SchoolCards_deserialize_full_response()
    {
        const string json = """
        {
          "cards": [
            {
              "date": "2024-09-18T10:00:00Z",
              "uid": "D000B111",
              "school": "Гимназия №1",
              "class": "11 А",
              "childBirthDate": "2016-10-15",
              "childLastName": "Иванов",
              "childFirstName": "Иван",
              "childMiddleName": "Иванович",
              "parentLastName": "Петров",
              "parentFirstName": "Петр",
              "parentMiddleName": "Петрович",
              "parentPhone": "+79998880000",
              "externalId": "external",
              "pan": "4444444444446666",
              "hpan": "07b38fdf1dd1dc4b16b90cc0ab4260d0c41676d5176b10515d1ca53388f3c512"
            }
          ]
        }
        """;

        var response = JsonSerializer.Deserialize<TBankJuniorSchoolCardsResponse>(json, Options);

        var card = Assert.Single(response!.Cards);
        Assert.Equal("D000B111", card.Uid);
        Assert.Equal("11 А", card.Class);                 // поле "class"
        Assert.Equal("2016-10-15", card.ChildBirthDate);
        Assert.Equal("Иван", card.ChildFirstName);
        Assert.Equal("+79998880000", card.ParentPhone);
        Assert.Equal("4444444444446666", card.Pan);
        Assert.Equal("07b38fdf1dd1dc4b16b90cc0ab4260d0c41676d5176b10515d1ca53388f3c512", card.Hpan);
        Assert.Equal(new DateTimeOffset(2024, 9, 18, 10, 0, 0, TimeSpan.Zero), card.Date);
    }

    [Fact]
    public void Schools_deserialize_full_response()
    {
        const string json = """
        {
          "schools": [
            {
              "id": 1,
              "form": "МАОУ",
              "type": "СОШ",
              "number": "1",
              "name": "им.А.М.Горького",
              "city": "Уфа",
              "externalId": "external id",
              "created": "2024-10-10T10:00:00Z",
              "updated": "2024-10-10T10:00:00Z"
            }
          ]
        }
        """;

        var response = JsonSerializer.Deserialize<TBankJuniorSchoolsResponse>(json, Options);

        var school = Assert.Single(response!.Schools);
        Assert.Equal(1, school.Id);
        Assert.Equal("МАОУ", school.Form);
        Assert.Equal("Уфа", school.City);
        Assert.Equal(new DateTimeOffset(2024, 10, 10, 10, 0, 0, TimeSpan.Zero), school.Created);
    }

    [Fact]
    public void CreateSchools_request_serializes_camelCase()
    {
        var request = new TBankJuniorCreateSchoolsRequest
        {
            Schools = new[]
            {
                new TBankJuniorSchoolToCreate { Form = "МАОУ", Type = "СОШ", Number = "1", Name = "Школа", City = "Уфа" },
            },
        };

        var json = JsonSerializer.Serialize(request, Options);

        Assert.Contains("\"schools\":", json);
        Assert.Contains("\"form\":\"МАОУ\"", json);
        Assert.Contains("\"city\":\"Уфа\"", json);
        Assert.DoesNotContain("externalId", json);   // null пропускается
    }

    [Theory]
    [InlineData("""{ "cards": null }""")]
    [InlineData("{}")]
    public void SchoolCards_null_or_missing_list_normalizes_to_empty(string json)
    {
        var response = JsonSerializer.Deserialize<TBankJuniorSchoolCardsResponse>(json, Options);

        Assert.NotNull(response!.Cards);      // не null — безопасно для foreach/.Count
        Assert.Empty(response.Cards);
    }

    [Fact]
    public void Schools_null_list_normalizes_to_empty()
    {
        var response = JsonSerializer.Deserialize<TBankJuniorSchoolsResponse>("""{ "schools": null }""", Options);

        Assert.NotNull(response!.Schools);
        Assert.Empty(response.Schools);
    }

    [Fact]
    public void CreateSchools_response_deserializes_ids()
    {
        const string json = """{ "schools": [ { "id": 1 }, { "id": 2 } ] }""";

        var response = JsonSerializer.Deserialize<TBankJuniorCreateSchoolsResponse>(json, Options);

        Assert.Equal(new long[] { 1, 2 }, response!.Schools.Select(s => s.Id));
    }
}
