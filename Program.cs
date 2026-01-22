using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
namespace pr_1
{
    // Интерфейс для курсовой работы с делегатами
    public interface IForKurs
    {
        List<Func<string>> GenerateDelegateList();
    }

    // Интерфейс IPay для продажи билетов и управления ими
    public interface IPay
    {
        int ticketsAmount { get; set; }
        double ticketPrice { get; set; }
        int ticketsSold { get; }
        double totalRevenue { get; }

        string SellTicket();
        string ReturnTicket();
        string ShowSalesInfo();
    }

    public interface IShowOnTV
    {
        bool isStarted { get; set; }
        bool isOnTV { get; set; }
        string WatchOnTv();
    }

    // Абстрактный базовый класс Event для всех событий
    [Serializable]
    public abstract class Event : IShowOnTV
    {
        public string name;
        public DateTime datetime;
        public int duration { get; set; }

        // методы интерфейса IShowOnTV
        public bool isStarted { set; get; } = false;
        public bool isOnTV { set; get; } = false;
        public abstract string WatchOnTv();
        public byte[] GetByteArray()
        {
            BinaryFormatter bf = new BinaryFormatter();
            using (var ms = new MemoryStream())
            {
                bf.Serialize(ms, this);
                return ms.ToArray();
            }
        }
    }

    // Абстрактный класс Performance для театральных постановок
    [Serializable]
    public abstract class Performance : Event, IPay
    {
        public string theatre { get; set; }

        private double ratingBackingField;
        private const int MaxRating = 10;

        public double rating
        {
            get => ratingBackingField;
            set
            {
                ratingBackingField = value < 0 ? 0 : (value > MaxRating ? MaxRating : value);
            }
        }

        // Свойства интерфейса IPay
        public double ticketPrice { get; set; } = 100;
        public int ticketsSold { get; set; } = 10;
        public int ticketsAmount { get; set; } = 200;
        public double totalRevenue => ticketsSold * ticketPrice;

        // Конструкторы
        public Performance()
        {
            name = "Щелкунчик";
            theatre = "Большой театр";
            duration = 120;
            rating = 0;
            isStarted = true;
            isOnTV = true;
            datetime = new DateTime(2025, 12, 31, 12, 10, 20);
        }

        public Performance(string n, string t, int d, double r, bool is_started, bool is_on_tv, DateTime da)
            : base()
        {
            name = n;
            theatre = t;
            duration = d;
            rating = r;
            datetime = da;
            isStarted = is_started;
            isOnTV = is_on_tv;
        }

        public abstract void PrintClassName();

        public override string ToString()
        {
            return $"Название: {name}\nТеатр: {theatre}\nДлительность (мин): {duration}\nРейтинг: {rating} \nЦена билета {ticketPrice}\nКоличество билетов {ticketsAmount}\nДата {datetime}";
        }

        public virtual string Watch()
        {
            return "Вы посмотрели представление!";
        }

        // Методы IPay
        public string SellTicket()
        {
            ticketsSold += 1;
            return $"Продан билет на '{name}' в театре '{theatre}' по цене {ticketPrice}.";
        }

        public string ReturnTicket()
        {
            if (ticketsSold >= 1)
            {
                ticketsSold -= 1;
                return $"Возвращен 1 билет с '{name}'.";
            }
            else
            {
                return "Ошибка: нельзя вернуть больше билетов, чем продано.";
            }
        }

        public string ShowSalesInfo()
        {
            return $"Продано билетов: {ticketsSold}, Общая выручка: {totalRevenue}";
        }

        public override string WatchOnTv()
        {
            if (isOnTV == true)
            {
                if (isStarted == true)
                    return $"Прямо сейчас в эфире {name}. {theatre} - действие представление происходит именно там.";
                else
                    return $"{name} начнется после небольшой рекламной паузы...";
            }
            else
                return "В эфире прогноз погоды!";
        }

        public static string CallThreeTimesBeforeStart()
        {
            return "🔔 ПЕРВЫЙ ЗВОНОК - до начала 30 минут\n" +
                   "🔔 ВТОРОЙ ЗВОНОК - до начала 15 минут\n" +
                   "🔔 ТРЕТИЙ ЗВОНОК - до начала 5 минут\n" +
                   "🎪 Пожалуйста, займите свои места!";
        }
    }

    // Класс Opera (Опера) - sealed как в примере
    [Serializable]
    public sealed class Opera : Performance, IForKurs
    {
        public string leadsinger { get; set; }

        public Opera(string n, string t, int d, double r, DateTime da, string leadsinger, bool is_started, bool is_on_tv)
            : base(n, t, d, r, is_started, is_on_tv, da)
        {
            this.leadsinger = leadsinger;
        }

