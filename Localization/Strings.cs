// Maki Dice (Windows)
// github.com/andrewmichaelpowell

using System;
using System.Collections.Generic;
using System.Globalization;

namespace MakiDice.Localization;

public static class Strings
{
    private sealed record StringTable(
        string Calculator,
        string Clear,
        string Delete,
        string Dice,
        string Difficulty,
        string Roll,
        string Successes,
        bool IsRightToLeft = false);

    private static readonly StringTable Default = new(
        Calculator: "Calculator",
        Clear: "Clear",
        Delete: "Delete",
        Dice: "Dice",
        Difficulty: "Difficulty",
        Roll: "Roll",
        Successes: "Successes");

    private static readonly Dictionary<string, StringTable> Tables = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = Default,
        ["ar"] = new("الآلة الحاسبة", "مسح", "حذف", "النرد", "صعوبة", "ألقِ", "النجاحات", IsRightToLeft: true),
        ["bn"] = new("ক্যালকুলেটর", "মুছে ফেলুন", "মুছুন", "পাশা", "অসুবিধা", "গড়ানো", "সাফল্য"),
        ["ca"] = new("Calculadora", "Esborra", "Esborra", "Daus", "Dificultat", "Tirar", "Èxits"),
        ["cs"] = new("Kalkulačka", "Vymazat", "Smazat", "Kostky", "Obtížnost", "Hod", "Úspěchy"),
        ["da"] = new("Lommeregner", "Slette", "Slet", "Terninger", "Vanskelighed", "Kast", "Succeser"),
        ["de"] = new("Rechner", "Leeren", "Löschen", "Würfel", "Schwierigkeit", "Würfeln", "Erfolge"),
        ["el"] = new("Αριθμομηχανή", "Διαγράφω", "Διαγραφή", "Ζάρια", "Δυσκολία", "Ρίξτε", "Επιτυχίες"),
        ["en-AU"] = new("Calculator", "Clear", "Delete", "Dice", "Difficulty", "Roll", "Successes"),
        ["en-CA"] = new("Calculator", "Clear", "Delete", "Dice", "Difficulty", "Roll", "Successes"),
        ["en-GB"] = new("Calculator", "Clear", "Delete", "Dice", "Difficulty", "Roll", "Successes"),
        ["es"] = new("Calculadora", "Borrar", "Borrar", "Dados", "Dificultad", "Tirar", "Éxitos"),
        ["fi"] = new("Laskin", "Pyyhi", "Poista", "Noppa", "Vaikeusaste", "Heittää", "Onnistumisia"),
        ["fr"] = new("Calculatrice", "Effacer", "Effacer", "Dés", "Difficulté", "Lancez", "Succès"),
        ["fr-CA"] = new("Calculatrice", "Effacer", "Effacer", "Dés", "Difficulté", "Lancez", "Succès"),
        ["gu"] = new("કેલ્ક્યુલેટર", "કાઢી નાખો", "કાઢી નાખો", "ડાઇસ", "મુશ્કેલી", "ફેંકો", "સફળતાઓ"),
        ["he"] = new("מחשבון", "לִמְחוֹק", "מחק", "קוּבִּיוֹת", "קוֹשִׁי", "לִזרוֹק", "הַצלָחָה", IsRightToLeft: true),
        ["hi"] = new("कैलकुलेटर", "मिटाएं", "हटाएँ", "पासा", "कठिनाई", "फैंके", "सफलता"),
        ["hr"] = new("Kalkulator", "Izbriši", "Izbriši", "Kocke", "Teškoća", "Baciti", "Uspjesi"),
        ["hu"] = new("Számológép", "Töröl", "Törlés", "Dobókocka", "Nehézség", "Dob", "Sikerek"),
        ["id"] = new("Kalkulator", "Menghapus", "Hapus", "Dadu", "Kesulitan", "Lempar", "Keberhasilan"),
        ["it"] = new("Calcolatrice", "Cancellare", "Elimina", "Dadi", "Difficoltà", "Lanciare", "Successi"),
        ["ja"] = new("計算機", "消去", "削除", "サイコロ", "困難", "振る", "成功"),
        ["kn"] = new("ಕ್ಯಾಲ್ಕುಲೇಟರ್", "ಅಳಿಸಿ", "ಅಳಿಸಿ", "ದಾಳ", "ಕಷ್ಟದ", "ಉರುಳಿಸಿ", "ಯಶಸ್ಸುಗಳು"),
        ["ko"] = new("계산기", "지우다", "삭제", "주사위", "어려움", "를 굴리세요", "성공"),
        ["ml"] = new("കാൽക്കുലേറ്റർ", "മായ്ക്കുക", "ഇല്ലാതാക്കുക", "ഡൈസ്", "ബുദ്ധിമുട്ട്", "ഉരുട്ടുക", "വിജയങ്ങൾ"),
        ["mr"] = new("कॅल्क्युलेटर", "पुसून", "हटवा", "फासे", "अडचण", "टाका", "यश"),
        ["ms"] = new("Kalkulator", "Padam", "Padam", "Dadu", "Kesukaran", "Gulung", "Kejayaan"),
        ["nb"] = new("Kalkulator", "Viske", "Slett", "Terning", "Vanskelighet", "Kast", "Suksesser"),
        ["nl"] = new("Rekenmachine", "Wis", "Wis", "Dobbelstenen", "Moeilijkheid", "Gooi", "Successen"),
        ["or"] = new("କାଲକୁଲେଟର", "ସଫା", "ଡିଲିଟ୍ କରନ୍ତୁ", "ପାସା", "କଠିନତା", "ଗଡ଼ାଇବା", "ସଫଳତାଗୁଡ଼ିକ"),
        ["pa"] = new("ਕੈਲਕੁਲੇਟਰ", "ਮਿਟਾਓ", "ਮਿਟਾਓ", "ਪਾਸਾ", "ਮੁਸ਼ਕਲ", "ਘੁਮਾਓ", "ਸਫਲਤਾਵਾਂ"),
        ["pl"] = new("Kalkulator", "Usuwać", "Usuń", "Kostka do Gry", "Trudność", "Rzuć", "Sukcesy"),
        ["pt"] = new("Calculadora", "Apagar", "Apagar", "Dados", "Dificuldade", "Lançar", "Sucessos"),
        ["pt-BR"] = new("Calculadora", "Apagar", "Apagar", "Dados", "Dificuldade", "Lançar", "Sucessos"),
        ["pt-PT"] = new("Calculadora", "Apagar", "Apagar", "Dados", "Dificuldade", "Lançar", "Sucessos"),
        ["ro"] = new("Calculator", "Şterge", "Șterge", "Zaruri", "Dificultate", "Aruncă", "Succese"),
        ["ru"] = new("Калькулятор", "Стереть", "Удалить", "Кубики", "Сложность", "Бросьте", "Успехи"),
        ["sk"] = new("Kalkulačka", "Vymazať", "Vymazať", "Kocky", "Náročnosť", "Hoď", "Úspechy"),
        ["sl"] = new("Kalkulator", "Izbriši", "Izbriši", "Kocke", "Težavnost", "Vrzi", "Uspehi"),
        ["sv"] = new("Kalkylator", "Radera", "Radera", "Tärningar", "Svårighet", "Slå", "Framgångar"),
        ["ta"] = new("கால்குலேட்டர்", "அழி", "நீக்கு", "பகடை", "சிரமம்", "உருட்டு", "வெற்றிகள்"),
        ["te"] = new("కాలిక్యులేటర్", "చెరిపివేయండి", "తొలగించు", "పాచికలు", "కష్టం", "వేయండి", "విజయాలు"),
        ["th"] = new("เครื่องคิดเลข", "ลบ", "ลบ", "ลูกเต๋า", "ความยากลำบาก", "ทอย", "ความสำเร็จ"),
        ["tr"] = new("Hesap Makinesi", "Silmek", "Sil", "Zarlar", "Zorluk", "Atmak", "Başarı"),
        ["uk"] = new("Калькулятор", "Стерти", "Видалити", "Кубики", "Складність", "Киньте", "Успіхи"),
        ["ur"] = new("کیلکولیٹر", "مٹانا", "حذف کریں", "ڈائس", "مشکل", "رول", "کامیابیاں", IsRightToLeft: true),
        ["vi"] = new("Máy tính", "Xóa", "Xóa", "Xúc Xắc", "Khó Khăn", "Tung", "Thành Công"),
        ["zh-Hans"] = new("计算器", "擦除", "删除", "骰子", "困难", "掷", "成功"),
        ["zh-Hant"] = new("計算機", "擦除", "刪除", "骰子", "困難", "擲", "成功"),
    };

    private static StringTable Current => Resolve(CultureInfo.CurrentUICulture);

    public static string Calculator => Current.Calculator;
    public static string Clear => Current.Clear;
    public static string Delete => Current.Delete;
    public static string Dice => Current.Dice;
    public static string Difficulty => Current.Difficulty;
    public static string Roll => Current.Roll;
    public static string Successes => Current.Successes;
    public static bool IsRightToLeft => Current.IsRightToLeft;

    private static StringTable Resolve(CultureInfo culture)
    {
        for (var c = culture; c is not null && !string.IsNullOrEmpty(c.Name); c = c.Parent)
        {
            if (Tables.TryGetValue(c.Name, out var table))
            {
                return table;
            }

            if (c.Parent.Equals(c))
            {
                break;
            }
        }

        return culture.Name.ToLowerInvariant() switch
        {
            "zh" or "zh-cn" or "zh-sg" or "zh-chs" => Tables["zh-Hans"],
            "zh-tw" or "zh-hk" or "zh-mo" or "zh-cht" => Tables["zh-Hant"],
            "no" or "no-no" => Tables["nb"],
            _ => Default,
        };
    }
}
