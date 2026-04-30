using LinqConsoleLab.PL.Data;

namespace LinqConsoleLab.PL.Exercises;

public sealed class ZadaniaLinq
{
    public IEnumerable<string> Zadanie01_StudenciZWarszawy()
    {
        return DaneUczelni.Studenci
            .Where(student => student.Miasto == "Warsaw")
            .Select(student => $"{student.NumerIndeksu} | {student.Imie} {student.Nazwisko} | {student.Miasto}");
    }

    public IEnumerable<string> Zadanie02_AdresyEmailStudentow()
    {
        return DaneUczelni.Studenci
            .Select(student => student.Email);
    }

    public IEnumerable<string> Zadanie03_StudenciPosortowani()
    {
        return DaneUczelni.Studenci
            .OrderBy(student => student.Nazwisko)
            .ThenBy(student => student.Imie)
            .Select(student => $"{student.NumerIndeksu} | {student.Imie} {student.Nazwisko}");
    }

    public IEnumerable<string> Zadanie04_PierwszyPrzedmiotAnalityczny()
    {
        var przedmiot = DaneUczelni.Przedmioty
            .FirstOrDefault(przedmiot => przedmiot.Kategoria == "Analytics");

        if (przedmiot is null)
        {
            return ["Nie znaleziono przedmiotu z kategorii Analytics."];
        }

        return [$"{przedmiot.Nazwa} | start: {przedmiot.DataStartu:yyyy-MM-dd}"];
    }

    public IEnumerable<string> Zadanie05_CzyIstniejeNieaktywneZapisanie()
    {
        var istniejeNieaktywnyZapis = DaneUczelni.Zapisy
            .Any(zapis => !zapis.CzyAktywny);

        return [$"Czy istnieje nieaktywny zapis: {(istniejeNieaktywnyZapis ? "Tak" : "Nie")}"];
    }

    public IEnumerable<string> Zadanie06_CzyWszyscyProwadzacyMajaKatedre()
    {
        var wszyscyMajaKatedre = DaneUczelni.Prowadzacy
            .All(prowadzacy => !string.IsNullOrWhiteSpace(prowadzacy.Katedra));

        return [$"Czy wszyscy prowadzący mają katedrę: {(wszyscyMajaKatedre ? "Tak" : "Nie")}"];
    }

    public IEnumerable<string> Zadanie07_LiczbaAktywnychZapisow()
    {
        var liczbaAktywnychZapisow = DaneUczelni.Zapisy
            .Count(zapis => zapis.CzyAktywny);

        return [$"Liczba aktywnych zapisów: {liczbaAktywnychZapisow}"];
    }

    public IEnumerable<string> Zadanie08_UnikalneMiastaStudentow()
    {
        return DaneUczelni.Studenci
            .Select(student => student.Miasto)
            .Distinct()
            .OrderBy(miasto => miasto);
    }

    public IEnumerable<string> Zadanie09_TrzyNajnowszeZapisy()
    {
        return DaneUczelni.Zapisy
            .OrderByDescending(zapis => zapis.DataZapisu)
            .Take(3)
            .Select(zapis => $"{zapis.DataZapisu:yyyy-MM-dd} | StudentId: {zapis.StudentId} | PrzedmiotId: {zapis.PrzedmiotId}");
    }

    public IEnumerable<string> Zadanie10_DrugaStronaPrzedmiotow()
    {
        const int rozmiarStrony = 2;
        const int numerStrony = 2;

        return DaneUczelni.Przedmioty
            .OrderBy(przedmiot => przedmiot.Nazwa)
            .Skip((numerStrony - 1) * rozmiarStrony)
            .Take(rozmiarStrony)
            .Select(przedmiot => $"{przedmiot.Nazwa} | {przedmiot.Kategoria}");
    }