        public Opera() : base()
        {
            leadsinger = "Ирина Шишкова";
            name = "Кармен";
        }

        public string SingAria()
        {
            return $"Ваше дыхание захватывает от этого божественного пения. {leadsinger} поет так, что стекла в зале вот-вот треснут!";
        }

        public override string ToString()
        {
            return $"Название: {name}\nТеатр: {theatre}\n Длительность (мин): {duration}\n Рейтинг: {rating} \n Цена билета {ticketPrice} \n Ведущий солист: {leadsinger}";
        }

        public override void PrintClassName()
        {
            Console.WriteLine("Класс: Opera");
        }

        // Реализация IForKurs - только в конкретном классе
        public List<Func<string>> GenerateDelegateList()
        {
            // SellTicket, ReturnTicket, ShowSalesInfo, WatchOnTv, CallThreeTimesBeforeStart, Watch
            return new List<Func<string>>() { SellTicket, ReturnTicket, ShowSalesInfo, WatchOnTv, CallThreeTimesBeforeStart, Watch, SingAria };
        }
    }

    // Класс Ballet (Балет) - sealed как в примере
    [Serializable]
    public sealed class Ballet : Performance, IForKurs
    {
        public int dancerscount { get; set; }

        public Ballet(string n, string t, int d, double r, int dancerscount, DateTime da, bool is_started, bool is_on_tv)
            : base(n, t, d, r, is_started, is_on_tv, da)
        {
            this.dancerscount = dancerscount;
        }

        public Ballet() : base()
        {
            dancerscount = 0;
        }

        public string Pirouette()
        {
            return "Пируэт! Па-де-де!";
        }

        public override void PrintClassName()
        {
            Console.WriteLine("Класс: Ballet");
        }

        public override string ToString()
        {
            return $"Название: {name}\n Театр: {theatre}\n Длительность (мин): {duration}\n Рейтинг: {rating} \n Цена билета {ticketPrice}\n Количество танцоров: {dancerscount}";
        }

        public override string WatchOnTv()
        {
            if (isOnTV == true)
            {
                if (isStarted == true)
                    return $"Прямо сейчас в эфире {name}. {theatre} - действие представление происходит именно там. Мы можем наблюдать, как все {dancerscount} танцоров синхронно выполняют сложнейшие трюки";
                else
                    return $"{name} начнется после небольшой рекламной паузы...";
            }
            else
                return "В эфире 'Давай поженимся!'";
        }

        // Реализация IForKurs - только в конкретном классе
        public List<Func<string>> GenerateDelegateList()
        {
            return new List<Func<string>>() { SellTicket, ReturnTicket, ShowSalesInfo, WatchOnTv, CallThreeTimesBeforeStart, Pirouette };
        }
    }

    // Класс Operetta (Оперетта) - sealed как в примере
    [Serializable]
    public sealed class Operetta : Performance, IForKurs
    {
        public int numberofacts { get; set; }

        public Operetta(string n, string t, int d, double r, int numberofacts, DateTime da, bool is_started, bool is_on_tv)
            : base(n, t, d, r, is_started, is_on_tv, da)
        {
            this.numberofacts = numberofacts;
        }

        public Operetta() : base()
        {
            numberofacts = 0;
        }

        public string Applaud()
        {
            return "Отлично! Зал взрывается аплодисментами!";
        }

        public override void PrintClassName()
        {
            Console.WriteLine("Класс: Operetta");
        }

        public override string ToString()
        {
            return $"Название: {name}\n Театр: {theatre}\n Длительность (мин): {duration}\n Рейтинг: {rating} \n Цена билета {ticketPrice}\n Количество актов: {numberofacts}";
        }

        // Реализация IForKurs - только в конкретном классе
        public List<Func<string>> GenerateDelegateList()
        {
            return new List<Func<string>>() { SellTicket, ReturnTicket, ShowSalesInfo, WatchOnTv, CallThreeTimesBeforeStart, Watch, Applaud };
        }
    }

    // Класс News, не входящий в иерархию
    [Serializable]
    public class News : IShowOnTV, IForKurs
    {
        public string channel { get; set; }
        public List<string> topics { get; set; } = new List<string>();
        public DateTime date { get; set; }

        public bool isStarted { get; set; }
        public bool isOnTV { get; set; }

        public News(string c, List<string> t, DateTime da, bool is_started, bool is_on_tv)
        {
            channel = c;
            topics = t;
            date = da;
            isStarted = is_started;
            isOnTV = is_on_tv;
        }

