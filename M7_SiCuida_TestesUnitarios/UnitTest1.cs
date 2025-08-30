using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace M7_SiCuida_TestesUnitarios
{
    public class UnitTest1
    {
        [Fact]
        public void AgendarAtendimentoAsync_QuandoDataNoPassado_DeveLancarArgumentException()
        {
            var context = new SiCuidaDbContext();
            AtendimentoRepository repository = new AtendimentoRepository(context);
            Atendimento atendimento = new Atendimento() 
            {
                Id = 1,
                DataAgendada = DateTime.Now.AddDays(-4),
                ProfissionalId = 1
            };
            Assert.ThrowsAsync<ArgumentException>(async() =>
            {
                await repository.AgendarAtendimentoAsync(atendimento);
            });
        }

        [Fact]
        public async void AgendarAtendimentoAsync_QuandoProfissionalTemConflitoDeHorario_DeveLancarInvalidOperationException()
        {
            var context = new SiCuidaDbContext();
            AtendimentoRepository repository = new AtendimentoRepository(context);

            var data = DateTime.Now.AddDays(1);

            Atendimento atendimento = new Atendimento()
            {
                Id = 1,
                DataAgendada = data,
                ProfissionalId = 1
            };

            await repository.AgendarAtendimentoAsync(atendimento);

            atendimento = new Atendimento()
            {
                Id = 2,
                DataAgendada = data,
                ProfissionalId = 1
            };

            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await repository.AgendarAtendimentoAsync(atendimento);
            });
        }

        [Fact]
        public async void AgendarAtendimentoAsync_QuandoDadosValidos_DeveRetornarTrue()
        {
            var context = new SiCuidaDbContext();
            AtendimentoRepository repository = new AtendimentoRepository(context);

            Atendimento atendimento = new Atendimento()
            {
                Id = 1,
                DataAgendada = DateTime.Now.AddDays(1),
                ProfissionalId = 1
            };

            Assert.True(await repository.AgendarAtendimentoAsync(atendimento));
        }
    }
}