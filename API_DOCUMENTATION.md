# API Endpoints Documentation

## Base URL
`http://localhost:5000/api`

## Services API

### Get All Services
```http
GET /api/services
```

### Get Service by ID
```http
GET /api/services/{id}
```

### Create Service
```http
POST /api/services
Content-Type: application/json

{
  "name": "Gel Manicure",
  "description": "Long-lasting gel polish",
  "durationMinutes": 45,
  "price": 40.00,
  "categoryId": "guid"
}
```

### Update Service
```http
PUT /api/services/{id}
Content-Type: application/json

{
  "name": "Gel Manicure",
  "description": "Long-lasting gel polish",
  "durationMinutes": 45,
  "price": 40.00,
  "categoryId": "guid",
  "isActive": true
}
```

### Delete Service
```http
DELETE /api/services/{id}
```

## Appointments API

### Get All Appointments
```http
GET /api/appointments
```

### Get Appointment by ID
```http
GET /api/appointments/{id}
```

### Get Appointments by Customer
```http
GET /api/appointments/customer/{customerId}
```

### Get Appointments by Technician
```http
GET /api/appointments/technician/{technicianId}?date=2023-03-15
```

### Create Appointment
```http
POST /api/appointments
Content-Type: application/json

{
  "customerId": "guid",
  "technicianId": "guid",
  "serviceId": "guid",
  "scheduledDateTime": "2023-03-15T10:00:00",
  "notes": "Customer prefers gel polish"
}
```

### Update Appointment Status
```http
PUT /api/appointments/{id}/status
Content-Type: application/json

{
  "status": "Confirmed",
  "notes": "Confirmed via phone"
}
```

### Cancel Appointment
```http
POST /api/appointments/{id}/cancel
Content-Type: application/json

"Customer requested cancellation"
```

### Check Availability
```http
GET /api/appointments/check-availability?technicianId={guid}&scheduledDateTime=2023-03-15T10:00:00&durationMinutes=45
```

## Customers API

### Get All Customers
```http
GET /api/customers
```

### Get Customer by ID
```http
GET /api/customers/{id}
```

### Get Customer by Email
```http
GET /api/customers/by-email/{email}
```

### Create Customer
```http
POST /api/customers
Content-Type: application/json

{
  "firstName": "Emily",
  "lastName": "Smith",
  "email": "emily.smith@example.com",
  "phone": "555-1001",
  "dateOfBirth": "1990-05-15"
}
```

### Update Customer
```http
PUT /api/customers/{id}
Content-Type: application/json

{
  "firstName": "Emily",
  "lastName": "Smith",
  "email": "emily.smith@example.com",
  "phone": "555-1001",
  "dateOfBirth": "1990-05-15"
}
```

### Add Loyalty Points
```http
POST /api/customers/{id}/loyalty-points
Content-Type: application/json

50
```

## Products API

### Get All Products
```http
GET /api/products
```

### Get Product by ID
```http
GET /api/products/{id}
```

### Get Products by Category
```http
GET /api/products/category/{categoryId}
```

### Create Product
```http
POST /api/products
Content-Type: application/json

{
  "name": "OPI Red Nail Polish",
  "description": "Classic red polish",
  "brand": "OPI",
  "price": 12.99,
  "stockQuantity": 50,
  "imageUrl": "https://example.com/image.jpg",
  "categoryId": "guid"
}
```

### Update Product
```http
PUT /api/products/{id}
Content-Type: application/json

{
  "name": "OPI Red Nail Polish",
  "description": "Classic red polish",
  "brand": "OPI",
  "price": 12.99,
  "stockQuantity": 50,
  "imageUrl": "https://example.com/image.jpg",
  "categoryId": "guid"
}
```

### Update Stock
```http
PUT /api/products/{id}/stock
Content-Type: application/json

100
```

## Orders API

### Get All Orders
```http
GET /api/orders
```

### Get Order by ID
```http
GET /api/orders/{id}
```

### Get Orders by Customer
```http
GET /api/orders/customer/{customerId}
```

### Create Order
```http
POST /api/orders
Content-Type: application/json

{
  "customerId": "guid",
  "items": [
    {
      "productId": "guid",
      "quantity": 2
    }
  ],
  "shippingAddress": "123 Main St, City, State 12345",
  "billingAddress": "123 Main St, City, State 12345"
}
```

### Update Order Status
```http
PUT /api/orders/{id}/status
Content-Type: application/json

"Shipped"
```

## Status Enums

### AppointmentStatus
- `Pending`
- `Reserved`
- `Confirmed`
- `InProgress`
- `Completed`
- `Cancelled`
- `NoShow`

### OrderStatus
- `Pending`
- `Processing`
- `Shipped`
- `Delivered`
- `Cancelled`
- `Refunded`
