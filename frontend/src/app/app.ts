import { Component, OnInit, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { EstadoFactura, FacturasService, ResultadoProceso, ResumenFacturas } from './facturas.service';

@Component({
  selector: 'app-root',
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private readonly servicio = inject(FacturasService);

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

  cargar(): void {
    this.cargando.set(true);
    this.error.set(null);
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
      next: (datos) => {
        this.resultado.set(datos);
        this.procesando.set(false);
        this.cargar();
      },
      error: () => {
        this.error.set('Ocurrió un error al procesar los recordatorios.');
        this.procesando.set(false);
      }
    });
  }

  nombreEstado(estado: EstadoFactura): string {
    return this.estados.find((e) => e.clave === estado)?.nombre ?? estado;
  }
}