    public IEnumerable<string> Zadanie11_PolaczStudentowIZapisy()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy,
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => $"{student.Imie} {student.Nazwisko} | data zapisu: {zapis.DataZapisu:yyyy-MM-dd}");
    }

    public IEnumerable<string> Zadanie12_ParyStudentPrzedmiot()
    {
        return DaneUczelni.Studenci
            .SelectMany(
                student => DaneUczelni.Zapisy.Where(zapis => zapis.StudentId == student.Id),
                (student, zapis) => new { student, zapis })
            .Join(
                DaneUczelni.Przedmioty,
                para => para.zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (para, przedmiot) => $"{para.student.Imie} {para.student.Nazwisko} | {przedmiot.Nazwa}");
    }

    public IEnumerable<string> Zadanie13_GrupowanieZapisowWedlugPrzedmiotu()
    {
        return DaneUczelni.Zapisy
            .Join(
                DaneUczelni.Przedmioty,
                zapis => zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(element => element.przedmiot.Nazwa)
            .OrderBy(grupa => grupa.Key)
            .Select(grupa => $"{grupa.Key} | liczba zapisów: {grupa.Count()}");
    }

    public IEnumerable<string> Zadanie14_SredniaOcenaNaPrzedmiot()
    {
        return DaneUczelni.Zapisy
            .Where(zapis => zapis.OcenaKoncowa.HasValue)
            .Join(
                DaneUczelni.Przedmioty,
                zapis => zapis.PrzedmiotId,
                przedmiot => przedmiot.Id,
                (zapis, przedmiot) => new { zapis, przedmiot })
            .GroupBy(element => element.przedmiot.Nazwa)
            .OrderBy(grupa => grupa.Key)
            .Select(grupa => $"{grupa.Key} | średnia ocena: {grupa.Average(element => element.zapis.OcenaKoncowa!.Value):0.00}");
    }

    public IEnumerable<string> Zadanie15_ProwadzacyILiczbaPrzedmiotow()
    {
        return DaneUczelni.Prowadzacy
            .GroupJoin(
                DaneUczelni.Przedmioty,
                prowadzacy => prowadzacy.Id,
                przedmiot => przedmiot.ProwadzacyId,
                (prowadzacy, przedmioty) => new { prowadzacy, przedmioty })
            .OrderBy(element => element.prowadzacy.Nazwisko)
            .ThenBy(element => element.prowadzacy.Imie)
            .Select(element => $"{element.prowadzacy.Imie} {element.prowadzacy.Nazwisko} | liczba przedmiotów: {element.przedmioty.Count()}");
    }

    public IEnumerable<string> Zadanie16_NajwyzszaOcenaKazdegoStudenta()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.OcenaKoncowa.HasValue),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(element => new { element.student.Id, element.student.Imie, element.student.Nazwisko })
            .OrderBy(grupa => grupa.Key.Nazwisko)
            .ThenBy(grupa => grupa.Key.Imie)
            .Select(grupa => $"{grupa.Key.Imie} {grupa.Key.Nazwisko} | najwyższa ocena: {grupa.Max(element => element.zapis.OcenaKoncowa!.Value):0.00}");
    }

    public IEnumerable<string> Wyzwanie01_StudenciZWiecejNizJednymAktywnymPrzedmiotem()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(element => new { element.student.Id, element.student.Imie, element.student.Nazwisko })
            .Where(grupa => grupa.Count() > 1)
            .OrderBy(grupa => grupa.Key.Nazwisko)
            .ThenBy(grupa => grupa.Key.Imie)
            .Select(grupa => $"{grupa.Key.Imie} {grupa.Key.Nazwisko} | aktywne przedmioty: {grupa.Count()}");
    }

    public IEnumerable<string> Wyzwanie02_PrzedmiotyStartujaceWKwietniuBezOcenKoncowych()
    {
        return DaneUczelni.Przedmioty
            .Where(przedmiot => przedmiot.DataStartu.Year == 2026 && przedmiot.DataStartu.Month == 4)
            .GroupJoin(
                DaneUczelni.Zapisy,
                przedmiot => przedmiot.Id,
                zapis => zapis.PrzedmiotId,
                (przedmiot, zapisy) => new { przedmiot, zapisy })
            .Where(element => element.zapisy.Any(zapis => !zapis.OcenaKoncowa.HasValue))
            .OrderBy(element => element.przedmiot.Nazwa)
            .Select(element => $"{element.przedmiot.Nazwa} | start: {element.przedmiot.DataStartu:yyyy-MM-dd}");
    }

    public IEnumerable<string> Wyzwanie03_ProwadzacyISredniaOcenNaIchPrzedmiotach()
    {
        return DaneUczelni.Prowadzacy
            .OrderBy(prowadzacy => prowadzacy.Nazwisko)
            .ThenBy(prowadzacy => prowadzacy.Imie)
            .Select(prowadzacy =>
            {
                var oceny = DaneUczelni.Przedmioty
                    .Where(przedmiot => przedmiot.ProwadzacyId == prowadzacy.Id)
                    .Join(
                        DaneUczelni.Zapisy,
                        przedmiot => przedmiot.Id,
                        zapis => zapis.PrzedmiotId,
                        (przedmiot, zapis) => zapis.OcenaKoncowa)
                    .Where(ocena => ocena.HasValue)
                    .Select(ocena => ocena!.Value)
                    .ToList();

                var srednia = oceny.Count > 0 ? $"{oceny.Average():0.00}" : "brak ocen";

                return $"{prowadzacy.Imie} {prowadzacy.Nazwisko} | średnia ocena: {srednia}";
            });
    }

    public IEnumerable<string> Wyzwanie04_MiastaILiczbaAktywnychZapisow()
    {
        return DaneUczelni.Studenci
            .Join(
                DaneUczelni.Zapisy.Where(zapis => zapis.CzyAktywny),
                student => student.Id,
                zapis => zapis.StudentId,
                (student, zapis) => new { student, zapis })
            .GroupBy(element => element.student.Miasto)
            .OrderByDescending(grupa => grupa.Count())
            .ThenBy(grupa => grupa.Key)
            .Select(grupa => $"{grupa.Key} | aktywne zapisy: {grupa.Count()}");
    }
}
