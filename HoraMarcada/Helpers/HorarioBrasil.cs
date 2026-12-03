namespace HoraMarcada.Helpers
{
    /// <summary>
    /// Data e hora "de agora" sempre no fuso de São Paulo (America/Sao_Paulo),
    /// mesmo que o servidor esteja em UTC. Use no lugar de DateTime.Now / DateTime.Today.
    /// </summary>
    public class HorarioBrasil
    {
        private static readonly TimeZoneInfo Fuso = ObterFuso();
        private readonly TimeProvider _timeProvider;

        public HorarioBrasil(TimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }

        /// <summary>Instância padrão (relógio real), para uso em models e views.</summary>
        public static HorarioBrasil Padrao { get; } = new(TimeProvider.System);

        /// <summary>Data e hora atuais em São Paulo.</summary>
        public DateTime Agora => TimeZoneInfo.ConvertTime(_timeProvider.GetUtcNow(), Fuso).DateTime;

        /// <summary>Data de hoje em São Paulo (00:00).</summary>
        public DateTime Hoje => Agora.Date;

        private static TimeZoneInfo ObterFuso()
        {
            // Linux/macOS e Windows recentes aceitam o nome IANA; Windows antigo usa o nome próprio
            foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" })
            {
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }

            // Último recurso: UTC-3 fixo (o Brasil não tem horário de verão desde 2019)
            return TimeZoneInfo.CreateCustomTimeZone("BRT", TimeSpan.FromHours(-3), "Brasília", "Brasília");
        }
    }
}
