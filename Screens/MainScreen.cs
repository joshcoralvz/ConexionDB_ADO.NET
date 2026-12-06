using PastelcaseApp.Models;
using PastelcaseApp.Services;
using Spectre.Console;

namespace PastelcaseApp.Screens
{
    public class MainScreen(PastelService pastelService)
    {
        private readonly PastelService _pastelService = pastelService;

        private readonly (string Text, int Value)[] choices =
        [
            ("1 - Mostrar los pasteles", 1),
            ("2 - Eliminar un pastel", 2),
            ("3 - Agregar un pastel", 3),
            ("4 - Actualizar un pastel", 4),
            ("5 - Salir", 0),
        ];

        public void ShowUI()
        {
            AnsiConsole.Clear();

            var figlet = new FigletText("Pastelería Joskies")
            {
                Color = Color.Red,
                Justification = Justify.Center
            };

            AnsiConsole.Write(figlet);

            while (true)
            {
                var prompt = new SelectionPrompt<(string Text, int Value)>()
                    .Title("¡Bienvenido a Pastelería Joskies! ¿Qué te gustaría hacer?")
                    .AddChoices(choices)
                    .HighlightStyle("red")
                    .WrapAround()
                    .UseConverter(c => c.Text);

                var option = AnsiConsole.Prompt(prompt);

                switch (option.Value)
                {
                    case 1:
                        AnsiConsole.Clear();
                        if (!_pastelService.ExistOne())
                        {
                            AnsiConsole.MarkupLine("[Orange]¡Por ahora no hay pasteles para mostrar![/]");
                            break;
                        }

                        List<Pastel> pastels = _pastelService.FindAll();
                        var table = new Table();
                        table.AddColumn("Id");
                        table.AddColumn("Nombre");
                        table.AddColumn("Descripción");
                        table.AddColumn("Precio");

                        foreach (Pastel pastel in pastels)
                        {
                            table.AddRow(
                                pastel.idPastel.ToString(),
                                pastel.Nombre,
                                pastel.Descripcion,
                                pastel.Precio
                            );
                        }

                        AnsiConsole.Write(table);
                        break;

                    case 2:
                        AnsiConsole.Clear();
                        if (!_pastelService.ExistOne())
                        {
                            AnsiConsole.MarkupLine("[Orange]¡Por ahora no hay pasteles para eliminar![/]");
                            break;
                        }

                        int id = AnsiConsole.Ask<int>("Indica el id que quieres eliminar: ");
                        AnsiConsole.WriteLine();

                        if (AnsiConsole.Confirm("¿Estás seguro?"))
                        {
                            int deleted = _pastelService.Delete(id);
                            AnsiConsole.MarkupLine(deleted > 0
                                ? "\n[red]Pastel eliminado![/]\n"
                                : "\n[red]Pastel no encontrado![/]\n");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
                        }
                        break;

                    case 3:
                        AnsiConsole.Clear();
                        string nombre = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nombre del pastel: [/]");
                        string descripcion = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la descripción del pastel: [/]");
                        int precio = AnsiConsole.Ask<int>("[DarkGoldenrod]Indica el precio del pastel: [/]");

                        AnsiConsole.WriteLine();

                        if (AnsiConsole.Confirm("¿Estás seguro de eso?"))
                        {
                            int created = _pastelService.Create(nombre, descripcion, precio);
                            AnsiConsole.MarkupLine(created > 0
                                ? "\n[DarkOliveGreen1_1]Pastel creado![/]\n"
                                : "\n[red]No se pudo crear el pastel.[/]\n");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
                        }
                        break;

                    case 4:
                        AnsiConsole.Clear();
                        if (!_pastelService.ExistOne())
                        {
                            AnsiConsole.MarkupLine("[DarkOrange]¡No hay pasteles para actualizar![/]");
                            break;
                        }

                        int idUpdate = AnsiConsole.Ask<int>("Indica el id que quieres actualizar: ");
                        string nombreUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica el nombre del pastel: [/]");
                        string descripcionUpdate = AnsiConsole.Ask<string>("[DarkGoldenrod]Indica la descripción del pastel: [/]");
                        int precioUpdate = AnsiConsole.Ask<int>("[DarkGoldenrod]Indica el precio del pastel: [/]");

                        AnsiConsole.WriteLine();

                        if (AnsiConsole.Confirm("¿Estás seguro?"))
                        {
                            int updated = _pastelService.Update(idUpdate, nombreUpdate, descripcionUpdate, precioUpdate);
                            AnsiConsole.MarkupLine(updated > 0
                                ? "\n[green]Pastel actualizado![/]\n"
                                : "\n[red]Pastel no encontrado![/]\n");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
                        }
                        break;

                    case 0:
                        AnsiConsole.Clear();
                        AnsiConsole.MarkupLine("[green]Fin de la aplicación.[/]");
                        return;
                }
            }
        }
    }
}