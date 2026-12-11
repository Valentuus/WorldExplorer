
using System.Text.Json.Serialization;

namespace WorldExplorer.Models
{
    public class Country
    {
        [JsonPropertyName("cca2")]
        public string? Cca2 { get; set; }

        [JsonPropertyName("cca3")]
        public string? Cca3 { get; set; }

        [JsonPropertyName("name")]
        public CountryName? Name { get; set; }

        [JsonPropertyName("capital")]
        public List<string>? Capital { get; set; }

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("subregion")]
        public string? Subregion { get; set; }

        [JsonPropertyName("population")]
        public long? Population { get; set; }

        [JsonPropertyName("area")]
        public double? Area { get; set; }

        [JsonPropertyName("flags")]
        public CountryFlags? Flags { get; set; }

        [JsonPropertyName("languages")]
        public List<string>? Languages { get; set; }

        [JsonPropertyName("currencies")]
        public List<Currency>? Currencies { get; set; }

        [JsonPropertyName("borders")]
        public List<string>? Borders { get; set; }

        [JsonPropertyName("continents")]
        public List<string>? Continents { get; set; }

        [JsonPropertyName("latlng")]
        public List<double>? LatLng { get; set; }

        [JsonPropertyName("landlocked")]
        public bool? Landlocked { get; set; }

        [JsonPropertyName("sovereign")]
        public bool? Sovereign { get; set; }

        [JsonPropertyName("unMember")]
        public bool? UnMember { get; set; }


        // Properties for displaying country information

        [JsonIgnore]
        public string CommonName =>
            Name?.Common ?? "Unknown country";

        [JsonIgnore]
        public string OfficialName =>
            Name?.Official ?? CommonName;

        [JsonIgnore]
        public string CapitalName =>
            Capital != null && Capital.Count > 0
                ? string.Join(", ", Capital)
                : "Unknown";

        [JsonIgnore]
        public string FlagUrl =>
            Flags?.Png ?? string.Empty;

        [JsonIgnore]
        public string LanguagesText =>
            Languages != null && Languages.Count > 0
                ? string.Join(", ", Languages)
                : "Unknown";

        [JsonIgnore]
        public string CountryId =>
            !string.IsNullOrWhiteSpace(Cca3)
                ? Cca3
                : CommonName;
    }


    public class CountryName
    {
        [JsonPropertyName("common")]
        public string? Common { get; set; }

        [JsonPropertyName("official")]
        public string? Official { get; set; }
    }


    public class CountryFlags
    {
        [JsonPropertyName("png")]
        public string? Png { get; set; }

        [JsonPropertyName("svg")]
        public string? Svg { get; set; }
    }


    public class Currency
    {
        [JsonPropertyName("code")]
        public string? Code { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("symbol")]
        public string? Symbol { get; set; }
    }
}
