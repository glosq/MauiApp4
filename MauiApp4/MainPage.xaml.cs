namespace MauiApp4
{
    public partial class MainPage : ContentPage
    {
        // --- Свойства для хранения состояния калькулятора ---
        private string _displayText = "0"; // Текст, отображаемый на дисплее
        private double _firstOperand = 0;   // Первый операнд в вычислении
        private string _pendingOperator = ""; // Оператор (+, -, *, /), который ожидает второй операнд
        private bool _isNewNumber = true;  // Флаг: начинать ли ввод нового числа (true после =, C, или оператора)
        private bool _hasDecimal = false;  // Флаг: уже ли в текущем числе точка

        // --- Свойство для привязки к XAML ---
        public string DisplayText
        {
            get => _displayText;
            set
            {
                if (_displayText != value)
                {
                    _displayText = value;
                    OnPropertyChanged(); // Уведомляем XAML об изменении свойства
                }
            }
        }

        // --- Команда для обработки нажатий кнопок ---
      

        // --- Конструктор ---
        public MainPage()
        {
            InitializeComponent();
            // Привязываем XAML к текущему классу
            BindingContext = this;
            // Инициализируем команду, которая будет вызывать метод HandleButtonPress
           // ButtonCommand = new Command<string>(HandleButtonPress);
        }

        // --- Метод, вызываемый при нажатии кнопки ---
        private void HandleButtonPress(string commandParameter)
        {
            // commandParameter - это значение CommandParameter из XAML (например, "1", "+", "C")
            string input = commandParameter;

            // --- Обработка чисел (0-9) ---
            if (char.IsDigit(input[0]))
            {
                if (_isNewNumber)
                {
                    // Если начали ввод нового числа, очищаем дисплей и устанавливаем флаги
                    DisplayText = input;
                    _isNewNumber = false;
                    _hasDecimal = false;
                }
                else
                {
                    // Если продолжаем ввод числа, добавляем цифру
                    // Не добавляем ведущий ноль, если число уже не "0"
                    if (DisplayText == "0")
                    {
                        DisplayText = input;
                    }
                    else
                    {
                        DisplayText += input;
                    }
                }
            }
            // --- Обработка точки ---
            else if (input == ".")
            {
                if (!_hasDecimal && !_isNewNumber) // Добавляем точку, только если её ещё нет и не начали новое число
                {
                    DisplayText += ".";
                    _hasDecimal = true; // Устанавливаем флаг, что точка уже есть
                }
                else if (_isNewNumber) // Если точка нажата как первая цифра нового числа
                {
                    DisplayText = "0."; // Начинаем с "0."
                    _isNewNumber = false;
                    _hasDecimal = true;
                }
            }
            // --- Обработка операций (+, -, *, /) ---
            else if (input == "+" || input == "-" || input == "*" || input == "/")
            {
                if (!_isNewNumber && !string.IsNullOrEmpty(_pendingOperator))
                {
                    // Если оператор уже был установлен и мы вводим новый,
                    // нужно выполнить предыдущую операцию перед тем, как установить новую.
                    CalculateResult();
                }
                // Сохраняем текущее значение дисплея как первый операнд
                _firstOperand = double.Parse(DisplayText);
                // Устанавливаем новый оператор
                _pendingOperator = input;
                // Готовимся к вводу второго операнда
                _isNewNumber = true;
                _hasDecimal = false; // Сбрасываем флаг точки для нового числа
            }
            // --- Обработка равно (=) ---
            else if (input == "Equals")
            {
                if (!string.IsNullOrEmpty(_pendingOperator))
                {
                    CalculateResult(); // Выполняем последнюю операцию
                    _pendingOperator = ""; // Сбрасываем оператор
                }
            }
            // --- Обработка сброса (C) ---
            else if (input == "Clear")
            {
                // Сбрасываем все переменные и дисплей
                DisplayText = "0";
                _firstOperand = 0;
                _pendingOperator = "";
                _isNewNumber = true;
                _hasDecimal = false;
            }
            // --- Обработка +/- ---
            else if (input == "Negate")
            {
                if (DisplayText != "0") // Не меняем знак нуля
                {
                    if (DisplayText.StartsWith("-"))
                    {
                        DisplayText = DisplayText.Substring(1); // Убираем минус
                    }
                    else
                    {
                        DisplayText = "-" + DisplayText; // Добавляем минус
                    }
                }
            }
            // --- Обработка % ---
            else if (input == "Percentage")
            {
                // Преобразуем текущее значение в процент от первого операнда, если есть оператор
                // Или просто разделим текущее значение на 100
                if (!string.IsNullOrEmpty(_pendingOperator) && _firstOperand != 0)
                {
                    double currentValue = double.Parse(DisplayText);
                    double result = (_firstOperand * currentValue) / 100.0;
                    DisplayText = result.ToString("G17"); // Используем "G17" для точного представления double
                }
                else
                {
                    double currentValue = double.Parse(DisplayText);
                    double result = currentValue / 100.0;
                    DisplayText = result.ToString("G17");
                }
                // После вычисления процента, готовимся к новому вводу
                _isNewNumber = true;
                _hasDecimal = false;
            }
        }

        // --- Метод для выполнения вычислений ---
        private void CalculateResult()
        {
            double secondOperand = double.Parse(DisplayText);

            // Выполняем операцию в зависимости от сохранённого оператора
            double result = _pendingOperator switch
            {
                "+" => _firstOperand + secondOperand,
                "-" => _firstOperand - secondOperand,
                "*" => _firstOperand * secondOperand,
                "/" => secondOperand != 0 ? _firstOperand / secondOperand : 0, // Обработка деления на ноль
                _ => secondOperand // На случай, если оператор неизвестен
            };

            // Обновляем дисплей результатом
            DisplayText = result.ToString("G17"); // "G17" обеспечивает точное отображение double
            // Подготавливаемся к новому вводу после результата
            _firstOperand = result; // Сохраняем результат как первый операнд для цепочки операций
            _isNewNumber = true;    // Следующий ввод будет новым числом
            _hasDecimal = false;    // Сбрасываем флаг точки
        }
    }

}
