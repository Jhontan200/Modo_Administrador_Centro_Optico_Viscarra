using Centro_Optico_Modo_Admin.Models;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web.Mvc;

namespace Centro_Optico_Modo_Admin.Controllers
{
    public class HomeController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();
        // MÉTODO AUXILIAR: Valida que exista sesión y que sea Admin
        private string ValidarAccesoAdmin()
        {
            if (Session["UsuarioID"] == null || Session["Rol"]?.ToString() != "Admin")
            {
                TempData["MensajeError"] = "Acceso restringido: Inicie sesión con una cuenta de Administrador.";
                TempData.Keep("MensajeError");
                return Url.Action("Index", "Login");
            }
            return null;
        }
        public async Task<ActionResult> Index()
        {
            // --- 1. Ventas últimos 7 días ---
            var fechaLimite = DateTime.Now.AddDays(-7);
            var ventasSemanales = db.Pedidos
                .Where(p => p.Fecha >= fechaLimite && p.Activo == true)
                .GroupBy(p => DbFunctions.TruncateTime(p.Fecha))
                .Select(g => new {
                    Fecha = g.Key ?? DateTime.Now,
                    Total = g.Sum(p => (decimal?)p.Total) ?? 0
                })
                .OrderBy(x => x.Fecha)
                .ToList();

            ViewBag.VentasTotales = ventasSemanales.Select(x => x.Total).ToList();
            ViewBag.VentasFechas = ventasSemanales.Select(x => x.Fecha.ToString("dd/MM")).ToList();

            // --- 2. Usuarios por Rol ---
            var totalUsuarios = db.Usuarios.Count(u => u.Activo == true);
            var usuariosPorRol = db.Usuarios
                .Where(u => u.Activo == true)
                .GroupBy(u => u.Rol)
                .Select(g => new {
                    Rol = g.Key,
                    Porcentaje = Math.Round(((double)g.Count() / (totalUsuarios > 0 ? totalUsuarios : 1)) * 100, 2)
                }).ToList();

            ViewBag.RolesNombres = usuariosPorRol.Select(x => x.Rol).ToList();
            ViewBag.RolesPorcentajes = usuariosPorRol.Select(x => x.Porcentaje).ToList();

            // --- 3. Ventas por Categoría ---
            var productosPorCat = db.Detalle_Pedido
                .GroupBy(d => d.Productos.Categorias.Nombre)
                .Select(g => new { Categoria = g.Key, Cantidad = g.Sum(d => (int?)d.Cantidad) ?? 0 })
                .ToList();

            ViewBag.CatNombres = productosPorCat.Select(x => x.Categoria).ToList();
            ViewBag.CatCantidades = productosPorCat.Select(x => x.Cantidad).ToList();

            // --- 4. Ventas por Zona ---
            var ventasPorZona = db.Pedidos
                .GroupBy(p => p.Direcciones != null && p.Direcciones.Zonas != null ? p.Direcciones.Zonas.Nombre : "Sin Zona")
                .Select(g => new { Zona = g.Key, Conteo = g.Count() })
                .ToList();

            ViewBag.ZonasNombres = ventasPorZona.Select(x => x.Zona).ToList();
            ViewBag.ZonasCantidades = ventasPorZona.Select(x => x.Conteo).ToList();

            // --- 5. Estado de Pedidos ---
            var estadosPedidos = db.Pedidos
                .GroupBy(p => p.EstadoPedido)
                .Select(g => new { Estado = g.Key ?? "Desconocido", Conteo = g.Count() })
                .ToList();

            ViewBag.EstadosNombres = estadosPedidos.Select(x => x.Estado).ToList();
            ViewBag.EstadosCantidades = estadosPedidos.Select(x => x.Conteo).ToList();

            // --- 6. Stock Bajo ---
            var stockBajo = db.Productos
                .Where(p => p.Activo == true && p.Stock < 10)
                .OrderBy(p => p.Stock)
                .Take(5)
                .Select(p => new { p.Nombre, p.Stock })
                .ToList();

            ViewBag.StockNombres = stockBajo.Select(x => x.Nombre).ToList();
            ViewBag.StockCantidades = stockBajo.Select(x => x.Stock).ToList();

            // --- INTEGRACIÓN CON IA (OPENROUTER) ---
            string datosResumen = $@"
                Resumen de Óptica:
                - Ventas 7 días (Totales): {string.Join(", ", ViewBag.VentasTotales)}
                - Productos Críticos: {string.Join(", ", ViewBag.StockNombres)}
                - Zonas activas: {string.Join(", ", ViewBag.ZonasNombres)}
            ";

            // Saludo inicial usando Llama por defecto
            ViewBag.AnalisisIA = await ConsultarOpenRouter(datosResumen, "meta-llama/llama-3.3-70b-instruct:free");

            // Localización
            var culturaBolivia = new System.Globalization.CultureInfo("es-BO");
            ViewBag.FechaSistema = DateTime.Now.ToString("dddd, dd MMMM yyyy", culturaBolivia);

            return View();
        }

        // --- NUEVOS MÉTODOS PARA EL CHAT INTERACTIVO CON DOS MODELOS ---

