import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Order } from '../../models/order';
import { OrderService } from '../../services/order-service';

@Component({
  selector: 'app-orders',
  imports: [CommonModule, FormsModule],
  templateUrl: './orders.html',
  styleUrl: './orders.css',
})
export class Orders implements OnInit {
orders: Order[] = [];
  newOrder: Partial<Order> = {};
  editMode = false;
  selectedOrderId: number | null = null;

  constructor(private orderService: OrderService) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders() {
    this.orderService.getAll().subscribe({
      next: data => this.orders = data,
      error: err => alert('Failed to fetch orders: ' + err.message)
    });
  }

  addOrder() {
    if (!this.newOrder.customerName || !this.newOrder.total) {
      alert('Fill all fields');
      return;
    }

    this.orderService.create(this.newOrder as any).subscribe({
      next: () => {
        alert('Order added');
        this.newOrder = {};
        this.loadOrders();
      },
      error: err => alert('Error adding order: ' + err.message)
    });
  }

  editOrder(order: Order) {
    this.editMode = true;
    this.selectedOrderId = order.orderId;
    this.newOrder = { ...order };
  }

  updateOrder() {
    if (this.selectedOrderId === null) return;

    this.orderService.update(this.newOrder as Order).subscribe({
      next: () => {
        alert('Order updated');
        this.cancelEdit();
        this.loadOrders();
      },
      error: err => alert('Error updating order: ' + err.message)
    });
  }

  deleteOrder(id: number) {
    if (confirm('Are you sure?')) {
      this.orderService.delete(id).subscribe({
        next: () => {
          alert('Order deleted');
          this.loadOrders();
        },
        error: err => alert('Error deleting order: ' + err.message)
      });
    }
  }

  cancelEdit() {
    this.editMode = false;
    this.selectedOrderId = null;
    this.newOrder = {};
  }
}
