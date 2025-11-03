import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Order } from '../models/order';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class OrderService {
  private apiUrl = 'https://localhost:7082/api/orders'; // backend URL

  constructor(private http: HttpClient) {}

  getAll(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  create(order: Omit<Order, 'orderId'>): Observable<any> {
    return this.http.post(this.apiUrl, order);
  }

  update(order: Order): Observable<any> {
    return this.http.put(`${this.apiUrl}/${order.orderId}`, order);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
