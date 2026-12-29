using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollectiveMemory.Core.Migrations
{
    /// <inheritdoc />
    public partial class MembersInfoUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "DOZband", "Collective Memory XL" }, "Piano spelen is al sinds haar kindertijd een rode draad in haar leven. In 2024 zette ze haar eerste stappen bij de DOZband. Via DOZ kwam ze vervolgens bij Collective Memory XL terecht. Muziek betekent voor haar zoveel meer dan alleen noten spelen: het raakt, brengt herinneringen tot leven en geeft de ruimte om emoties te voelen en te delen. Bij Collective Memory XL kan ze haar liefde en gevoel voor muziek delen en samen met de band het publiek meenemen op een muzikale reis vol herkenning, warmte en emotie.", new List<string> { "Ludovico Einaudi" }, new List<string> { "Piano" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "DOZband", "Collective Memory XL" }, "Eric is al dertig jaar de vaste stem en gitarist van DOZband, een trouwe waarde die het geluid van de groep mee vorm heeft gegeven. Daarnaast stond hij als zanger-gitarist ook bij Collective Memory, en vandaag zet hij dat verhaal verder bij Collective Memory XL. Wat hem echt drijft zijn meerstemmige harmonieën: het moment waarop stemmen in elkaar vallen en samen meer worden dan de som van de delen. Die passie hoor je in elk nummer dat hij meebrengt.", new List<string> { "Meerstemmige Rock", "Meerstemmige Pop", "'70s" }, new List<string> { "Gitaar", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Bands", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "The Monkey Buttlets Bigband", "Collective Memory XL", "The Augmented Combo", "DOZband" }, new List<string> { "Jazz", "Pop", "Bluesrock", "Bigband" }, new List<string> { "Trommel", "Drum" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "Collective Memory XL" }, "Rudi heeft al tientallen jaren ervaring in de muziekwereld. In de jaren 80 speelde hij bij UNION, met o.a. Peter Vermeersch. Daarna volgden Collective Memory (2006-2025), Dozband (2010-2026) en Piloot, met Bert Villa (2017-2018). Vandaag deelt hij zijn expertise en liefde voor muziek in Collective Memory XL.", new List<string> { "Rock" }, new List<string> { "Gitaar", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "Collective Memory XL", "Black On light", "DOZband" }, "Bert zijn hele leven staat in het teken van muziek. In zijn jonge jaren leerde hij al de fundamenten van muziek in de \"Rockfabriek\" en aan het conservatorium. Hierna bracht hij like-minded mensen samen in muziekcafé \"De Giraf\" en in het heden spendeert hij zijn vrije tijd op zijn bassgitaar onder de vlag van onder andere DOZband, Black On Light en nu dus ook Collective Memory Xl", new List<string> { "Dave Matthews Band", "The Doors" }, new List<string> { "Bass", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "Collective Memory XL" }, "Sven kiest bij Collective Memory XL resoluut voor een old-school warme analoge sound als fundament en ondersteunt mee de vocale harmonieën. Zijn liefde voor pure klank, handgemaakte gear en zijn ervaring met historische orgelklanken als organist en orgelbouwer, aangevuld met diverse gitaarprojecten van partybands tot eigen muziek, maken hem een muzikant die voortdurend met kleur en textuur werkt.", new List<string> { "Stadium Rock" }, new List<string> { "Gitaar", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "Id",
                keyValue: 1,
                column: "AdditionalLinks",
                value: new List<string> { "https://www.facebook.com/permalink.php?story_fbid=pfbid02H5csbRFDDz5zoN9pLhJx4cUTwU7CLDePvozkTyqa7DUGDYYxRdTzN2akM1iAfrL2l&id=61566590114083" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "DOZ-band", "Collective Memory XL" }, "Piano spelen is al sinds haar kindertijd een rode draad in haar leven.In 2024 zette ze haar eerste stappen in een band bij de DOZ band. Via DOZ kwam ze vervolgens bij Collective Memory Xl terecht. Muziek betekent voor haar zoveel meer dan alleen noten spelen: het raakt, brengt herinneringen tot leven en geeft de ruimte om emoties te voelen en te delen. Bij Collective Memory XL kan ze haar liefde en gevoel voor muziek delen en samen met de band het publiek meenemen op een muzikale reis vol herkenning,warmte en emotie.", new List<string> { "Brede Mix van stijlen" }, new List<string> { "Piano" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "DOZ-band", "Collective Memory XL" }, "Eric is al dertig jaar de vaste stem en gitarist van DOZband, een trouwe waarde die het geluid van de groep mee vorm heeft gegeven. Daarnaast stond hij als zanger-gitarst ook bij Collective Memory, en vandaag zet hij dat verhaal verder bij Collective Memory XL. Wat hem echt drijft zijn meerstemmige harmonieën: het moment waarop stemmen in elkaar vallen en samen meer worden dan de som van de delen. Die passie hoor je in elk nummer dat hij mee brengt.", new List<string> { "Meerstemmige Rock", "Meerstemmige Pop", "'70s" }, new List<string> { "Gitaar", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Bands", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "The Monkey Buttlets Bigband", "Collective Memory XL", "The Augmented Combo", "DOZ-band" }, new List<string> { "Jazz", "Pop", "Bluesrock" }, new List<string> { "Trommel", "Drum" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "Collective Memory XL" }, "Rudi heeft al tientallen jaren ervaring in de muziekwereld. In de jaren 80 speelde hij bij UNION, met o.a. Peter Vermeersch. Daarna volgden Collective Memory (2006-2025), The Noise Dikkelvenne (2010-2026) en Piloot, met Bert Villa (2017-2018). Vandaag deelt hij zijn expertise en liefde voor muziek in Collective Memory XL.", new List<string> { "TO BE INSERTED" }, new List<string> { "Gitaar", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "Collective Memory XL", "Black on light", "DOZ-band" }, "Bert zijn hele leven staat in teken van muziek. In zijn jonge jaren leerde hij al de fundamenten van muziek in de \"Rockfabriek \" en aan het conservatorium. Hierna bracht hij like-minded mensen samen in muziekcafé \"De Giraf\" en in het heden spendeert hij zijn vrije tijd op zijn bassgitaar onder de vlag van onder andere DOZband, Black On Light en nu dus ook Collective Memory Xl", new List<string> { "Dave Matthews Band", "The Doors" }, new List<string> { "Bass", "Zang" } });

            migrationBuilder.UpdateData(
                table: "Members",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Bands", "Bio", "FavoriteMusic", "Instruments" },
                values: new object[] { new List<string> { "Collective Memory XL" }, "Sven kiest bij Collective Memory XL resoluut voor een old-school warme analoge sound als fundament en ondersteunt mee de vocale harmonïeën. Zijn liefde voor pure klank, handgemaakte gear en zijn ervaring met historische orgelklanken als organist en orgelbouwer, aangevuld met diverse gitaarprojecten van partybands tot eigen muziek, maken hem een muzikant die voordurend met kleur en textuur werkt.", new List<string> { "TO BE INSERTED" }, new List<string> { "Gitaar", "Vocals" } });

            migrationBuilder.UpdateData(
                table: "Shows",
                keyColumn: "Id",
                keyValue: 1,
                column: "AdditionalLinks",
                value: new List<string> { "https://www.facebook.com/permalink.php?story_fbid=pfbid02H5csbRFDDz5zoN9pLhJx4cUTwU7CLDePvozkTyqa7DUGDYYxRdTzN2akM1iAfrL2l&id=61566590114083" });
        }
    }
}
