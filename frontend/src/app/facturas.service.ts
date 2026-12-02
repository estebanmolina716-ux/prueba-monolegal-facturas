import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export type EstadoFactura = 'PrimerRecordatorio' | 'SegundoRecordatorio' | 'Desactivado';

export interface FacturaResumen {
  id: string;
  numero: string;
  cliente: string;
  email: string;
  valor: number;
  fechaVencimiento: string;
  estado: EstadoFactura;
}

export interface ResumenFacturas {
  total: number;
  valorTotal: number;
  porEstado: Partial<Record<EstadoFactura, number>>;
  facturas: FacturaResumen[];
}

export interface ResultadoProceso {
  procesadas: number;
  fallidas: number;
  detalle: string[];
}

export interface EstadoEjecucion {
  enProceso: boolean;
  ultimoResultado: ResultadoProceso | null;
}

@Injectable({ providedIn: 'root' })
export class FacturasService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7052/api';

  obtenerResumen(): Observable<ResumenFacturas> {
    return this.http.get<ResumenFacturas>(`${this.apiUrl}/facturas`);
  }

  procesarRecordatorios(): Observable<EstadoEjecucion> {
    return this.http.post<EstadoEjecucion>(`${this.apiUrl}/recordatorios/procesar`, {});
  }

  obtenerEstado(): Observable<EstadoEjecucion> {
    return this.http.get<EstadoEjecucion>(`${this.apiUrl}/recordatorios/estado`);
  }
}