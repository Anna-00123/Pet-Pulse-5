using System.Globalization;
using System.Text;

namespace KlmCalc;

record Step(string Description, string Ops, string? FittsTarget = null);
record Variant(string Task, string Name, List<Step> Steps);
record FittsTarget(string Key, string Name, string Version, double X1, double Y1, double X2, double Y2, double W, double H);
record ColorPair(string Element, string Fg, string Bg, string Kind, string Note = "");

static class Program
{
    static readonly Dictionary<char, (double Time, string Name)> Operators = new()
    {
        ['K'] = (0.28, "Keystroke — натискання клавіші"),
        ['P'] = (1.10, "Pointing — наведення курсора"),
        ['B'] = (0.10, "Button — натискання й відпускання кнопки миші"),
        ['H'] = (0.40, "Homing — рука миша ↔ клавіатура"),
        ['M'] = (1.35, "Mental — ментальна підготовка"),
        ['R'] = (0.50, "Response — очікування відгуку системи"),
    };

    const double FittsA = 0.05, FittsB = 0.21;

    static readonly CultureInfo Uk = CultureInfo.GetCultureInfo("uk-UA");
    static string F(double v, string fmt = "0.00") => v.ToString(fmt, Uk);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string outDir = FindOutputDir();
        Directory.CreateDirectory(outDir);

        var fitts = BuildFittsTargets();
        var variants = BuildVariants();
        var md = new StringBuilder("# PetPulse · Практична робота №5 · результати розрахунків\n\n");
        md.AppendLine("Згенеровано програмою KlmCalc. Нормативи KLM, с: " +
                      string.Join(", ", Operators.Select(o => $"{o.Key} = {F(o.Value.Time)}")) + ".\n");

        RunKlm(variants, fitts, outDir, md);
        RunFitts(fitts, outDir, md);
        RunWcag(outDir, md);