        [HttpPost]
        public async Task<JsonResult> EnviarMensajeIA(string mensaje, string modeloSeleccionado)
        {
            try
            {
                // 1. DATA AGGREGATION: Contexto 360° del Centro Óptico
                var stats = new
                {
                    // Inventario Detallado y Jerarquía de Categorías
                    CatalogoCompleto = db.Productos.Where(p => p.Activo == true)
                        .Select(p => new {
                            p.Nombre,
                            p.Marca,
                            p.Precio,
                            p.Stock,
                            Categoria = p.Categorias.Nombre,
                            Descripcion = p.Descripcion,
                            // Agregamos contexto de stock crítico
                            EstadoStock = p.Stock <= 5 ? "CRÍTICO" : "DISPONIBLE"
                        }).ToList(),

                    CategoriasRendimiento = db.Categorias.Select(c => new {
                        Nombre = c.Nombre,
                        TotalProductos = c.Productos.Count(p => p.Activo == true)
                    }).ToList(),

                    // Flujo de Ventas con Detalle de Productos (Crucial para análisis)
                    VentasEstructuradas = db.Pedidos.OrderByDescending(p => p.Fecha).Take(15)
                        .Select(p => new {
                            p.PedidoID,
                            p.Fecha,
                            p.Total,
                            Estado = p.EstadoPedido,
                            Cliente = p.Usuarios.Correo,
                            // Incluimos qué compraron exactamente
                            Items = db.Detalle_Pedido.Where(dp => dp.PedidoID == p.PedidoID)
                                .Select(dp => new { dp.Productos.Nombre, dp.Cantidad, dp.PrecioUnitario }).ToList()
                        }).ToList(),

                    Finanzas = new
                    {
                        Metodos = db.Metodos_Pago.Where(m => m.Activo == true).Select(m => m.Nombre).ToList(),
                        PagosRecientes = db.Pagos.OrderByDescending(pag => pag.FechaPago).Take(5)
        .Select(pag => new {
            // CAMBIO AQUÍ: Debe coincidir con tu modelo Pagos.cs
            Monto = pag.MontoPagado,
            pag.EstadoPago,
            Metodo = pag.Metodos_Pago.Nombre
        }).ToList()
                    },

                    // Inteligencia de Clientes y Ubicación (Bolivia)
                    GeografiaVentas = db.Zonas.Select(z => new {
                        z.Nombre,
                        Municipio = z.Localidades.Municipios.Nombre,
                        VentasEnZona = db.Pedidos.Count(p => db.Direcciones.Where(d => d.UsuarioID == p.UsuarioID && d.ZonaID == z.ZonaID).Any())
                    }).OrderByDescending(x => x.VentasEnZona).ToList(),

                    ClientesVIP = db.Usuarios.Where(u => u.Activo == true && u.Rol == "Cliente")
                        .Select(u => new {
                            u.Correo,
                            Nombre = db.Datos_Personales.Where(d => d.UsuarioID == u.UsuarioID).Select(d => d.Nombres + " " + d.ApellidoPaterno).FirstOrDefault(),
                            GastoTotal = db.Pedidos.Where(p => p.UsuarioID == u.UsuarioID).Sum(p => (decimal?)p.Total) ?? 0,
                            UltimaReceta = db.Recetas.Where(r => r.UsuarioID == u.UsuarioID).OrderByDescending(r => r.FechaEmision).Select(r => r.FechaEmision).FirstOrDefault()
                        }).OrderByDescending(c => c.GastoTotal).Take(5).ToList()
                };

                // 2. SYSTEM PROMPT: Elevamos la capacidad de análisis
                string systemPrompt = $@"
            ERES EL ANALISTA MAESTRO DE 'CENTRO ÓPTICO' EN BOLIVIA. 
            TIENES CONOCIMIENTO TOTAL DE: PRODUCTOS, CATEGORÍAS, PEDIDOS (CON DETALLES), PAGOS, ZONAS GEOGRÁFICAS Y SALUD VISUAL.

            DATOS MAESTROS DEL SISTEMA:
            {JsonConvert.SerializeObject(stats)}

            MISIONES:
            - Si el usuario pregunta por ventas, analiza qué <span class='text-primary font-black uppercase italic'>CATEGORÍAS</span> son las más rentables.
            - Cruza <span class='text-primary font-black uppercase italic'>RECETAS</span> con <span class='text-primary font-black uppercase italic'>PEDIDOS</span> para detectar clientes que necesitan seguimiento.
            - Identifica <span class='text-primary font-black uppercase italic'>STOCK CRÍTICO</span> y sugiere pedidos a proveedores.

            REGLAS DE FORMATO:
            - Usa <span class='text-primary font-black uppercase tracking-tighter italic'>VALOR</span> para resaltar CUALQUIER dato numérico, nombre o estado.
            - Nunca uses asteriscos. Solo el span mencionado.
            - Tono: Ejecutivo, audaz y enfocado en maximizar ganancias.";

                // 3. PROCESAMIENTO
                string promptFinal = systemPrompt + "\n\nPregunta del Usuario: " + mensaje;
                string respuestaIA = await ConsultarOpenRouter(promptFinal, modeloSeleccionado);

                return Json(new { success = true, respuesta = respuestaIA });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Fallo en el motor de análisis: " + ex.Message });
            }
        }

