using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TradingFoundations
{
    public class TradingAccount
    {
        // PUBLIC — accessible from anywhere
        // use for things the outside world genuinely needs to see
        public string AccountId { get; }
        public decimal Balance { get; private set; }

        // PRIVATE — accessible only within this class
        // default if you write nothing — always be explicit though
        private decimal _internalReserve;
        private readonly List<string> _auditLog = new();

        // PROTECTED — accessible within this class AND any subclass
        // use when a subclass needs it but the outside world doesn't
        protected decimal DailyProfitLoss { get; set; }
        protected void LogActivity(string message)
        {
            _auditLog.Add($"{DateTime.UtcNow}: {message}");
        }

        // INTERNAL — accessible anywhere within the same PROJECT (assembly)
        // use for things that are public within your system but hidden from external consumers
        internal decimal RiskScore { get; set; }
        internal void RecalculateRisk() { RiskScore = Balance * 0.02m; }

        // PROTECTED INTERNAL — accessible within same assembly OR any subclass
        // even subclasses in OTHER assemblies
        protected internal decimal MarginUsed { get; set; }

        // PRIVATE PROTECTED — accessible only within this class OR subclasses
        // but ONLY if the subclass is in the SAME assembly
        // most restrictive combination
        private protected decimal InternalRiskBuffer { get; set; }

        public TradingAccount(string accountId, decimal initialBalance)
        {
            AccountId = accountId;
            Balance = initialBalance;
            _internalReserve = initialBalance * 0.1m;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit must be positive");

            Balance += amount;
            LogActivity($"Deposit: {amount:C}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount > Balance - _internalReserve)
                throw new InvalidOperationException("Insufficient funds");

            Balance -= amount;
            LogActivity($"Withdrawal: {amount:C}");
        }
    }

    // subclass — to demonstrate protected access
    public class MarginAccount : TradingAccount
    {
        public decimal Leverage { get; }

        public MarginAccount(string accountId, decimal balance, decimal leverage)
            : base(accountId, balance)
        {
            Leverage = leverage;
        }

        public void OpenPosition(decimal positionSize)
        {
            // ✅ can access protected members from base class
            DailyProfitLoss -= positionSize * 0.001m;
            LogActivity($"Position opened: {positionSize}");

            // ✅ can access private protected (same assembly)
            InternalRiskBuffer = positionSize * 0.05m;

            // ❌ cannot access private members from base class
            // _internalReserve = 0; // compile error
            // _auditLog.Clear();    // compile error
        }
    }
}