        File.WriteAllText(Path.Combine(outDir, "results.md"), md.ToString(), new UTF8Encoding(true));
        Console.WriteLine($"\nГотово. Файли збережено в: {outDir}");
    }

    static List<Variant> BuildVariants() => new()
    {
        new("Задача 1. Додати лік «Омега-3» (1 капсула, щодня)", "До: v1.3.0 (три порожні поля)", new()
        {
            new("Усвідомити потребу додати лік, знайти форму", "M"),
            new("Навести курсор на поле «Назва» і клікнути", "P B"),
            new("Перенести руку на клавіатуру", "H"),
            new("Ввести «Омега-3» (7 символів)", "K*7"),
            new("Повернути руку на мишу", "H"),
            new("Клікнути поле «Доза»", "P B"),
            new("Перенести руку на клавіатуру", "H"),
            new("Ввести «1 капсула» (9 символів)", "K*9"),
            new("Повернути руку на мишу", "H"),
            new("Згадати потрібний період прийому", "M"),
            new("Відкрити список «Період»", "P B"),
            new("Обрати пункт «Щодня»", "P B"),
            new("Перевірити введене й натиснути «+ Додати»", "M P B"),
            new("Оновлення списку", "R"),
            new("Перевірити новий рядок у списку", "M"),
        }),
        new("Задача 1. Додати лік «Омега-3» (1 капсула, щодня)", "Після: v1.4.0 (автодоповнення)", new()
        {
            new("Усвідомити потребу додати лік, знайти форму", "M"),
            new("Навести курсор на поле «Назва» і клікнути", "P B", "t1_name"),
            new("Перенести руку на клавіатуру", "H"),
            new("Ввести «оме» (3 символи)", "K*3"),
            new("Поява підказок з каталогу", "R"),
            new("Знайти потрібну підказку", "M"),
            new("Enter — обрати підказку (доза й період підставляються)", "K"),
            new("Перевірити підставлені дозу й період", "M"),
            new("Enter — додати лік", "K"),
            new("Оновлення списку + snackbar", "R"),
            new("Перевірити новий рядок у списку", "M"),
        }),
        new("Задача 2. Записати Бублика на найближчий вільний час", "До: v1.3.0 (меню ≡, порожня форма)", new()
        {
            new("Усвідомити потребу записатися", "M"),
            new("Відкрити меню ≡ (40×40 px у правому куті)", "P B", "t2_menu_old"),
            new("Знайти пункт у меню", "M"),
            new("Клікнути «Записатися до ветеринара»", "P B"),
            new("Завантаження каталогу клінік", "R"),
            new("Знайти потрібну клініку", "M"),
            new("Клікнути рядок клініки", "P B"),
            new("Завантаження картки клініки", "R"),
            new("Знайти найближчий вільний слот", "M"),
            new("Клікнути слот 11:00", "P B"),
            new("Клікнути «Далі»", "P B"),
            new("Оцінити порожню форму", "M"),
            new("Клікнути поле «Кличка»", "P B"),
            new("Перенести руку на клавіатуру", "H"),
            new("Ввести «Бублик» (6 символів)", "K*6"),
            new("Повернути руку на мишу", "H"),
            new("Обрати радіокнопку «Собака»", "P B"),
            new("Клікнути поле «Вік»", "P B"),
            new("Перенести руку на клавіатуру", "H"),
            new("Ввести «4», Tab до телефону", "K K"),
            new("Ввести «+380671234567» (13 символів)", "K*13"),
            new("Повернути руку на мишу", "H"),
            new("Перевірити форму й натиснути «Записатися»", "M P B"),
            new("Збереження запису", "R"),
            new("Перевірити підтвердження", "M"),
        }),
        new("Задача 2. Записати Бублика на найближчий вільний час", "Після: v1.4.0 (бічна панель, чип часу, профіль)", new()
        {
            new("Усвідомити потребу записатися", "M"),
            new("Клікнути «Запис до лікаря» у бічній панелі", "P B", "t2_nav"),
            new("Завантаження каталогу клінік", "R"),
            new("Знайти клініку та чип найближчого часу", "M"),
            new("Клікнути чип «Сьогодні 11:00» (одразу крок 3)", "P B", "t2_chip"),
            new("Відкриття форми з даними з профілю", "R"),
            new("Перевірити підставлені дані (Бублик, телефон)", "M"),
            new("Натиснути «Записатися»", "P B", "t2_submit"),
            new("Збереження запису", "R"),
            new("Перевірити підтвердження", "M"),
        }),
    };

    static List<char> ParseOps(string ops)
    {
        var list = new List<char>();
        foreach (var token in ops.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            char op = char.ToUpperInvariant(token[0]);
            if (!Operators.ContainsKey(op)) throw new ArgumentException($"Невідомий оператор KLM: {token}");
            int n = token.Contains('*') ? int.Parse(token[(token.IndexOf('*') + 1)..]) : 1;
            for (int i = 0; i < n; i++) list.Add(op);
        }
        return list;
    }

    static void RunKlm(List<Variant> variants, List<FittsTarget> fitts, string outDir, StringBuilder md)
    {
        var steps = new StringBuilder("Задача;Варіант;№;Дія;Оператори;Час KLM, с;Час з Фіттсом, с\n");
        var totals = new List<(Variant V, double Klm, double Fitts, Dictionary<char, int> Counts)>();

        foreach (var v in variants)
        {
            Console.WriteLine($"\n=== {v.Task}\n--- {v.Name}");
            md.AppendLine($"## {v.Task} — {v.Name}\n\n| № | Дія | Оператори | Час, с |\n|---|---|---|---|");
            double sum = 0, sumF = 0; int i = 0;
            var counts = Operators.Keys.ToDictionary(k => k, _ => 0);
            foreach (var s in v.Steps)
            {
                var ops = ParseOps(s.Ops);
                foreach (var o in ops) counts[o]++;
                double t = ops.Sum(o => Operators[o].Time);
                double tF = t;
                if (s.FittsTarget != null && ops.Contains('P'))
                    tF = t - Operators['P'].Time + Mt(fitts.First(f => f.Key == s.FittsTarget));
                sum += t; sumF += tF; i++;
                Console.WriteLine($"{i,2}. {s.Description,-58} {s.Ops,-8} {F(t),6} с");
                steps.AppendLine($"{v.Task};{v.Name};{i};{s.Description};{s.Ops};{F(t)};{F(tF)}");
                md.AppendLine($"| {i} | {s.Description} | {s.Ops} | {F(t)} |");
            }
            string formula = string.Join(" + ", counts.Where(c => c.Value > 0).Select(c => $"{c.Value}{c.Key}"));
            Console.WriteLine($"    Разом: {formula} = {F(sum)} с");
            md.AppendLine($"| | **Разом** ({formula}) | | **{F(sum)}** |\n");
            totals.Add((v, sum, sumF, counts));
        }
        File.WriteAllText(Path.Combine(outDir, "klm_steps.csv"), steps.ToString(), new UTF8Encoding(true));

        var sum2 = new StringBuilder("Задача;Варіант;K;P;B;H;M;R;T, с;T з Фіттсом, с\n");
        var cmp = new StringBuilder("Задача;T до, с;T після, с;Економія, с;Скорочення, %;Прискорення, разів\n");
        md.AppendLine("## Порівняння «до / після»\n\n| Задача | T до, с | T після, с | Скорочення | Прискорення |\n|---|---|---|---|---|");
        Console.WriteLine("\n=== Порівняння «до / після»");
        foreach (var t in totals)
            sum2.AppendLine($"{t.V.Task};{t.V.Name};{string.Join(";", "KPBHMR".Select(c => t.Counts[c]))};{F(t.Klm)};{F(t.Fitts)}");
        foreach (var g in totals.GroupBy(t => t.V.Task))
        {
            double before = g.First().Klm, after = g.Last().Klm;
            double pct = (before - after) / before * 100, k = before / after;
            Console.WriteLine($"{g.Key}: {F(before)} с → {F(after)} с  (−{F(pct, "0.0")} %, у {F(k)} раза)");
            cmp.AppendLine($"{g.Key};{F(before)};{F(after)};{F(before - after)};{F(pct, "0.0")};{F(k)}");
            md.AppendLine($"| {g.Key} | {F(before)} | {F(after)} | −{F(pct, "0.0")} % | у {F(k)} раза |");
        }
        md.AppendLine();
        foreach (var t in totals.Where(t => Math.Abs(t.Klm - t.Fitts) > 1e-9))
        {
            Console.WriteLine($"Уточнення за Фіттсом ({t.V.Name}): {F(t.Klm)} с → {F(t.Fitts)} с");
            md.AppendLine($"Уточнення за законом Фіттса для «{t.V.Task} — {t.V.Name}»: {F(t.Klm)} с → **{F(t.Fitts)} с**.\n");
        }
        File.WriteAllText(Path.Combine(outDir, "klm_summary.csv"), sum2.ToString(), new UTF8Encoding(true));
        File.WriteAllText(Path.Combine(outDir, "klm_compare.csv"), cmp.ToString(), new UTF8Encoding(true));
    }

    static List<FittsTarget> BuildFittsTargets() => new()
    {
        new("t1_name",     "Поле «Назва препарату» (560×56)",                        "v1.4.0",    840, 448,  552, 324, 560, 56),
        new("t2_menu_old", "Кнопка меню ≡ (40×40, правий верхній кут)",             "v1.3.0",    840, 448, 1388,  60,  40, 40),
        new("t2_nav",      "Пункт «Запис до лікаря» у бічній панелі (208×56)",      "v1.4.0",    840, 448,  120, 164, 208, 56),
        new("t2_chip_md3", "Чип «Сьогодні 11:00», висота MD3 за замовч. (159×32)",  "чернетка",  120, 164, 1246, 292, 159, 32),
        new("t2_chip",     "Чип «Сьогодні 11:00», збільшений (159×40)",             "v1.4.0",    120, 164, 1246, 292, 159, 40),
        new("t2_submit",   "Кнопка «Записатися» (176×40)",                          "v1.4.0",   1246, 292, 1320, 607, 176, 40),
    };

    static double Distance(FittsTarget t) => Math.Sqrt(Math.Pow(t.X2 - t.X1, 2) + Math.Pow(t.Y2 - t.Y1, 2));
    static double Id(FittsTarget t) => Math.Log2(2 * Distance(t) / Math.Min(t.W, t.H) + 1);
    static double Mt(FittsTarget t) => FittsA + FittsB * Id(t);

    static void RunFitts(List<FittsTarget> targets, string outDir, StringBuilder md)
    {
        Console.WriteLine($"\n=== Закон Фіттса: MT = {F(FittsA)} + {F(FittsB)}·log2(2D/W + 1)");
        var csv = new StringBuilder("Ціль;Версія;D, px;W, px;ID, біт;MT, с;Різниця з P = 1,10 с\n");
        md.AppendLine($"## Закон Фіттса (a = {F(FittsA)} с, b = {F(FittsB)} с/біт)\n\n| Ціль | Версія | D, px | W, px | ID, біт | MT, с |\n|---|---|---|---|---|---|");
        foreach (var t in targets)
        {
            double d = Distance(t), w = Math.Min(t.W, t.H), id = Id(t), mt = Mt(t);
            Console.WriteLine($"{t.Name,-58} D={F(d, "0.0"),7}  W={w,3}  ID={F(id)} біт  MT={F(mt, "0.000")} с");
            csv.AppendLine($"{t.Name};{t.Version};{F(d, "0.0")};{w};{F(id)};{F(mt, "0.000")};{F(mt - Operators['P'].Time, "0.000")}");
            md.AppendLine($"| {t.Name} | {t.Version} | {F(d, "0.0")} | {w} | {F(id)} | {F(mt, "0.000")} |");
        }
        md.AppendLine();
        File.WriteAllText(Path.Combine(outDir, "fitts.csv"), csv.ToString(), new UTF8Encoding(true));
    }

    static readonly List<ColorPair> Pairs = new()
    {
        new("Filled button «Записатися», обраний слот",      "#FFFFFF", "#006A6A", "text"),
        new("Text button / outlined button (текст primary)", "#006A6A", "#F4FBFA", "text"),
        new("Основний текст на тлі surface",                 "#161D1D", "#F4FBFA", "text"),
        new("Допоміжний текст (on-surface-variant)",         "#3F4948", "#F4FBFA", "text"),
        new("Неактивні пункти бічної панелі",                "#3F4948", "#EEF5F4", "text"),
        new("Активний пункт панелі, обраний чип",            "#051F1F", "#CCE8E7", "text"),
        new("Статус «Видано» (primary-container)",           "#002020", "#9CF1F0", "text"),
        new("Підписи карток статусу",                        "#3F4948", "#DDE4E3", "text"),
        new("Текст помилки поля",                            "#BA1A1A", "#F4FBFA", "text"),
        new("Слот з помилкою «зайнято»",                     "#410002", "#FFDAD6", "text"),
        new("Snackbar: текст",                               "#ECF2F1", "#2B3231", "text"),
        new("Snackbar: дія «Скасувати»",                     "#4CDADA", "#2B3231", "text"),
        new("Межа полів і кнопок (outline)",                 "#6F7979", "#F4FBFA", "ui"),
        new("Рамка фокусу 3 px (secondary)",                 "#4A6363", "#F4FBFA", "ui"),
        new("Межа чипа — чернетка (outline-variant)",        "#BEC9C8", "#F4FBFA", "ui", "виправлено → outline"),
        new("Межа чипа — виправлено (outline)",              "#6F7979", "#F4FBFA", "ui"),
        new("Іконка рейтингу ★",                             "#8B5000", "#FFFFFF", "ui"),
        new("Disabled: текст 38 % на surface",               "#A0A7A6", "#F4FBFA", "exempt", "неактивні елементи не нормуються (1.4.3)"),
    };

    static double Lum(string hex)
    {
        hex = hex.TrimStart('#');
        double Ch(int i)
        {
            double c = Convert.ToInt32(hex.Substring(i, 2), 16) / 255.0;
            return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        }
        return 0.2126 * Ch(0) + 0.7152 * Ch(2) + 0.0722 * Ch(4);
    }

    static double Ratio(string a, string b)
    {
        double l1 = Lum(a), l2 = Lum(b);
        return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
    }

    static void RunWcag(string outDir, StringBuilder md)
    {
        Console.WriteLine("\n=== WCAG 2.1 AA — контраст");
        var csv = new StringBuilder("Елемент;Колір;Тло;Коефіцієнт;Вимога;Результат;Примітка\n");
        md.AppendLine("## WCAG 2.1 AA — контраст\n\n| Елемент | Колір / тло | Коефіцієнт | Вимога | Результат |\n|---|---|---|---|---|");
        int pass = 0, fail = 0;
        foreach (var p in Pairs)
        {
            double r = Ratio(p.Fg, p.Bg);
            double need = p.Kind == "text" ? 4.5 : 3.0;
            string res = p.Kind == "exempt" ? "Виняток" : r >= need ? "Пройдено" : "Не пройдено";
            if (res == "Пройдено") pass++; else if (res == "Не пройдено") fail++;
            string req = p.Kind == "exempt" ? "—" : $"≥ {F(need, "0.0")}:1";
            Console.WriteLine($"{p.Element,-48} {p.Fg}/{p.Bg}  {F(r)}:1  {req,-8} {res}");
            csv.AppendLine($"{p.Element};{p.Fg};{p.Bg};{F(r)}:1;{req};{res};{p.Note}");
            md.AppendLine($"| {p.Element} | {p.Fg} / {p.Bg} | {F(r)}:1 | {req} | {res}{(p.Note != "" ? " (" + p.Note + ")" : "")} |");
        }
        Console.WriteLine($"Пройдено: {pass}, не пройдено: {fail}");
        md.AppendLine($"\nПройдено: {pass}, не пройдено: {fail}.\n");
        File.WriteAllText(Path.Combine(outDir, "wcag_contrast.csv"), csv.ToString(), new UTF8Encoding(true));
    }

    static string FindOutputDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "lab-05")) ||
                dir.GetFiles("*.slnx").Length > 0 || dir.GetFiles("*.sln").Length > 0)
                return Path.Combine(dir.FullName, "lab-05", "klm");
            dir = dir.Parent;
        }
        return Path.Combine(Directory.GetCurrentDirectory(), "lab-05", "klm");
    }
}