        public News()
        {
            channel = "Второй Канал";
            topics = new List<string> { "Олимпиада в Сочи 2030", "Кремлёвская новогодня ёлка", "1 копейка стоит 6.67 долларов" };
            date = new DateTime(2029, 12, 31, 12, 10, 20);
            isStarted = true;
            isOnTV = true;
        }

        public string WatchOnTv()
        {
            if (isOnTV)
            {
                string result = $"Новости на канале '{channel}' от {date}\n";
                result += "Темы выпуска:\n";
                foreach (var topic in topics)
                {
                    result += $"  • {topic}\n";
                }
                return result;
            }
            else
            {
                return $"Новости на канале '{channel}' не в эфире.";
            }
        }

        public override string ToString()
        {
            return $"Новости канала '{channel}' на {date}";
        }

        public void PrintClassName()
        {
            Console.WriteLine("Класс: News");
        }

        // Реализация IForKurs
        public List<Func<string>> GenerateDelegateList()
        {
            return new List<Func<string>>() { WatchOnTv };
            
        }
    }

    // Новый класс Lottery, реализующий IPay
    [Serializable]
    public class Lottery : IPay, IForKurs
    {
        public string name { get; private set; }
        public double ticketPrice { get; set; }
        public int ticketsSold { get; private set; }
        public int ticketsAmount { get; set; }
        public double totalRevenue => ticketsSold * ticketPrice;

        private Random random;

        public Lottery(string n, double ticket_price, int tickets_amount)
        {
            name = n;
            ticketPrice = ticket_price;
            ticketsSold = 0;
            ticketsAmount = tickets_amount;
            random = new Random();
        }

        public Lottery() : this("Супер Лотерея", 50.0, 1000) { }

        public string SellTicket()
        {
            string result = $"Продан билет на лотерею '{name}' по цене {ticketPrice}.\n";
            ticketsSold += 1;

            bool hasWinner = false;
            for (int i = 0; i < 1; i++)
            {
                if (random.Next(0, 100) < 10)
                {
                    double prize = random.Next(1000, 100000);
                    result += $"Поздравляем! Один из билетов выиграл {prize} единиц!\n";
                    hasWinner = true;
                }
            }

            if (!hasWinner)
                result += "В этой партии билетов нет выигрышей.\n";

            return result;
        }

        public string ReturnTicket()
        {
            if (1 <= ticketsSold)
            {
                ticketsSold -= 1;
                return $"Возвращен 1 билет с лотереи '{name}'.";
            }
            else
            {
                return "Ошибка: нельзя вернуть больше билетов, чем продано.";
            }
        }

        public string ShowSalesInfo()
        {
            return $"Лотерея '{name}': продано билетов: {ticketsSold}, общая выручка: {totalRevenue}";
        }

        public override string ToString()
        {
            return $"Лотерея: '{name}', Цена билета: {ticketPrice}, Продано билетов: {ticketsSold}, Общая выручка: {totalRevenue}";
        }

        // Реализация IForKurs
        public List<Func<string>> GenerateDelegateList()
        {
            return new List<Func<string>>() {SellTicket, ReturnTicket, ShowSalesInfo };
        }
    }

    [Serializable]
    public class Advertising : Event, IForKurs
    {
        public string company { get; set; }
        public string slogan { get; set; }

        public Advertising(string n, string comp, string slog, DateTime da, bool is_started, bool is_on_tv)
            : base()
        {
            name = n;
            company = comp;
            slogan = slog;
            datetime = da;
            isStarted = is_started;
            isOnTV = is_on_tv;
            duration = 30;
        }

        public Advertising() : base()
        {
            company = "Snickers";
            slogan = "Ты не ты когда голоден";
            name = "Шоколадный батончик";
            duration = 30;
        }

        public override string WatchOnTv()
        {
            if (isOnTV)
                if (isStarted)
                    return slogan;
            return $"Рекламная пауза закончилась";
        }

        public string ShowSlogan()
        {
            return $"{slogan}: {company}";
        }

        public void PrintClassName()
        {
            Console.WriteLine("Класс: Advertising");
        }

        public override string ToString()
        {
            return $"Реклама: {name}\n" +
                   $"Компания: {company}\n" +
                   $"Слоган: {slogan}\n" +
                   $"Дата показа: {datetime}\n" +
                   $"Длительность: {duration} секунд\n" +
                   $"В эфире: {(isOnTV ? "Да" : "Нет")}\n" +
                   $"Началось: {(isStarted ? "Да" : "Нет")}";
        }

        // Реализация IForKurs
        public List<Func<string>> GenerateDelegateList()
        {
            return new List<Func<string>>() {WatchOnTv, ShowSlogan};
        }
    }
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            if (Environment.OSVersion.Version.Major >= 6)
                SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();
    }
}