        private async Task<string> ConsultarOpenRouter(string prompt, string modelo)
        {
            string url = "https://openrouter.ai/api/v1/chat/completions";

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(120); // Timeout extendido para modelos grandes
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
                client.DefaultRequestHeaders.Add("HTTP-Referer", "http://localhost");

                var requestBody = new
                {
                    model = modelo,
                    messages = new[] {
                        new { role = "system", content = "Eres un consultor experto para una óptica en Bolivia. Analiza los datos y responde de forma estratégica y concisa." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.6
                };

                try
                {
                    var json = JsonConvert.SerializeObject(requestBody);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseString = await response.Content.ReadAsStringAsync();
                        dynamic resultado = JsonConvert.DeserializeObject(responseString);
                        return resultado.choices[0].message.content;
                    }
                    else
                    {
                        var errorMsg = await response.Content.ReadAsStringAsync();
                        return $"Error API: {response.StatusCode}. Detalle: {errorMsg}";
                    }
                }
                catch (Exception ex)
                {
                    return "Error de conexión: " + ex.Message;
                }
            }
        }
        [HttpGet]
        public ActionResult Create()
        {
            var tablas = new List<string> { "Usuarios", "Pedidos", "Productos" };
            ViewBag.TablasSistema = new SelectList(tablas);
            ViewBag.FechaSugerida = DateTime.Now.ToString("yyyy-MM-dd");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(string tabla, string formato, string inicio, string fin)
        {
            try
            {
                DateTime fechaInicio = DateTime.TryParse(inicio, out var fI) ? fI : DateTime.Now.AddMonths(-1);
                DateTime fechaFin = DateTime.TryParse(fin, out var fF) ? fF : DateTime.Now;

                List<object> datosReporte = new List<object>();
                List<string> etiquetasGrafico = new List<string>();
                List<double> valoresGrafico = new List<double>();

                switch (tabla)
                {
                    case "Usuarios":
                        var usuarios = db.Usuarios.Where(u => u.Activo == true).ToList();
                        datosReporte = usuarios.Select(u => (object)new
                        {
                            ID = u.UsuarioID,
                            u.Correo,
                            u.Rol,
                            Registro = u.FechaRegistro?.ToString("dd/MM/yyyy") ?? "-"
                        }).ToList();

                        // Gráfico: Usuarios por Rol
                        var porRol = usuarios.GroupBy(u => u.Rol).Select(g => new { Rol = g.Key, Cant = g.Count() });
                        etiquetasGrafico = porRol.Select(x => x.Rol).ToList();
                        valoresGrafico = porRol.Select(x => (double)x.Cant).ToList();
                        break;

                    case "Pedidos":
                        var pedidos = db.Pedidos.Where(p => p.Fecha >= fechaInicio && p.Fecha <= fechaFin && p.Activo == true).ToList();
                        datosReporte = pedidos.Select(p => (object)new
                        {
                            ID = p.PedidoID,
                            Fecha = p.Fecha?.ToString("dd/MM/yyyy"),
                            Total = "Bs. " + p.Total,
                            Estado = p.EstadoPedido
                        }).ToList();

                        // Gráfico: Ventas por día
                        var porFecha = pedidos.GroupBy(p => p.Fecha?.ToString("dd/MM")).Select(g => new { F = g.Key, T = g.Sum(x => (double?)x.Total) ?? 0 });
                        etiquetasGrafico = porFecha.Select(x => x.F).ToList();
                        valoresGrafico = porFecha.Select(x => x.T).ToList();
                        break;

                    case "Productos":
                        var productos = db.Productos.Where(p => p.Activo == true).ToList();
                        datosReporte = productos.Select(p => (object)new
                        {
                            ID = p.ProductoID,
                            p.Nombre,
                            p.Precio,
                            p.Stock
                        }).ToList();

                        // Gráfico: Stock por producto (Top 5)
                        var topStock = productos.OrderBy(p => p.Stock).Take(5);
                        etiquetasGrafico = topStock.Select(x => x.Nombre).ToList();
                        valoresGrafico = topStock.Select(x => (double)x.Stock).ToList();
                        break;
                }

                if (formato == "Excel")
                {
                    return ExportarExcelUniversal(tabla, datosReporte);
                }

                ViewBag.Etiquetas = etiquetasGrafico;
                ViewBag.Valores = valoresGrafico;
                ViewBag.NombreTabla = tabla;
                ViewBag.RangoFechas = $"{fechaInicio:dd/MM/yyyy} - {fechaFin:dd/MM/yyyy}";

                return PartialView("_ReporteGeneralSistema", datosReporte);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 500;
                return Content("Error: " + ex.Message);
            }
        }

        private FileResult ExportarExcelUniversal(string nombreTabla, IEnumerable<object> datos)
        {
            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add(nombreTabla);
                if (datos.Any()) ws.Cell(1, 1).InsertTable(datos);
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Reporte_{nombreTabla}.xlsx");
                }
            }
        }
    }
}