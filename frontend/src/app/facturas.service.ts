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

@Injectable({ providedIn: 'root' })
export class FacturasService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'https://localhost:7052/api';

  obtenerResumen(): Observable<ResumenFacturas> {
    return this.http.get<ResumenFacturas>(`${this.apiUrl}/facturas`);
  }

  procesarRecordatorios(): Observable<ResultadoProceso> {
    return this.http.post<ResultadoProceso>(`${this.apiUrl}/recordatorios/procesar`, {});
  }
}