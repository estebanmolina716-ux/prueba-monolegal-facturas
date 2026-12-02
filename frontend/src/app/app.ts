import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { EstadoFactura, FacturasService, ResultadoProceso, ResumenFacturas } from './facturas.service';

@Component({
  selector: 'app-root',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit, OnDestroy {
  private readonly servicio = inject(FacturasService);
  private intervalo?: ReturnType<typeof setInterval>;

  protected readonly resumen = signal<ResumenFacturas | null>(null);
  protected readonly resultado = signal<ResultadoProceso | null>(null);
  protected readonly cargando = signal(false);
  protected readonly procesando = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly estados: { clave: EstadoFactura; nombre: string }[] = [
    { clave: 'PrimerRecordatorio', nombre: 'Primer recordatorio' },
    { clave: 'SegundoRecordatorio', nombre: 'Segundo recordatorio' },
    { clave: 'Desactivado', nombre: 'Desactivado' }
  ];

  ngOnInit(): void {
    this.cargar();
  }

  ngOnDestroy(): void {
    clearInterval(this.intervalo);
  }

  cargar(mostrarCargando = true): void {
    if (mostrarCargando) this.cargando.set(true);
    this.servicio.obtenerResumen().subscribe({
      next: (datos) => {
        this.resumen.set(datos);
        this.cargando.set(false);
      },
      error: () => {
        this.error.set('No se pudo conectar con la API. Verifique que esté en ejecución.');
        this.cargando.set(false);
      }
    });
  }

  procesar(): void {
    this.procesando.set(true);
    this.resultado.set(null);
    this.error.set(null);
    this.servicio.procesarRecordatorios().subscribe({
      next: () => this.seguirProceso(),
      error: (e) => {
        this.error.set(e.status === 409
          ? 'Ya hay un proceso de recordatorios en ejecución.'
          : 'No se pudo iniciar el proceso de recordatorios.');
        this.procesando.set(false);
      }
    });
  }

  // Consulta cada 2 segundos: la tabla se actualiza en vivo mientras se envían los correos.
  private seguirProceso(): void {
    clearInterval(this.intervalo);
    this.intervalo = setInterval(() => {
      this.cargar(false);
      this.servicio.obtenerEstado().subscribe((estado) => {
        if (!estado.enProceso) {
          clearInterval(this.intervalo);
          this.resultado.set(estado.ultimoResultado);
          this.procesando.set(false);
          this.cargar(false);
        }
      });
    }, 2000);
  }

  nombreEstado(estado: EstadoFactura): string {
    return this.estados.find((e) => e.clave === estado)?.nombre ?? estado;
  }
}