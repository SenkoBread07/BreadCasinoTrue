using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AuthApp
{
    public partial class CasinoMainWindow : Window
    {
        private int balance = 1000;
        private int currentBet = 100;
        private bool isSpinning = false;

        // Символы для слотов
        private readonly string[] symbols = { "🍞", "🥐", "🍪", "🍌", "🍒", "🐆" };

        // Таймеры для анимации
        private DispatcherTimer[] slotTimers;
        private int[] finalSymbols = new int[3];
        private int spinsCompleted = 0;
        private Random random = new Random();

        public CasinoMainWindow()
        {
            InitializeComponent();
            UpdateBalanceDisplay();
            txtBet.Text = currentBet.ToString();

            // Инициализируем таймеры для слотов
            InitializeSlotTimers();
        }

        private void InitializeSlotTimers()
        {
            slotTimers = new DispatcherTimer[3];
            for (int i = 0; i < 3; i++)
            {
                slotTimers[i] = new DispatcherTimer();
                slotTimers[i].Interval = TimeSpan.FromMilliseconds(50); // Ускорили смену символов
                int slotIndex = i;
                slotTimers[i].Tick += (s, e) => SpinSlot(slotIndex);
            }
        }

        private void UpdateBalanceDisplay()
        {
            balanceText.Text = balance.ToString("N0");
        }

        private void ShowMessage(string message)
        {
            messageText.Text = message;
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e)
        {
            if (isSpinning) return;

            // Проверяем ставку
            if (!int.TryParse(txtBet.Text, out currentBet) || currentBet <= 0)
            {
                ShowMessage("Введите корректную ставку!");
                return;
            }

            if (currentBet > balance)
            {
                ShowMessage("Недостаточно средств!");
                return;
            }

            // Снимаем ставку с баланса
            balance -= currentBet;
            UpdateBalanceDisplay();

            // Запускаем вращение
            StartSpinning();
        }

        private void StartSpinning()
        {
            isSpinning = true;
            spinsCompleted = 0;
            btnPlay.IsEnabled = false;
            ShowMessage("Печем... 🍞");

            // Генерируем финальные символы
            for (int i = 0; i < 3; i++)
            {
                finalSymbols[i] = random.Next(symbols.Length);
            }

            // Запускаем все три слота одновременно
            for (int i = 0; i < 3; i++)
            {
                slotTimers[i].Start();
            }

            // Останавливаем все слоты через 1 секунду
            var stopTimer = new DispatcherTimer();
            stopTimer.Interval = TimeSpan.FromSeconds(1);
            stopTimer.Tick += (s, e) =>
            {
                stopTimer.Stop();
                StopAllSlots();
            };
            stopTimer.Start();
        }

        private void SpinSlot(int slotIndex)
        {
            // Показываем случайный символ во время вращения
            switch (slotIndex)
            {
                case 0: symbol1.Text = symbols[random.Next(symbols.Length)]; break;
                case 1: symbol2.Text = symbols[random.Next(symbols.Length)]; break;
                case 2: symbol3.Text = symbols[random.Next(symbols.Length)]; break;
            }
        }

        private void StopAllSlots()
        {
            // Останавливаем все таймеры
            for (int i = 0; i < 3; i++)
            {
                slotTimers[i].Stop();

                // Устанавливаем финальные символы
                switch (i)
                {
                    case 0: symbol1.Text = symbols[finalSymbols[0]]; break;
                    case 1: symbol2.Text = symbols[finalSymbols[1]]; break;
                    case 2: symbol3.Text = symbols[finalSymbols[2]]; break;
                }
            }

            // Завершаем игру
            FinishGame();
        }

        private void FinishGame()
        {
            isSpinning = false;
            btnPlay.IsEnabled = true;

            // Проверяем выигрыш
            int winAmount = CalculateWin();

            if (winAmount > 0)
            {
                balance += winAmount;
                UpdateBalanceDisplay();

                if (finalSymbols[0] == finalSymbols[1] && finalSymbols[1] == finalSymbols[2])
                {
                    // Три одинаковых символа
                    switch (finalSymbols[0])
                    {
                        case 5: ShowMessage($"ДЖЕКПОТ! 🐆 Выигрыш: {winAmount}🍞"); break;
                        case 4: ShowMessage($"Три вишни! 🍒 Выигрыш: {winAmount}🍞"); break;
                        case 3: ShowMessage($"Три банана! 🍌 Выигрыш: {winAmount}🍞"); break;
                        case 2: ShowMessage($"Три печенья! 🍪 Выигрыш: {winAmount}🍞"); break;
                        case 1: ShowMessage($"Три круассана! 🥐 Выигрыш: {winAmount}🍞"); break;
                        default: ShowMessage($"Три хлеба! 🍞 Выигрыш: {winAmount}🍞"); break;
                    }
                }
                else
                {
                    // Два одинаковых символа
                    ShowMessage($"Два одинаковых! Выигрыш: {winAmount}🍞");
                }
            }
            else
            {
                ShowMessage("Повезет в следующий раз! Сделайте ставку.");
            }
        }

        private int CalculateWin()
        {
            // Проверяем комбинации
            if (finalSymbols[0] == finalSymbols[1] && finalSymbols[1] == finalSymbols[2])
            {
                // Три одинаковых символа
                switch (finalSymbols[0])
                {
                    case 5: return currentBet * 10; // 🐆 - джекпот
                    case 4: return currentBet * 5;  // 🍒
                    case 3: return currentBet * 4;  // 🍌
                    case 2: return currentBet * 3;  // 🍪
                    case 1: return currentBet * 2;  // 🥐
                    default: return currentBet * 2; // 🍞
                }
            }
            else if (finalSymbols[0] == finalSymbols[1] || finalSymbols[1] == finalSymbols[2])
            {
                // Два одинаковых символа
                return currentBet;
            }

            return 0; // Проигрыш
        }

        private void QuickBetButton_Click(object sender, RoutedEventArgs e)
        {
            if (isSpinning) return;

            var button = sender as Button;
            if (button != null)
            {
                switch (button.Content.ToString())
                {
                    case "10": currentBet = 10; break;
                    case "50": currentBet = 50; break;
                    case "100": currentBet = 100; break;
                    case "500": currentBet = 500; break;
                    case "MAX": currentBet = balance; break;
                }
                txtBet.Text = currentBet.ToString();
                ShowMessage($"Ставка установлена: {currentBet}🍞");
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow authWindow = new MainWindow();
            authWindow.Show();
            this.Close();
        }
    }
}